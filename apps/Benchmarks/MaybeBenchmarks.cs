// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;

namespace Benchmarks;

[MemoryDiagnoser]
public class MaybeBenchmarks
{
	private readonly int number = 42;

	private readonly string text = "wrap";

	private readonly Maybe<int> some = M.Wrap(42);

	private readonly Maybe<int> none = M.None;

	private static readonly Task<Maybe<int>> CachedSome =
		M.Wrap(43).AsTask();

	private static readonly Task<int> CachedInt =
		Task.FromResult(43);

	[Benchmark]
	public Maybe<int> WrapInt() =>
		M.Wrap(number);

	[Benchmark]
	public Maybe<string> WrapString() =>
		M.Wrap(text);

	[Benchmark]
	public Maybe<string?> WrapNull() =>
		M.Wrap<string?>(null);

	[Benchmark]
	public Maybe<int> Map() =>
		some.Map(x => x + 1);

	[Benchmark]
	public Maybe<int> Bind() =>
		some.Bind(x => M.Wrap(x + 1));

	[Benchmark]
	public int MatchSome() =>
		some.Match(fNone: () => 0, fSome: x => x);

	[Benchmark]
	public int MatchNone() =>
		none.Match(fNone: () => 0, fSome: x => x);

	[Benchmark]
	public int Chain() =>
		some.Map(x => x + 1).Bind(x => M.Wrap(x * 2)).Match(fNone: () => 0, fSome: x => x);

	[Benchmark]
	public Maybe<int> Linq() =>
		from x in some
		from y in M.Wrap(x + 1)
		select x + y;

	[Benchmark]
	public Task<Maybe<int>> AsyncMap() =>
		some.AsTask().MapAsync(x => x + 1);

	[Benchmark]
	public Task<Maybe<int>> AsyncAudit() =>
		some.AsTask().AuditAsync((Maybe<int> _) => { });

	// one benchmark for each …Async family on Task<Maybe<T>>, so a closure or other allocation added to any of them fails the
	// Allocations check (see Check-Allocations.ps1)

	[Benchmark]
	public Task<Maybe<int>> AsyncBind() =>
		some.AsTask().BindAsync(x => M.Wrap(x + 1));

	[Benchmark]
	public Task<Maybe<int>> AsyncFilter() =>
		some.AsTask().FilterAsync(x => x > 0);

	[Benchmark]
	public Task<int> AsyncMatch() =>
		some.AsTask().MatchAsync(() => 0, x => x);

	[Benchmark]
	public Task<Result<int>> AsyncToResult() =>
		some.AsTask().ToResultAsync(() => R.Fail("None."));

#if !WRAP_V1
	[Benchmark]
	public Task<Maybe<int>> AsyncMonadToMaybe() =>
		Task.FromResult<IMonad<int>>(new Some<int>(42)).ToMaybeAsync();

	[Benchmark]
	public Task<int> AsyncExpect() =>
		some.AsTask().ExpectAsync("the value is set");

	[Benchmark]
	public Task<Maybe<int>> AsyncInspect() =>
		some.AsTask().InspectAsync(_ => { });

	[Benchmark]
	public Task<Maybe<int>> AsyncInspectNone() =>
		some.AsTask().InspectNoneAsync(() => { });

	[Benchmark]
	public Task<Maybe<int>> AsyncOrElse() =>
		some.AsTask().OrElseAsync(() => M.Wrap(0));

	[Benchmark]
	public Task<int> AsyncUnwrap() =>
		some.AsTask().UnwrapAsync();

	[Benchmark]
	public Task<int> AsyncUnwrapOrElse() =>
		some.AsTask().UnwrapOrElseAsync(() => 0);

	[Benchmark]
	public Task<bool> AsyncIsSomeAnd() =>
		some.AsTask().IsSomeAndAsync(x => x > 0);

	[Benchmark]
	public Task<bool> AsyncIsNoneOr() =>
		some.AsTask().IsNoneOrAsync(x => x > 0);

	[Benchmark]
	public Task<bool> AsyncIsTrue() =>
		M.Wrap(true).AsTask().IsTrueAsync();

	[Benchmark]
	public Task<bool> AsyncIsFalse() =>
		M.Wrap(false).AsTask().IsFalseAsync();

	// a plain Maybe with an async callback whose task is cached, so anything measured is allocated by Wrap

	[Benchmark]
	public Task<Maybe<int>> AsyncBindOnValue() =>
		some.BindAsync(_ => CachedSome);

	[Benchmark]
	public Task<int> AsyncMatchOnValue() =>
		some.MatchAsync(() => 0, _ => CachedInt);
#endif

	[Benchmark]
	public int Foreach()
	{
		foreach (var x in some)
		{
			return x;
		}

		return 0;
	}

	[Benchmark]
	public Result<int> ToResult() =>
		none.ToResult("MaybeBenchmarks", "ToResult");

	[Benchmark]
	public int UnwrapNone() =>
#if WRAP_V1
		none.Unwrap(() => 0); // 1.x has no UnwrapOrElse
#else
		none.UnwrapOrElse(() => 0);
#endif
}
