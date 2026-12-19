// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Caching.Memory;

namespace Wrap.Caching.WrapCache_Tests;

// There is no locking on purpose (see WrapCache): calls for a missing key that arrive together each run their factory.
// In every test here, no factory finishes until all the calls for its key have found the key missing (#326).
public class Concurrency_Tests
{
	private const int Keys =
		50;

	private const int CallsPerKey =
		32;

	// a full MemoryCache frees 5% of its limit, rounded down, so below 20 it only turns new entries away
	private const int SizeLimit =
		100;

	private static readonly TimeSpan Timeout =
		TimeSpan.FromSeconds(30);

	/// <summary>The value for each call, which no other call has.</summary>
	private static int Value(int key, int call) =>
		(key * CallsPerKey) + call;

	private static Result<int>[][] RunTogether(WrapCache<int> cache)
	{
		// one deadline for the whole run, so if calls ever wait for each other the test fails instead of hanging
		using var deadline = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
		deadline.CancelAfter(Timeout);
		using var barrier = new Barrier(CallsPerKey);

		// a thread for each call, as the factories block until all of them are running
		var calls = Enumerable.Range(0, CallsPerKey)
			.Select(call => Task.Factory.StartNew(
				() => Enumerable.Range(0, Keys)
					.Select(key => cache.GetOrCreate(key, () =>
					{
						barrier.SignalAndWait(deadline.Token);
						return Value(key, call);
					}))
					.ToArray(),
				CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default
			))
			.ToArray();

		return Task.WhenAll(calls).GetAwaiter().GetResult();
	}

	private static async Task<Result<int>[][]> RunTogetherAsync(WrapCache<int> cache)
	{
		// without RunContinuationsAsynchronously the factories would finish one after another
		var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		async Task<int> create(int key, int call)
		{
			await gate.Task;
			return Value(key, call);
		}

		var calls = Enumerable.Range(0, CallsPerKey)
			.Select(call => Task.WhenAll(
				Enumerable.Range(0, Keys).Select(key => cache.GetOrCreateAsync(key, () => create(key, call))).ToArray()
			))
			.ToArray();
		gate.SetResult();

		return await Task.WhenAll(calls);
	}

	private static void AssertEachCallReturnsItsOwnValue(Result<int>[][] results) =>
		Assert.All(results, (forCall, call) =>
			Assert.All(forCall, (result, key) => result.AssertOk(Value(key, call)))
		);

	public class No_Size_Limit
	{
		[Fact]
		public void GetOrCreate__Each_Call_Returns_Its_Own_Value__Later_Calls_Return_Stored_Value()
		{
			// Arrange
			using var mc = new MemoryCache(new MemoryCacheOptions());
			var cache = new WrapCache<int>(mc);

			// Act
			var results = RunTogether(cache);

			// Assert
			AssertEachCallReturnsItsOwnValue(results);
			Assert.All(Enumerable.Range(0, Keys), key =>
			{
				var stored = cache.GetValue<int>(key).AssertOk();
				Assert.InRange(stored, Value(key, 0), Value(key, CallsPerKey - 1));
				cache.GetOrCreate(key, () => -1).AssertOk(stored);
			});
		}

		[Fact]
		public async Task GetOrCreateAsync__Each_Call_Returns_Its_Own_Value__Later_Calls_Return_Stored_Value()
		{
			// Arrange
			using var mc = new MemoryCache(new MemoryCacheOptions());
			var cache = new WrapCache<int>(mc);

			// Act
			var results = await RunTogetherAsync(cache);

			// Assert
			AssertEachCallReturnsItsOwnValue(results);
			await Assert.AllAsync(Enumerable.Range(0, Keys), async key =>
			{
				var stored = cache.GetValue<int>(key).AssertOk();
				Assert.InRange(stored, Value(key, 0), Value(key, CallsPerKey - 1));
				(await cache.GetOrCreateAsync(key, () => Task.FromResult(-1))).AssertOk(stored);
			});
		}
	}

	public class Full_Size_Limit
	{
		/// <summary>Fill the cache, with a task that finishes when one of those entries is removed to make room.</summary>
		private static Task Fill(WrapCache<int> cache)
		{
			var removed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			Assert.All(Enumerable.Range(1, SizeLimit), x =>
				cache.SetValue(-x, x, new MemoryCacheEntryOptions { Size = 1 }
					.RegisterPostEvictionCallback((_, _, reason, _) => _ = reason == EvictionReason.Capacity && removed.TrySetResult()))
			);
			Assert.All(Enumerable.Range(1, SizeLimit), x => cache.GetValue<int>(-x).AssertOk(x));
			return removed.Task;
		}

		[Fact]
		public async Task GetOrCreate__Entries_Removed_Meanwhile__Each_Call_Returns_Its_Own_Value()
		{
			// Arrange
			using var mc = new MemoryCache(new MemoryCacheOptions { SizeLimit = SizeLimit });
			var cache = new WrapCache<int>(mc);
			var removed = Fill(cache);

			// Act
			var results = RunTogether(cache);

			// Assert
			AssertEachCallReturnsItsOwnValue(results);
			await removed.WaitAsync(Timeout, TestContext.Current.CancellationToken);
			Assert.InRange(mc.Count, 0, SizeLimit);
		}

		[Fact]
		public async Task GetOrCreateAsync__Entries_Removed_Meanwhile__Each_Call_Returns_Its_Own_Value()
		{
			// Arrange
			using var mc = new MemoryCache(new MemoryCacheOptions { SizeLimit = SizeLimit });
			var cache = new WrapCache<int>(mc);
			var removed = Fill(cache);

			// Act
			var results = await RunTogetherAsync(cache);

			// Assert
			AssertEachCallReturnsItsOwnValue(results);
			await removed.WaitAsync(Timeout, TestContext.Current.CancellationToken);
			Assert.InRange(mc.Count, 0, SizeLimit);
		}
	}
}
