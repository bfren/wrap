// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;

#pragma warning disable CS0618 // Unsafe() is obsolete in 2.x but is what 1.x has, and AppBenchmarkv1 builds this file too

namespace Benchmarks;

[MemoryDiagnoser]
public class ResultBenchmarks
{
	private readonly int number = 42;

	private readonly string text = "wrap";

	private readonly Result<int> ok = R.Wrap(42);

	private readonly Result<int> failure = R.Fail("Something went wrong.");

	[Benchmark]
	public Result<int> WrapInt() =>
		R.Wrap(number);

	[Benchmark]
	public Result<string> WrapString() =>
		R.Wrap(text);

	[Benchmark]
	public Result<int> Fail() =>
		R.Fail("Something went wrong.");

	[Benchmark]
	public Result<int> Map() =>
		ok.Map(x => x + 1);

	[Benchmark]
	public Result<int> Bind() =>
		ok.Bind(x => R.Wrap(x + 1));

	[Benchmark]
	public int MatchOk() =>
		ok.Match(fFail: _ => 0, fOk: x => x);

	[Benchmark]
	public int MatchFailure() =>
		failure.Match(fFail: _ => 0, fOk: x => x);

	[Benchmark]
	public int Chain() =>
		ok.Map(x => x + 1).Bind(x => R.Wrap(x * 2)).Match(fFail: _ => 0, fOk: x => x);

	[Benchmark]
	public Result<int> Linq() =>
		from x in ok
		from y in R.Wrap(x + 1)
		select x + y;

	[Benchmark]
	public Task<Result<int>> AsyncMap() =>
		ok.AsTask().MapAsync(x => x + 1);

	[Benchmark]
	public Task<Result<int>> AsyncAudit() =>
		ok.AsTask().AuditAsync((Result<int> _) => { });

	// one benchmark for each …Async family on Task<Result<T>>, so a closure or other allocation added to any of them fails the
	// Allocations check (see Check-Allocations.ps1)

	[Benchmark]
	public Task<Result<int>> AsyncBind() =>
		ok.AsTask().BindAsync(x => R.Wrap(x + 1));

	[Benchmark]
	public Task<Result<int>> AsyncFilter() =>
		ok.AsTask().FilterAsync(x => x > 0);

	[Benchmark]
	public Task<int> AsyncMatch() =>
		ok.AsTask().MatchAsync(_ => 0, x => x);

	[Benchmark]
	public Task<Maybe<int>> AsyncToMaybe() =>
		ok.AsTask().ToMaybeAsync(_ => { });

#if !WRAP_V1
	[Benchmark]
	public Task<Result<int>> AsyncMonadToResult() =>
		Task.FromResult<IMonad<int>>(new Ok<int>(42)).ToResultAsync();

	[Benchmark]
	public Task<int> AsyncExpect() =>
		ok.AsTask().ExpectAsync("the value is set");

	[Benchmark]
	public Task<Result<int>> AsyncInspect() =>
		ok.AsTask().InspectAsync(_ => { });

	[Benchmark]
	public Task<Result<int>> AsyncInspectFailure() =>
		ok.AsTask().InspectFailureAsync(_ => { });

	[Benchmark]
	public Task<Result<int>> AsyncOrElse() =>
		ok.AsTask().OrElseAsync(_ => R.Wrap(0));

	[Benchmark]
	public Task<int> AsyncUnwrap() =>
		ok.AsTask().UnwrapAsync();

	[Benchmark]
	public Task<int> AsyncUnwrapOrElse() =>
		ok.AsTask().UnwrapOrElseAsync(_ => 0);

	[Benchmark]
	public Task<Maybe<int>> AsyncToMaybeNoHandler() =>
		ok.AsTask().ToMaybeAsync();

	[Benchmark]
	public Task<Result<int>> AsyncGetSingle() =>
		R.Wrap<int[]>([42]).AsTask().GetSingleAsync(x => x.Value<int>());
#endif

	[Benchmark]
	public int UnsafeUnwrap() =>
		ok.Unsafe().Unwrap();

#pragma warning disable CS0618 // obsolete in 2.x, kept to compare with Wrap 1.x until they are removed in 3.0
	[Benchmark]
	public Result<int> If() =>
		ok.If(x => x > 0, x => R.Wrap(x + 1));

	[Benchmark]
	public Result<int> MapIf() =>
		ok.MapIf(x => x > 0, x => x + 1);

	[Benchmark]
	public int MatchIf() =>
		ok.MatchIf(_ => 0, x => x > 0, x => x, x => x + 1);
#pragma warning restore CS0618

	[Benchmark]
	public Maybe<int> ToMaybe() =>
		ok.ToMaybe(_ => { });

#pragma warning disable CS0618 // also built against Wrap 1.x, which has no UnwrapOrElse
	[Benchmark]
	public int UnwrapFailure() =>
		failure.Unwrap(_ => 0);
#pragma warning restore CS0618
}
