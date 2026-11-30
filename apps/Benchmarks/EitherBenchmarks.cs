// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#if !WRAP_V1
using BenchmarkDotNet.Attributes;

namespace Benchmarks;

// one benchmark for each …Async family on Task<Either<TLeft, TRight>>, and for the Unsafe ones that only Either still uses,
// so a closure or other allocation added to any of them fails the Allocations check (see Check-Allocations.ps1)
[MemoryDiagnoser]
public class EitherBenchmarks
{
	private readonly Either<string, int> right =
		new Right<int>(42);

	private readonly Either<string, int[]> rightList =
		new Right<int[]>([42]);

	[Benchmark]
	public Task<int> AsyncMatch() =>
		right.AsTask().MatchAsync(_ => 0, x => x);

	[Benchmark]
	public Task<int> AsyncUnsafeUnwrap() =>
		right.AsTask().Unsafe().UnwrapAsync();

	[Benchmark]
	public Task<Maybe<int>> AsyncUnsafeDiscard() =>
		right.AsTask().Unsafe().DiscardAsync();

	[Benchmark]
	public Task<int> AsyncUnsafeUnwrapSingle() =>
		rightList.AsTask().Unsafe().UnwrapSingleAsync(_ => 0);
}
#endif
