# Moving from Wrap 2.x to 3.0

Remove any reference to `Wrap.Either`, `Wrap.Either.Testing` and `Wrap.Mvc`, which 3.0 doesn't have, and upgrade every other Wrap package to 3.0 together. If you use `Wrap.Mvc`, read [MVC](#mvc) first: some of it needs doing before you upgrade.

Then build. Each name that 3.0 removes or renames gives a compiler error, and the sections below say what to write instead. Wrap 2.x gives no warning about them and doesn't have many of the new names, so make these changes after you upgrade.

Some changes compile but behave differently, so read [Async callbacks](#async-callbacks), [Lists](#lists-of-maybe-and-result), [Wrap on a list](#wrap-on-a-list), [JSON](#json), [Caching](#caching), [Culture](#culture), [Dapper](#dapper), [MVC](#mvc) and [F.Format](#fformat) even when your build is clean.

A library built against Wrap 2.x that calls one of the removed names must be rebuilt, or it throws `MissingMethodException` when the call runs.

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

`Maybe<None> m = M.None;` and `Result<Failure> r = R.Fail("…");` now give the compiler error CS0457, as the case and the value have the same type. They used to give `Some` and `Ok`: write `M.Wrap(M.None)` and `R.Wrap(failure)` to keep that, or `new Maybe<None>(M.None)` and `R.Fail<Failure>("…")` for `None` and a failure.

In the testing packages, `AssertOk(expected)` and `AssertSome(expected)` now return the value. Existing calls compile unchanged, but passing the method itself as an `Action<T>` doesn't: write `x => result.AssertOk(x)` instead of `result.AssertOk`.

## Async callbacks

With async callbacks, `BindAsync` and `MatchAsync` on a `Maybe<T>` or `Result<T>` now return the callback's own task. A callback that throws before it returns a task, such as one that isn't marked `async`, so throws from the call, not from the `await`. This matters only if you store the task and await it later: put the call inside the `try` too.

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

`Iterate` and `IterateAsync` are removed too. Loop over the values instead: `maybes.Iterate(f)` becomes `foreach (var x in maybes.Values()) f(x);`, and on a task, `foreach (var x in await task.ValuesAsync()) await f(x);`.

On a `Task` of a list, `MapAsync` and `BindAsync` with a sync callback now return a finished list: the callback runs once on every item before the task completes, where it used to run each time the list was read.

## Wrap on a list

`Wrap()` and `WrapAsync()` now always wrap the whole value in one `Monad<T>`. On a variable declared as `IEnumerable<T>`, or a task of one, they used to wrap each item and skip any that were `null`.

| Wrap 2.x | Wrap 3.0 |
|---|---|
| `items.Wrap()`, no `null` items | `items.Select(x => x.Wrap())` |
| `items.Wrap()`, skipping `null` items | `items.OfType<string>().Select(x => x.Wrap())`, with your own item type |
| `await task.WrapAsync()` | `(await task).Select(x => x.Wrap())` |

The compiler doesn't find every call: `var x = items.Wrap();` still compiles, but gives one `Monad<IEnumerable<T>>`. Search for `.Wrap()` and `.WrapAsync()` on an `IEnumerable<T>`. Calls on other types, such as `List<T>` and arrays, are not affected.

## JSON

`MaybeJsonConverterFactory` is removed. `Maybe<T>` is marked with `MaybeJsonConverter<T>`, so it is written as its value or `null` without the factory: delete any line that adds it, such as `options.Converters.Add(new MaybeJsonConverterFactory())`. `AddWrapConverters` is unchanged.

Without the converters, a `Maybe<T>` used to be written as `{"Value":42}` or `{}`, so check anything that reads JSON your app wrote that way. `MaybeJsonConverter<T>` and `MonadJsonConverter<TMonad, TValue>` now read and write values through `options.GetTypeInfo<T>()`, so calling one directly needs options that have a type resolver, such as `JsonSerializerOptions.Default`.

A `Result<T>` is written as before, unless you use `JsonIgnoreCondition.WhenWritingDefault`. `Ok(0)` or any other default value is then `{"Value":0}`, where it used to be `{}`, and a failure always has its `Level`. It can also be [read back](json-and-caching.md#json).

## Caching

A `WrapCache` entry stored without options now expires one hour after it is stored, however often it is read. It used to stay until the app restarted. Options you pass are used as they are, so to keep an entry with no expiry, pass options that set only `Size`.

## Culture

`F.DefaultCulture` is now `F.DisplayCulture`, and it is only for text people read or type: `F.Format`, `ToString()` and `M.Parse…`. Rename it where you set it: the compiler gives CS0117 until you do.

Values a machine reads back now always use the invariant culture, whatever you set: typed IDs (`Parse`, `TryParse` and ASP.NET Core binding) and `Wrap.Id.Dapper` reading database text. With the default culture nothing changes. If you set your own culture, such as `de-DE`, an ID in a URL or the database is no longer read with it, so `"42.5"` is rejected rather than read as 425.

The default is now Wrap's own fixed en-GB culture rather than the operating system's, so it formats the same on every server. Where .NET uses ICU (Linux, macOS and, by default, Windows 10 and later), some output changes. With ICU 74:

| | Wrap 2.x | Wrap 3.0 |
|---|---|---|
| Long dates | `Friday, 3 April 2026` | `Friday 3 April 2026` |
| First day of the week | Monday | Sunday |
| Short month | `Sept` | `Sep` |
| Decimal places for `N` and `P` | 3 | 2 |
| Infinity | `∞` | `Infinity` |
| Morning and afternoon | `am`, `pm` | `AM`, `PM` |
| `Name` | `en-GB` | empty |

To keep the operating system's, set `F.DisplayCulture = CultureInfo.GetCultureInfo("en-GB")` at startup.

## Dapper

The `Wrap.Id.Dapper` handlers now throw `FormatException` for a database value that isn't an ID, such as the text `abc`, or bytes for a `GuidId` that aren't 16 long. They used to return the default ID (`0` or `Guid.Empty`) with no error. Plain Dapper wraps the exception in a `DataException` when the ID is a property or constructor parameter of the type you read.

One such value now fails the whole query, and no compiler error points to it, so check any ID column stored as text or bytes before you upgrade. Empty text, or text that is only spaces, still reads as the default ID, and a number that doesn't fit still throws `OverflowException`.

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

A message is now either numbered or named. If any placeholder has a name, a number in braces is text and takes no value, so `"{Code} must match [0-9]{4}"` keeps its `{4}`. If you mixed the two on purpose, as in `"{Name} has {0}"`, give every placeholder a name.
