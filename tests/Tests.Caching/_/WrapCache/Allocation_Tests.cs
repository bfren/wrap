// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Caching.Memory;

namespace Wrap.Caching.WrapCache_Tests;

// a cache is read far more often than it is filled, so a hit must not pay for what only a miss needs (#341)
public class Allocation_Tests
{
	private static readonly MemoryCacheEntryOptions Options =
		new() { Size = 1 };

	private static WrapCache<string> CreateCache(string key)
	{
		var cache = new WrapCache<string>(new MemoryCache(new MemoryCacheOptions()));
		cache.SetValue(key, Rnd.Str);
		return cache;
	}

	private static long Measure(Action act)
	{
		// the first call allocates cached delegates and other one-off objects
		act();

		var before = GC.GetAllocatedBytesForCurrentThread();
		act();
		return GC.GetAllocatedBytesForCurrentThread() - before;
	}

	[Fact]
	public void GetOrCreate__Value_Exists__Allocates_The_Same_For_Every_Overload()
	{
		// Arrange
		var key = Rnd.Str;
		var cache = CreateCache(key);
		Func<string> f0 = () => Rnd.Str;
		Func<Result<string>> f1 = () => Rnd.Str;

		// Act
		var r0 = Measure(() => cache.GetOrCreate(key, f0));
		var r1 = Measure(() => cache.GetOrCreate(key, f1));
		var r2 = Measure(() => cache.GetOrCreate(key, f0, Options));
		var r3 = Measure(() => cache.GetOrCreate(key, f1, Options));

		// Assert - r3 needs no wrapper or default options; it allocates nothing in Release (see CacheBenchmarks), but
		// not in Debug, where the JIT doesn't optimise
		Assert.Equal(r3, r0);
		Assert.Equal(r3, r1);
		Assert.Equal(r3, r2);
	}

	[Fact]
	public void GetOrCreateAsync__Value_Exists__Allocates_The_Same_For_Every_Overload()
	{
		// Arrange
		var key = Rnd.Str;
		var cache = CreateCache(key);
		Func<Task<string>> f0 = () => Task.FromResult(Rnd.Str);
		Func<Task<Result<string>>> f1 = () => R.Wrap(Rnd.Str).AsTask();

		// Act
		var r0 = Measure(() => cache.GetOrCreateAsync(key, f0));
		var r1 = Measure(() => cache.GetOrCreateAsync(key, f1));
		var r2 = Measure(() => cache.GetOrCreateAsync(key, f0, Options));
		var r3 = Measure(() => cache.GetOrCreateAsync(key, f1, Options));

		// Assert - r3 needs no wrapper or default options, so it allocates only the task (and, in
		// Debug, its state machine)
		Assert.Equal(r3, r0);
		Assert.Equal(r3, r1);
		Assert.Equal(r3, r2);
	}
}
