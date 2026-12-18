// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;

namespace Benchmarks;

[MemoryDiagnoser]
public class ResultBenchmarks
{
	private readonly int number = 42;

	private readonly string text = "wrap";

	private readonly Result<int> ok = R.Wrap(42);

	private readonly Result<int> failure = R.Fail("Something went wrong.");

	private static readonly Task<Result<int>> CachedOk =
		R.Wrap(43).AsTask();

	private static readonly Task<int> CachedInt =
		Task.FromResult(43);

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

	// a plain Result with an async callback whose task is cached, so anything measured is allocated by Wrap

	[Benchmark]
	public Task<Result<int>> AsyncBindOnValue() =>
		ok.BindAsync(_ => CachedOk);

	[Benchmark]
	public Task<int> AsyncMatchOnValue() =>
		ok.MatchAsync(_ => 0, _ => CachedInt);

	[Benchmark]
	public Task<Maybe<int>> AsyncToMaybeNoHandler() =>
		ok.AsTask().ToMaybeAsync();

	[Benchmark]
	public Task<Result<int>> AsyncGetSingle() =>
		R.Wrap<int[]>([42]).AsTask().GetSingleAsync(x => x.Value<int>());

	[Benchmark]
	public Task<bool> AsyncIsOkAnd() =>
		ok.AsTask().IsOkAndAsync(x => x > 0);

	[Benchmark]
	public Task<bool> AsyncIsFailureAnd() =>
		failure.AsTask().IsFailureAndAsync(f => f.Level > 0);

	[Benchmark]
	public Task<bool> AsyncIsTrue() =>
		R.True.AsTask().IsTrueAsync();

	[Benchmark]
	public Task<bool> AsyncIsFalse() =>
		R.False.AsTask().IsFalseAsync();

	// F.Format checks every placeholder before it fills any in: the check should allocate nothing

	private readonly Failure numbered =
		R.Fail("{0} has {1} of {2}", "Pen", 5, "x");

	private readonly Failure named =
		R.Fail("{Name} has {Count} of {Other}", "Pen", 5, "x");

	[Benchmark]
	public string FailureToStringNumbered() =>
		numbered.ToString();

	[Benchmark]
	public string FailureToStringNamed() =>
		named.ToString();
#endif

	[Benchmark]
	public Maybe<int> ToMaybe() =>
		ok.ToMaybe(_ => { });

	[Benchmark]
	public int UnwrapFailure() =>
#if WRAP_V1
		failure.Unwrap(_ => 0); // 1.x has no UnwrapOrElse
#else
		failure.UnwrapOrElse(_ => 0);
#endif
}
