# Moving from Wrap 1.x to 2.0

Wrap 2 needs **.NET 11** (C# 15). If you can't move to .NET 11, stay on Wrap 1.x.

Upgrade every Wrap package to 2.0.0 together, then build. Most changes give a compile error, and part 1 says what to write instead. The changes in part 2 compile but behave differently, so read them even when your build is clean.

## 1. Fix the compile errors

### Maybe, Result and Either are structs

They can no longer be `null`, and `default` has a meaning: `default(Maybe<T>)` is `None`, and `default(Result<T>)` is a failure.

| Wrap 1.x | Wrap 2.0 |
|---|---|
| `if (maybe is null)` | Remove it: a `Maybe<T>` is never `null` |
| `Maybe<T>?` | `Maybe<T>` |
| A class that inherits from `Maybe<T>` or `Result<T>` | Not possible: use the cases `Some<T>`, `None`, `Ok<T>` and `Failure` |

`switch` and `is` work on the cases, and the compiler checks that a `switch` covers them all:

```csharp
var text = result switch
{
    Ok<int>(var x) => $"Got {x}",
    Failure f => f.Message
};
```

### Renamed

| Wrap 1.x | Wrap 2.0 |
|---|---|
| `failure.Msg(…)` | `failure.WithMessage(…)` |
| `failure.Arg(…)` | `failure.WithArgs(…)` |
| `failure.Ctx(…)` | `failure.WithContext(…)` |
| `failure.Lvl(…)` | `failure.WithLevel(…)` |
| `IUintId`, `IUintId<TId>` | `IUIntId`, `IUIntId<TId>` |
| `Wrap.Linq.ResultExtensions` | `Wrap.Linq.ResultToResultExtensions` |

The assertion classes in `Wrap.Testing` are renamed too (`MaybeAssertionExtensions` and so on). You only notice if you call them by class name.

### Removed or moved

| Wrap 1.x | Wrap 2.0 |
|---|---|
| `M.Match(…)`, `R.Match(…)`, `E.Match(…)` | `maybe.Match(…)`, `result.Match(…)`, `either.Match(…)` |
| `IEither.Match(…)` | `TryGetLeft(out …)` and `TryGetRight(out …)` |
| `Either<L, R> e = value;` (implicit conversion) | `E.WrapLeft<L, R>(value)` or `E.WrapRight<L, R>(value)` |
| `result.Audit(x => …)` (one callback) | `Inspect`, `InspectFailure` or `InspectNone` |
| `ContinueIf(…)` | `Filter(…)` |
| `from x in maybe select …` into a `Result` | `maybe.ToResult(…).Map(…)` |
| `F.Bind(…)`, `Monad.Bind(…)` | `Wrap(…)` |
| `maybe.Unwrap(none => …)` | `maybe.UnwrapOrElse(() => …)` |
| `result.GetSingle<List<int>, int>()` | `result.GetSingle(x => x.Value<int>())` |
| `list.UnwrapSingle(…)` | `list.Bind(x => x.SingleOrNone())`, then `Unwrap()`, `Expect(…)` or `UnwrapOrElse(…)` |
| `F.Log`, `R.Pass`, logging in `Audit` | Log it with your own `ILogger`: a `Failure` has a `Level`, and `level.ToMsLevel()` converts it for `Microsoft.Extensions.Logging`. From 3.0, `logger.Log(failure)` does this for you |
| `FailureGenerator`, `NoneGenerator` (Testing) | `R.Fail(…)` and `M.None` |

### Names marked obsolete

Some names, such as `If`, `MapIf`, `MatchIf`, `IfSome`, `IfOk` and `Unsafe()`, are marked obsolete in 2.x. They still compile, with a warning that names what to use instead, and are removed in 3.0: see [Moving from Wrap 2.x to 3.0](migration-v3.md).

### The cache

`WrapCache` returns `Result<T>` instead of `Maybe<T>`, and `LastFailure` is gone.

```csharp
// Wrap 1.x
var user = cache.GetOrCreate(key, () => M.Wrap(LoadUser()));

// Wrap 2.0: the factory returns T or Result<T>
var user = cache.GetOrCreate(key, () => LoadUser());
```

A failure from the factory comes back to you and isn't cached. There is no locking any more, so a factory can run twice when two calls for a missing key arrive together.

### Your own Dapper ID handler

If you wrote a handler that derives from `IdTypeHandler`, pass the database type to the base constructor and delete your `SetValue`:

```csharp
public sealed class MyIdHandler() : IdTypeHandler<MyId, int>(DbType.Int32) { … }
```

### Named arguments

Parameter names now match across each family, so a call that names its arguments may not compile. For example, `Unwrap(getValue: …)` is `UnwrapOrElse(fNone: …)`. Use the new name your editor shows.

## 2. Check the changes that still compile

These won't show up as errors. Search your code for each one.

1. **`MatchIf` takes `fTrue` first.** `MatchIf(test, fFalse, fTrue)` must become `MatchIf(test, fTrue, fFalse)`, the same order as `If`. If you pass them by position, both still compile, but the branches swap. `MatchIf` is obsolete in 2.x and removed in 3.0. Replacing it with `Match(fNone, x => test(x) ? fTrue(x) : fFalse(x))` (`fFail` for a `Result`) avoids the question.
2. **Numbers and dates use `F.DefaultCulture`, not the server's culture.** `ToString()`, `F.Format`, `HiddenForMonad` and the MVC binders all use it. It is `en-GB` unless you set it, so set it once at startup if your app expects something else:
   ```csharp
   F.DefaultCulture = CultureInfo.GetCultureInfo("fr-FR");
   ```
3. **Bad input fails instead of becoming `None` or zero.**
   - Invalid JSON for a `Maybe<T>` or an ID throws `JsonException`. It used to read as `0` or `Guid.Empty`.
   - An MVC value that doesn't parse is a ModelState error (a 400 with `[ApiController]`). It used to bind as `None`. A missing or empty value is still `None`.
   - A Dapper ID stored as text that doesn't fit, such as `"3000000000"` for an `IntId`, throws `OverflowException`. It used to become `0`.
4. **Failures from exceptions have a `Kind`.** `R.Try` and `R.Fail(ex)` set it to `Timeout`, `Cancelled` or `Unexpected`. `Kind` is part of equality, so a test that compares one of these with a failure built by hand will fail.
5. **`Bind` and `Map` on a list of `Maybe<T>` run on every item.** Use `Values()` to skip the `None` items, for example `maybes.Values().Where(test).Select(f)`.
6. **`ToResult` no longer catches** an exception thrown by its `fNone` handler. It reaches you, as it does in `Bind`.
7. **UTC stays UTC.** `M.ParseDateTime("…Z")` no longer converts to server time, and `M.ParseDateTimeOffset` reads a time with no offset as UTC.

## 3. Testing packages

The Testing packages are for xunit v3 projects only, and your test project must reference xunit v3 itself. `Wrap.Id.Testing` works with any framework.

The [CHANGELOG](../CHANGELOG.md) has every change in full.
