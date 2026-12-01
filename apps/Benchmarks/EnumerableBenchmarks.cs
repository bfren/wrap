// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;

#pragma warning disable CS0618 // Filter and FilterMap are obsolete in 2.x but are what 1.x has, and AppBenchmarkv1 builds this file too

namespace Benchmarks;

[MemoryDiagnoser]
public class EnumerableBenchmarks
{
	// half Some, half None / Failure, so both paths are measured
	private readonly List<Maybe<int>> maybes =
		[.. Enumerable.Range(0, 1_000).Select(x => x % 2 == 0 ? M.Wrap(x) : M.None)];

	private readonly List<Result<int>> results =
		[.. Enumerable.Range(0, 1_000).Select(x => x % 2 == 0 ? R.Wrap(x) : R.Fail("Odd number."))];

	[Benchmark]
	public int MaybeFilter() =>
		maybes.Filter(x => x > 100).Count();

	[Benchmark]
	public int MaybeMap() =>
		maybes.Map(x => x + 1).Count();

	[Benchmark]
	public async Task<int> MaybeAsyncMap() =>
		(await Task.FromResult<IEnumerable<Maybe<int>>>(maybes).MapAsync(x => x + 1)).Count();

	[Benchmark]
	public int MaybeFilterMap() =>
		maybes.FilterMap(x => x > 100, x => x + 1).Count();

	[Benchmark]
	public void MaybeIterate() =>
		maybes.Iterate(_ => { });

	[Benchmark]
	public int ResultFilter() =>
		results.Filter(x => x > 100).Count();

	[Benchmark]
	public int ResultMap() =>
		results.Map(x => x + 1).Count();

	[Benchmark]
	public async Task<int> ResultAsyncMap() =>
		(await Task.FromResult<IEnumerable<Result<int>>>(results).MapAsync(x => x + 1)).Count();

	[Benchmark]
	public int ResultFilterMap() =>
		results.FilterMap(x => x > 100, x => x + 1).Count();

	[Benchmark]
	public void ResultIterate() =>
		results.Iterate(_ => { });

	// one benchmark for each …Async family on a Task of a list, so a closure or other allocation added to any of them fails the
	// Allocations check (see Check-Allocations.ps1)

	[Benchmark]
	public async Task<int> MaybeAsyncBind() =>
		(await Task.FromResult<IEnumerable<Maybe<int>>>(maybes).BindAsync(x => M.Wrap(x + 1))).Count();

	[Benchmark]
	public Task MaybeAsyncIterate() =>
		Task.FromResult<IEnumerable<Maybe<int>>>(maybes).IterateAsync(_ => { });

	[Benchmark]
	public async Task<int> ResultAsyncBind() =>
		(await Task.FromResult<IEnumerable<Result<int>>>(results).BindAsync(x => R.Wrap(x + 1))).Count();

	[Benchmark]
	public Task ResultAsyncIterate() =>
		Task.FromResult<IEnumerable<Result<int>>>(results).IterateAsync(_ => { });

#if !WRAP_V1
	[Benchmark]
	public async Task<int> MaybeAsyncValues() =>
		(await Task.FromResult<IEnumerable<Maybe<int>>>(maybes).ValuesAsync()).Count();

	[Benchmark]
	public async Task<int> ResultAsyncValues() =>
		(await Task.FromResult<IEnumerable<Result<int>>>(results).ValuesAsync()).Count();

	[Benchmark]
	public async Task<int> ResultAsyncFailures() =>
		(await Task.FromResult<IEnumerable<Result<int>>>(results).FailuresAsync()).Count();

	[Benchmark]
	public async Task<int> ResultAsyncPartition() =>
		(await Task.FromResult<IEnumerable<Result<int>>>(results).PartitionAsync()).Values.Count();
#endif
}
