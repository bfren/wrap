// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;

#pragma warning disable CS0618 // Unsafe() is obsolete in 2.x but is what 1.x has, and AppBenchmarkv1 builds this file too

namespace Benchmarks;

[MemoryDiagnoser]
public class MaybeBenchmarks
{
	private readonly int number = 42;

	private readonly string text = "wrap";

	private readonly Maybe<int> some = M.Wrap(42);

	private readonly Maybe<int> none = M.None;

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
#endif

	[Benchmark]
	public int UnsafeUnwrap() =>
		some.Unsafe().Unwrap();

	[Benchmark]
	public int UnsafeForeach()
	{
		foreach (var x in some.Unsafe())
		{
			return x;
		}

		return 0;
	}

	[Benchmark]
	public int Foreach()
	{
		foreach (var x in some)
		{
			return x;
		}

		return 0;
	}

#pragma warning disable CS0618 // obsolete in 2.x, kept to compare with Wrap 1.x until they are removed in 3.0
	[Benchmark]
	public Maybe<int> If() =>
		some.If(x => x > 0, x => M.Wrap(x + 1));

	[Benchmark]
	public Maybe<int> MapIf() =>
		some.MapIf(x => x > 0, x => x + 1);

	[Benchmark]
	public int MatchIf() =>
		some.MatchIf(() => 0, x => x > 0, x => x, x => x + 1);
#pragma warning restore CS0618

	[Benchmark]
	public Result<int> ToResult() =>
		none.ToResult("MaybeBenchmarks", "ToResult");

#pragma warning disable CS0618 // also built against Wrap 1.x, which has no UnwrapOrElse
	[Benchmark]
	public int UnwrapNone() =>
		none.Unwrap(() => 0);
#pragma warning restore CS0618
}
