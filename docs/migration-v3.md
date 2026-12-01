# Moving from Wrap 2.x to 3.0

Wrap 3 removes every name marked `[Obsolete]` in 2.x. Before you upgrade, build against Wrap 2.x and fix each CS0618 warning: the warning names the replacement, and the table below lists them all. Then upgrade every Wrap package to 3.0 together.

A library built against Wrap 2.x that calls one of these names must be rebuilt, or it throws `MissingMethodException` when the call runs.

## Maybe and Result

`fFail` replaces `fNone` for a `Result`. Each name has the same `…Async` forms as its replacement.

| Wrap 2.x | Wrap 3.0 |
|---|---|
| `If(fTest, fTrue, fFalse)` | `Bind(x => fTest(x) ? fTrue(x) : fFalse(x))` |
| `If(fTest, fThen)` | `Bind(x => fTest(x) ? fThen(x) : x)` |
| `IfNot(fTest, fThen)` | `Bind(x => fTest(x) ? x : fThen(x))` |
| `MapIf(fTest, f)` | `Filter(fTest).Map(f)` |
| `BindIf(fTest, f)` | `Filter(fTest).Bind(f)` |
| `MatchIf(fNone, fTest, fTrue, fFalse)` | `Match(fNone, x => fTest(x) ? fTrue(x) : fFalse(x))` |
| `IfSome(f)`, `IfOk(f)` | `Inspect(f)` |
| `IfNone(f)` | `InspectNone(f)` |
| `IfFailed(f)` | `InspectFailure(f)` |
| `Unwrap(fallback)` | `UnwrapOrElse(fallback)` |
| `result.Unwrap(fFail, fValue)` | `result.InspectFailure(fFail).UnwrapOrElse(_ => fValue())` |
| `Unsafe().Unwrap()` | `Unwrap()`, `Expect(message)` or `foreach` |
| `Unsafe().UnwrapSingle(…)` | `Bind(x => x.SingleOrNone())` on a Maybe, or `Bind(x => x.SingleOrNone().ToResult(…))` on a Result, then `Unwrap()` |

`Unsafe()` on `Either` stays.

## Lists of Maybe and Result

| Wrap 2.x | Wrap 3.0 |
|---|---|
| `Filter()` | `Values()` |
| `Filter(fTest)` | `Values().Where(fTest)` |
| `FilterMap(fTest, f)` | `Values().Where(fTest).Select(f)` |
| `FilterBind(fTest, f)` | `Values().Where(fTest).Select(f).Values()` |

`FilterMap(f)` with one callback is not removed: it runs `f`, which returns a `Maybe`, on any list.
