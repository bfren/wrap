# Moving from Wrap 2.x to 3.0

Wrap 3 removes every name marked `[Obsolete]` in 2.x, `Either`, `Iterate`, `MaybeJsonConverterFactory` and the `Wrap.Mvc` package, and renames `F.DefaultCulture` (see [Culture](#culture)). Before you upgrade, build against Wrap 2.x and fix each CS0618 warning: the warning names the replacement, and the table below lists them all. Then upgrade every Wrap package to 3.0 together.

A library built against Wrap 2.x that calls one of these names must be rebuilt, or it throws `MissingMethodException` when the call runs.

`Wrap.Id` no longer depends on `Wrap.Maybe`. If your project got `Wrap.Maybe` only through `Wrap.Id` or `Wrap.Id.Testing`, add a reference to it, or the compiler can't find `Maybe<T>`. Nothing changes if you use the `Wrap` package.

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

`M.ParseBool`, `M.ParseInt32` and the other parse functions for a single type are replaced by `M.Parse<T>`, so `M.ParseInt32(s)` becomes `M.Parse<int>(s)`. Each type now reads with its own default number styles, so `M.Parse<decimal>` accepts a trailing sign such as `"1-"` and rejects an exponent such as `"1e10"`. The date and time functions read as before, but now take a culture as a second argument, so CA1304 (Specify CultureInfo), which the `recommended` analysis level turns on, warns on each call that passes none. Pass `F.DisplayCulture` to keep reading as before, or turn the rule off with `dotnet_diagnostic.CA1304.severity = none`.

## Either

`Either<TLeft, TRight>`, `Left<T>`, `Right<T>`, `E`, `IEither`, `Unsafe()`, `ToEither()`, `UnsafeUnwrapSingleException`, the `AssertLeft` and `AssertRight` assertions, and the `Wrap.Either` and `Wrap.Either.Testing` packages are removed. Remove any reference to those two packages: `Wrap.Either` 2.x would load `Wrap.Common` 3.0, which has no `IEither`, and throw `TypeLoadException` when it runs. C# union types cover what `Either` was for, so declare your own:

```csharp
public sealed record class NotFound(string Key);
public union UserLookup(NotFound, User);

var name = lookup switch
{
    NotFound n => n.Key,
    User u => u.Name
};
```

A `switch` over it is checked for exhaustiveness, as it was over `Either`. Where the left side is a failure, use `Result<T>` instead.

The public `UnsafeUnwrapException(left)` and `UnsafeUnwrapException(left, inner)` constructors are removed too, because only `Unsafe()` used them. So is `IWithException`, which only `Unsafe()` read: use `Failure.Exception` directly.

## Lists of Maybe and Result

| Wrap 2.x | Wrap 3.0 |
|---|---|
| `Filter()` | `Values()` |
| `Filter(fTest)` | `Values().Where(fTest)` |
| `FilterMap(fTest, f)` | `Values().Where(fTest).Select(f)` |
| `FilterBind(fTest, f)` | `Values().Where(fTest).Select(f).Values()` |

`FilterMap(f)` with one callback is not removed: it runs `f`, which returns a `Maybe`, on any list.

`Iterate` and `IterateAsync` are removed too. They were not marked `[Obsolete]` in 2.x, so the compiler gives CS1061 rather than CS0618. Loop over the values instead: `maybes.Iterate(f)` becomes `foreach (var x in maybes.Values()) f(x);`, and on a task, `foreach (var x in await task.ValuesAsync()) await f(x);`.

## JSON

`MaybeJsonConverterFactory` is removed. `Maybe<T>` is marked with `MaybeJsonConverter<T>`, so it is written as its value or `null` without the factory: delete any line that adds it, such as `options.Converters.Add(new MaybeJsonConverterFactory())`. `AddWrapConverters` is unchanged.

## Culture

`F.DefaultCulture` is now `F.DisplayCulture`, and it is only for text people read or type: `F.Format`, `ToString()` and `M.Parse…`. Rename it where you set it. There is no `[Obsolete]` alias in 2.x, so the compiler gives CS0117 rather than CS0618.

Values a machine reads back now always use the invariant culture, whatever you set: typed IDs (`Parse`, `TryParse` and ASP.NET Core binding) and `Wrap.Id.Dapper` reading database text. With the default culture nothing changes. If you set your own culture, such as `de-DE`, an ID in a URL or the database is no longer read with it, so `"42.5"` is rejected rather than read as 425.

## MVC

The `Wrap.Mvc` package is removed. Remove any reference to it: `Wrap.Mvc` 2.x is built against Wrap 2.x, so it can fail at runtime with Wrap 3.0.

| `Wrap.Mvc` 2.x | Wrap 3.0 |
|---|---|
| `AddWrapModelBinders()`, for typed IDs | Delete it: MVC binds typed IDs itself |
| Binding a `Maybe<T>` | Bind `int?`, `string?` and so on, then call `M.Wrap` |
| Binding another `Monad` | Bind the value it holds, then wrap it: `Postcode.Wrap(value)` |
| `HiddenForMonad(m => m.UserId)` | `Html.Hidden("UserId", Model.UserId.Value)` |
| `TextBoxForMaybe`, `CheckBoxForMaybe` | MVC's own helpers, on the nullable property |
| Your own binder based on `WrapModelBinder<TValue>` | Implement MVC's `IModelBinder` |

**Find every `Maybe<T>` and `Monad` that isn't a typed ID in your action parameters and form models before you upgrade.** They still compile, but a `Maybe<T>` form property is always `None` and a `Monad` one is `null`, and ModelState stays valid, so the posted value is lost with no error. JSON bodies (`[FromBody]`) are not affected.

Don't replace `HiddenForMonad` with `HiddenFor`: `HiddenFor(m => m.UserId)` writes `UserId { Value = 42 }`, and `HiddenFor(m => m.UserId.Value)` names the field `UserId.Value`. Neither binds back.

A typed ID property is now `null` when its field is empty, which is a ModelState error if it isn't nullable. It used to keep its initial value.

## F.Format

The `replaceIfNullOrEmpty` parameter of `F.Format` is now `replaceIfNullOrWhiteSpace`, as it is also used when the format string is white space. Only a call that names the argument needs changing: the compiler gives CS1739 until you rename it.

A list is now written as its items, such as `[1, 2]`, leaving out any that are `null`. A `null` value leaves a numbered placeholder such as `{0}` in the text, as it already did a named one. This changes `Failure.ToString()` too, so check any test that compares its text.
