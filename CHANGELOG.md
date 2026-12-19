# Changelog

All notable changes to Wrap are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

Entries up to 1.4.0 come from the GitHub release notes. 2.0.0 followed various betas and release candidates from 13 to 28 November 2026, which are not listed separately: the 2.0.0 entry lists every change since 1.4.0.

Wrap 1.x is maintained on the `v1` branch: releases after 1.4.1 are listed in its [changelog](https://github.com/bfren/wrap/blob/v1/CHANGELOG.md).

## [Unreleased]

Upgrading from 2.x? Start with [Moving from Wrap 2.x to 3.0](docs/migration-v3.md), which lists every breaking change and what replaces it.

### Added

- `OrElse` returns the Maybe or Result if it is `Some` or `Ok`, otherwise the one returned by the callback, which can itself be `None` or a `Failure`: `maybe.OrElse(() => other)`, and `result.OrElse(f => other)`, whose callback is given the failure. `OrElseAsync` takes an async callback, or a `Task<Maybe<T>>` or `Task<Result<T>>` (#166, #168).
- `Unwrap()`, `Expect(message)`, `UnwrapOr(value)` and `UnwrapOrElse(f)` on `Maybe` and `Result` return the value, as Rust's `unwrap`, `expect`, `unwrap_or` and `unwrap_or_else` do. When there is none, `Unwrap()` and `Expect` throw `UnsafeUnwrapException`: `Unwrap()` says `Called Unwrap() on None.` or `Called Unwrap() on a Failure`, and `Expect` uses your message, followed on a `Result` by the failure. `UnwrapOr` and `UnwrapOrElse` return the fallback value, or the one `f` returns. `UnwrapAsync()`, `ExpectAsync(message)` and `UnwrapOrAsync(value)` work on a `Task<Maybe<T>>` or `Task<Result<T>>`, and `UnwrapOrElseAsync` takes an async callback, or either task. They replace `Unsafe().Unwrap()` and `Unwrap` with a fallback (#176).
- `foreach` works on a `Result<T>`, as it already did on a `Maybe<T>`: the loop body runs once for `Ok` and not at all for a `Failure` (#176).
- `Inspect`, `InspectNone` and `InspectFailure` run a callback with the value, on `None` or with the failure, and return the Maybe or Result unchanged, as Rust's `inspect` and `inspect_err` do. An exception thrown by the callback is ignored, as in `Audit`. Each has `…Async` forms. They replace `IfSome` and `IfOk`, `IfNone`, and `IfFailed` (#176).
- `maybe.IsSomeAnd(fTest)` and `result.IsOkAnd(fTest)` return `true` if there is a value and it passes the test, as Rust's `is_some_and` and `is_ok_and` do. `maybe.IsNoneOr(fTest)` returns `true` if the Maybe is `None` or its value passes the test, as Rust's `is_none_or` does, for a value that is valid when it is missing. `result.IsFailureAnd(fTest)` returns `true` if the Result is a `Failure` that passes the test, as Rust's `is_err_and` does: `result.IsFailureAnd(f => f.Kind == FailureKind.NotFound)`. Each has an `…Async` form that takes an async test, or a `Task<Maybe<T>>` or `Task<Result<T>>` (#176, #249, #251).
- `result.ToMaybe()` with no callback turns `Ok` into `Some` and a `Failure` into `None`, as Rust's `ok()` does, and `result.FailureOrNone()` turns a `Failure` into `Some` holding it and `Ok` into `None`, as Rust's `err()` does. `ToMaybeAsync()` and `FailureOrNoneAsync()` work on a `Task<Result<T>>` (#176, #250).
- `result.MapFailure(f => …)` changes the failure and keeps an `Ok` as it is, as Rust's `map_err` does. `MapFailureAsync` takes an async callback, or a `Task<Result<T>>` (#176).
- `result.Filter(fTest, fFail)` returns the `Failure` made by `fFail` when the test fails, instead of one with the message `Test returned false.`, so the failure can say what was wrong: `age.Filter(x => x > 0, x => R.Fail("Age {Age} must be positive", x))`. `fFail` is given the value and runs only when the test fails. An exception it throws is not caught, as in `MapFailure` and `OrElse`. `FilterAsync` takes an async test or `fFail`, or a `Task<Result<T>>` (#264).
- `Transpose()` turns a `Maybe<Result<T>>` into a `Result<Maybe<T>>` and back, as Rust's `transpose` does: `None` becomes `Ok(None)`, and a `Failure` stays a `Failure`. Use it for a value that is optional but must be valid when it is there. `TransposeAsync()` works on a `Task` of either (#176).
- `Values()` on a list of `Maybe` or `Result` returns the values of the `Some` or `Ok` items, unwrapped. On a list of `Result`, `Failures()` returns the failures, and `Partition()` returns both as `(Values, Failures)`. Each has an `…Async` form on a `Task<IEnumerable<…>>`. They replace the list `Filter`, `FilterMap(fTest, f)` and `FilterBind` (#176).
- `Collect()` on a list of `Result` returns `Ok` holding every value, or the first `Failure`, and on a list of `Maybe` returns `Some` holding every value, or `None`, as Rust's `collect` does. It stops reading the list at the first `Failure` or `None`. `CollectAsync()` works on a `Task<IEnumerable<…>>`, or on a list of tasks, which it awaits in turn: `ids.Select(LoadAsync).CollectAsync()` (#176).
- `FilterMap(f)` on any list runs `f`, which returns a `Maybe`, on each item and returns the values of the `Some` results, as Rust's `filter_map` does. `FilterMapAsync` takes an async `f`, or a `Task<IEnumerable<T>>`. It replaces the two-callback `FilterMap(fTest, f)`, which is removed (#176, #182).
- `FirstOrNone(fTest)`, `LastOrNone(fTest)` and `SingleOrNone(fTest)` return the first, last or only item that passes the test, as LINQ's `First`, `Last` and `Single` with a predicate do, so `list.Where(…).LastOrNone()` can be `list.LastOrNone(…)`. `SingleOrNone` gives `None` if more than one item passes. `FirstOrNone` stops reading at the first item that passes, and `SingleOrNone` at the second (#265).
- `MaxOrNone()`, `MinOrNone()`, `MaxByOrNone(f)` and `MinByOrNone(f)` on any list return the largest or smallest item, or `None` for an empty list, where LINQ's `Max`, `Min`, `MaxBy` and `MinBy` throw on an empty list of a value type. `null` items are skipped, and `MinByOrNone` skips items whose key is `null`, as LINQ does. `AggregateOrNone(f)` combines the items from first to last as LINQ's `Aggregate` without a seed does, or returns `None` for an empty list, where `Aggregate` throws, as Rust's `reduce` does. Each reads the list once (#248).
- `GetValueOrNone` works on an `IReadOnlyDictionary<TKey, TValue>` as well as an `IDictionary<TKey, TValue>`, so it can be called on a variable typed as either. A type that implements both, such as `Dictionary` or `FrozenDictionary`, uses the read-only one (#266).
- `M.Parse<T>(value)` and `R.Parse<T>(value)` parse a string or span as any `IParsable<T>` or `ISpanParsable<T>` type, using `F.DisplayCulture`, or the culture passed as a second argument. `M.Parse` returns `None` if the value can't be parsed, and `R.Parse` returns a `Failure` (#247).
- `M.ParseEnum<T>(input)` parses a member name, which is case-sensitive, or a number, and returns `None` for anything that isn't a member of `T`, unlike `Enum.TryParse`, which accepts any number. A list such as `"Read, Write"` is read only for a `[Flags]` enum, so `"Monday, Tuesday"` gives `None`, not `Wednesday` (#192). It takes a `string` or a `ReadOnlySpan<char>`, like the other `Parse…` functions (#176).
- `R.ParseEnum`, `R.ParseDateOnly`, `R.ParseDateTime`, `R.ParseDateTimeOffset` and `R.ParseTimeOnly` read as the `M` functions of the same name do, and return a `Failure` where those return `None`. The date and time functions on `M` and `R` take a culture as a second argument, as `Parse<T>` does, and use `F.DisplayCulture` without one (#272).
- The typed ID base types (`IntId`, `UIntId`, `LongId`, `ULongId` and `GuidId`) implement `ISpanParsable<TId>`, so ASP.NET Core binds an ID from a route or query string with no Wrap binder, in Minimal APIs, native AOT included, and MVC: `app.MapGet("/users/{id}", (UserId id) => …)`. `Parse` and `TryParse` take a `string` or a `ReadOnlySpan<char>`. Values are always read with the invariant culture, and the provider passed in is ignored (#186, #232).
- Every package except the `….Testing` packages is marked AOT-compatible (`IsAotCompatible`). `AddWrapConverters`, `AddWrapModelBinders` and the JSON converter factory and model binders behind them are marked `[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`, so an app that publishes with trimming or native AOT gets IL2026 and IL3050 where it calls them, instead of a failure at runtime. For AOT, skip `AddWrapConverters` and mark each typed ID or other `Monad` type with `[JsonConverter(typeof(MonadJsonConverter<TMonad, TValue>))]` (#164).
- The `Wrap.Id.Dapper` handlers work with Dapper.AOT: register them with `[module: TypeHandler(typeof(UserId), typeof(IntIdTypeHandler<UserId>))]` instead of `SqlMapper.AddTypeHandler` (#196).
- `logger.Log(failure)` logs a `Failure` to your own `ILogger` at its level, with its exception, message template and arguments, inside a scope named by its context. The text is the same as `failure.ToString()`, so numbers and dates use `F.DisplayCulture`. `logger.TryLog(failure)` does the same and ignores anything the logger throws. They are in `Wrap.Result`, and there is still nothing to set up globally (#239, #241, #305).

### Changed

- **Breaking:** `F.DefaultCulture` is now `F.DisplayCulture`, and it is only for text people read or type: `F.Format`, `ToString()`, `M.Parse…`, the MVC HTML helpers and form values in the MVC binders. Values a machine reads back always use the invariant culture, whatever you set: typed IDs (`Parse`, `TryParse` and ASP.NET Core binding), `Wrap.Id.Dapper` reading database text, and route and query values in the MVC binders. With the default culture nothing changes. There is no `[Obsolete]` alias in 2.x, so the compiler gives CS0117 until you rename it (#232).
- **Breaking:** the `replaceIfNullOrEmpty` parameter of `F.Format` is now `replaceIfNullOrWhiteSpace`, as it is also used when the format string is white space. Only a call that names the argument needs changing (#277).
- **Breaking:** `Wrap.Id` no longer depends on `Wrap.Maybe`, which it never used. If your project got `Wrap.Maybe` only through `Wrap.Id` or `Wrap.Id.Testing`, add a reference to it. The `Wrap` package still includes both (#305).
- **Behaviour:** the default `F.DisplayCulture` is now Wrap's own fixed en-GB culture, not the operating system's: the invariant culture with day-first dates, weeks starting on Sunday, `£` and `12.5%`. It formats the same on every server. Where ICU's en-GB differs from the invariant culture, output changes wherever .NET uses ICU (Linux, macOS and, by default, Windows 10 and later), at least with ICU 74: `Friday 3 April 2026` not `Friday, 3 April 2026` for long dates, weeks starting on Sunday not Monday, `Sep` not `Sept`, two decimal places for `N` and `P` not three, `Infinity` not `∞`, and `AM`/`PM` not `am`/`pm`. Its `Name` is empty. Set `F.DisplayCulture = CultureInfo.GetCultureInfo("en-GB")` to keep the operating system's (#175).
- **Behaviour:** `Maybe<T>` is marked with `MaybeJsonConverter<T>`, so it is written as its value or `null` without `AddWrapConverters`, and works with a source-generated `JsonSerializerContext` and native AOT. Without the converters it used to be written as `{"Value":42}` or `{}`. `MaybeJsonConverter<T>` and `NullMaybeValueException` have moved to `Wrap.Maybe`, and are forwarded from `Wrap`. `MaybeJsonConverter<T>` and `MonadJsonConverter<TMonad, TValue>` read and write values through `options.GetTypeInfo<T>()`, so calling one directly needs options that have a type resolver, such as `JsonSerializerOptions.Default` (#164).
- **Behaviour:** `WrapCache` entries stored without options expire one hour after they are stored (`AbsoluteExpirationRelativeToNow`), however often they are read. Before, they never expired, so a cache with no `SizeLimit` kept every key until the app restarted. Options you pass are used as they are, so to keep an entry with no expiry, pass options that set only `Size` (#198).
- **Behaviour:** numbers are read with each type's own default styles, by `M.Parse<T>` and by the MVC model binders, so a `decimal` accepts a trailing sign such as `"1-"` and rejects an exponent such as `"1e10"`, the opposite of before. Other number types read as before (#247).
- **Behaviour:** the MVC binders treat a missing or empty value as MVC does for `int?` and `string`. A `Maybe<T>` property whose field is missing keeps its initial value, where it used to become `None`, and `[BindRequired]` now rejects it. A typed ID or other `Monad` property whose field is empty becomes `null`, where it used to keep its initial value, and is a ModelState error if it isn't nullable (#305).
- **Behaviour:** `F.Format`, and so `Failure.ToString()`, writes a list as its items, such as `[1, 2]`, leaving out any that are `null`. It also leaves a numbered placeholder such as `{0}` in the text when its value is `null`, as it already did a named one. It used to write the type name of most lists, and nothing for a `null` in a numbered placeholder. A list is any `IEnumerable` other than a `string` or an `IFormattable`, even if it has its own `ToString()` (#305).
- **Behaviour:** `MapAsync` and `BindAsync` on a `Task<IEnumerable<Maybe<T>>>` or `Task<IEnumerable<Result<T>>>` with a sync callback return a finished list: the callback runs once on every item before the task completes, where it used to run each time the list was read (#176).
- **Behaviour:** because the date and time parse functions now take a culture (see Added), CA1304 (Specify CultureInfo), which the `recommended` analysis level turns on, warns on every date or time parse call that passes no culture. Pass `F.DisplayCulture` to keep reading as before, or turn the rule off with `dotnet_diagnostic.CA1304.severity = none` (#272).
- `F.Format<T>` marks `T` with `[DynamicallyAccessedMembers(PublicProperties)]`, so the trimmer keeps the properties its named placeholders read. A caller that passes on its own generic `T` gets IL2091 from the trim analyzer unless its `T` has the same annotation (#164).
- Faster, with fewer allocations. Result `Map` takes about 4.6 ns, down from 12.3 ns, because the code that catches exceptions from its callback can now be inlined. LINQ `select` on a Result is faster for the same reason, and `ToResult` on `None` takes about 22 ns, down from 62 ns. `GetSingle`, `UnwrapSingle` and `SingleOrNone` read a list without allocating, and a failed `Filter` or `GetSingle` no longer builds its context string each time (#194). `BindAsync` and `MatchAsync` on a `Maybe<T>` or `Result<T>`, and `IsSomeAndAsync`, `IsOkAndAsync`, `IsNoneOrAsync` and `IsFailureAndAsync` with an async test, return the callback's own task instead of awaiting it. With a callback that has already finished, `BindAsync` and `MatchAsync` take about 3 ns, down from about 20 ns, and allocate nothing, down from 72–80 B. A callback that throws before it returns a task now throws from the call, not from the `await` (#251, #254). `HiddenForMonad`, `TextBoxForMaybe` and `CheckBoxForMaybe` are faster for a nested property or list item: about 40 µs for `m => m.Items[i].Id`, down from about 90 µs, and about 5 µs for `m => m.Address.Id`, down from about 22 µs. An expression that calls a method takes as long as before (#305). `F.Format`, and so `Failure.ToString()`, allocates 32 B less when it fills numbered placeholders from an array (#309).
- Updated packages: the `Wrap.Maybe.Testing` and `Wrap.Result.Testing` packages, and so `Wrap.Testing`, depend on `xunit.v3.assert` 4.0.4, so a test project that uses them needs `xunit.v3` 4.0.4 or later: with an older version, restore fails with NU1107 and asks you to update xunit (#223, #237). `Wrap.Id.Testing` uses [`Rnd` 11.0.3](https://github.com/bfren/rnd/releases/tag/v11.0.3) (#223, #310).
- For contributors only, with no change to the packages: the `Package smoke test` workflow also publishes `apps/AotSmoke` with native AOT against the packed packages, with warnings as errors and every AOT-compatible assembly rooted, and runs the native executable. Its first run found nothing to fix (#296).

### Removed

- **Breaking:** the names marked `[Obsolete]` in 2.x are removed: `If`, `IfNot`, `MapIf`, `BindIf`, `MatchIf`, `IfSome`, `IfNone`, `IfOk`, `IfFailed`, `Unsafe()` on Maybe and Result, `Filter`, `FilterMap(fTest, f)` and `FilterBind` on lists, `UnwrapAsync` with a fallback, and `Unwrap` with a fallback on Maybe and Result. A library built against 2.x that calls one must be rebuilt, or it throws `MissingMethodException` when the call runs. Fix the CS0618 warnings on 2.x first: each names the replacement, and [Moving from Wrap 2.x to 3.0](docs/migration-v3.md) lists them all (#176, #182).
- **Breaking:** `Either<TLeft, TRight>` is removed, with `Left<T>`, `Right<T>`, `E`, `IEither`, `Unsafe()`, `ToEither()`, `UnsafeUnwrapSingleException`, `AssertLeft` and `AssertRight`, and the `Wrap.Either` and `Wrap.Either.Testing` packages. C# union types cover what it was for: declare a union of your own two cases and `switch` over it. `Maybe<T>` and `Result<T>` no longer implement `IEither`, and `IWithException` and the public `UnsafeUnwrapException` constructors, which only `Unsafe()` used, are removed. `Failure.Exception` stays (#183).
- **Breaking:** `M.ParseBool`, `M.ParseChar`, `M.ParseGuid` and the parse functions for each number type, such as `M.ParseInt32` and `M.ParseDecimal`, are removed. Use `M.Parse<T>`, so `M.ParseInt32(s)` becomes `M.Parse<int>(s)`. The date, time and enum parse functions stay (#247).
- **Breaking:** `Iterate` and `IterateAsync` on lists of `Maybe` and `Result` are removed. Use `foreach (var x in list.Values()) f(x);` (#271).
- **Breaking:** `MaybeJsonConverterFactory` is removed. `Maybe<T>` is marked with `MaybeJsonConverter<T>`, so nothing needs to add it: delete any line that does (#270).

### Fixed

- A `JsonException` for an invalid value in a `Maybe<T>`, typed ID or other `Monad` property names the property in `Path` and the message, such as `$.page`, as it does for a plain property. It used to give `$`, so code that reports the failing field from `Path` named the wrong one. The serialiser's original error is the inner exception (#294).
- Making a `Maybe<T>` from a struct value, such as `M.Wrap(42)`, no longer allocates 24 B in the code the JIT first compiles, before it recompiles the `Maybe` constructor at Tier-1 (#235).
- Wrap no longer throws `TypeInitializationException` on first use in an app that runs with `InvariantGlobalization`, as apps from the .NET AOT templates do. Creating the default culture used to load en-GB from the operating system, which invariant mode doesn't allow (#175).
- `Maybe<enum>` in MVC binds only a member name, ignoring case, or a member's number, as `M.ParseEnum` reads them. It used to bind any number, such as `99`, and turn a list of names into another member: `Monday, Tuesday` bound as `Wednesday`. These now fail binding (#192).
- `F.Format` no longer throws for a named placeholder that matches two properties differing only by case (it uses the exact match), an indexer such as `{Item}` on a list (it stays in the text), or a property getter that throws (the format string is returned unchanged) (#164).
- The integer and Guid ID type handlers in `Wrap.Id.Dapper` read database text with the invariant culture. They used `F.DisplayCulture` first, so an app whose culture uses another minus sign could read text as a different ID (#247).
- In MVC, a number, `bool`, `char`, `Guid`, date or time that can't be parsed now fails binding. It used to be read again as JSON, which accepted text such as `"1e10"` for a `decimal` (#247).
- The HTML helpers `HiddenForMonad`, `TextBoxForMaybe` and `CheckBoxForMaybe` name the input correctly in a template with a field prefix. They added the prefix twice, such as `Address.Address.Name`, so the posted value was lost without an error (#298).
- A failed `Result<T>` has the hash code of its `Failure`. It used to be 0 for every failure, so `Distinct()`, sets and dictionaries holding many failures were very slow (#298).
- `SetValueAsync` on `IWrapCache` throws `ArgumentNullException` if the value factory returns `null`, as `SetValue` does for a `null` value, and keeps any existing entry. It used to store the `null`, so the next read said the entry was not found (#298).
- In MVC, a list, array or dictionary of `Maybe<T>`, typed IDs or other `Monad` values binds. A list of `Maybe<T>` such as `Values[0]=1&Values[1]=2` threw an exception, and one of IDs made ModelState invalid (#305).
- In MVC, a missing or empty value for an optional typed ID parameter, such as `UserId? id`, binds as `null`. It used to make ModelState invalid, so `[ApiController]` returned a 400 (#305).
- In MVC, a typed ID with `[FromHeader]`, and a typed ID, other `Monad` or `Maybe<T>` with `[FromBody]`, is read by MVC's own binders. Wrap's binders took these over but never saw the value, so an ID was always invalid and a `Maybe<T>` was always `None` (#305).
- In MVC, an empty value for a `Monad` that is a struct, or for your own binder based on `WrapModelBinder<TValue>`, is a ModelState error, as for `int`. A property or parameter used to be valid with its default value (#305).
- In MVC, a date in a form is read with `F.DisplayCulture` in an app that runs with `InvariantGlobalization`, as it is in any other app. `03/04/2026`, written by `TextBoxForMaybe` for 3 April, was read back as 4 March with no error, and `25/12/2026` was rejected. Numbers were affected too if you set a culture with a decimal comma (#305).
- In MVC, a `Maybe<T>` of a `Monad` is read as the `Monad` itself is, so a form value uses `F.DisplayCulture`. It was read as JSON, so with a decimal comma `1.234` for a `Maybe<Price>` holding a `decimal` bound as 1.234 instead of 1234, with no error, and a `bool` or a date such as `15/12/2026` failed to bind. Text that isn't valid for the type, such as `1e10` for a `decimal`, now fails binding. `Half` is read the same way: `1,5` for a `Maybe<Half>` bound as 15. A `DateTimeOffset` in a `Monad` with no offset in its text is read as UTC, as it is elsewhere in Wrap, not in the server's time zone. Typed IDs still use the invariant culture (#299).
- `[Failure]` on an extension method reports WRAP005, which says that it isn't supported. It used to give CS0755, an error in the generated code that didn't mention `[Failure]` (#305).
- `TextBoxForMaybe` with `type = "date"`, `datetime-local`, `time`, `number` or `range` writes the value in the format HTML requires, such as `2026-04-03`, and adds MVC's hidden `__Invariant` field so it is read back the same way. It used `F.DisplayCulture`, so the browser showed `03/04/2026` as blank and saving the form lost the date (#305).

## [2.0.0] - 2026-11-29

Wrap 2 targets .NET 11 only, using C# 15 union types. Wrap 1.x stays as a maintenance branch targeting .NET 8, 9, 10 and 11, and gets fixes only.

### Added

- The `[Failure]` source generator: put `[Failure("User {UserId} was not found")]` on a `static partial` method returning `Failure`, and the method body is written at compile time, with the context set to `Class.Method()`. The message ends with one full stop (`"User {UserId} was not found."`), unless it ends with `?` or `!`. It takes an optional `Kind`, for example `Kind = nameof(FailureKind.NotFound)`. It ships inside `Wrap.Result`, so installing `Wrap` is enough. It reports `WRAP001` to `WRAP006` for an invalid method, an empty message or kind, placeholders that don't match the parameters, and methods it can't implement (generic, `params`, `ref`/`out`/`in`, or in a `file` type).
- A `[Failure]` method can take an `Exception` parameter (or a type derived from it, or a type parameter constrained to it). The failure is created by `R.Fail(ex)`, so it holds the exception and has its level (`Error`) and kind, unless the attribute sets them. The exception is left out of the message placeholders, and a `null` exception gives a plain message failure: `[Failure("Unable to read {Path}.")] static partial Failure UnreadableFile(Exception ex, string path);`. A method with more than one exception parameter is reported as `WRAP007`.
- `FailureKind` and `Failure.Kind` say what sort of failure a `Failure` is, in terms that make sense outside any one transport: `Invalid`, `NotFound`, `Conflict`, `Unauthenticated`, `Forbidden`, `Unavailable`, `Timeout`, `Cancelled` or `Unexpected`. The default is `Unspecified`. The set is open: define your own kinds as static members, prefixed with your library or app name (for example `"Merlin.PayloadTooLarge"`). Set it with `Failure.WithKind()`, and check it in tests with `AssertKind()` in `Wrap.Result.Testing`.
- `Kind` is written to JSON as its name, or `null` when it is `Unspecified`. A kind that is missing, empty or only whitespace reads as `Unspecified`. `FailureKindJsonConverter` is public, in the `Wrap.Json` namespace, and `AddWrapConverters()` registers it, so a `Failure` also works with a System.Text.Json source-generated `JsonSerializerContext`.
- `Unsafe()` for `Either` types.
- `UnwrapSingle` works on `Result` and `Either` as well as `Maybe`, under `Unsafe()`.
- A typed ID can be a JSON dictionary key.
- `Maybe<enum>` binds in MVC, from a name (`Monday`, `monday`) or a number.
- `Html.TextBoxForMaybe(x => x.Property)` writes a text input for a `Maybe<T>` property: the value for `Some` (the inner value for a monad such as an ID), and empty for `None`, so it binds back to the same value. It takes optional HTML attributes.
- `Html.CheckBoxForMaybe(x => x.Property)` writes a checkbox for a `Maybe<bool>` property, ticked only for `Some(true)`. A checkbox always sends a value, so it binds back as `Some(true)` or `Some(false)`, never `None`.
- `LogLevel.ToMsLevel()` (in `Wrap.Extensions`) converts a Wrap log level to the matching `Microsoft.Extensions.Logging.LogLevel`. The two enums have different values, so always map with this and never cast.
- The `MatchAsync` extensions take every mix of sync and async callbacks on both a value and a `Task<…>` receiver, for `Maybe`, `Result` and `Either`. Before, the mixed forms with `Action` callbacks were only on the static `M`, `R` and `E` functions. `MatchIfAsync` gains the two forms it was missing.
- `result.ToMaybeAsync(async f => …)` works on a `Result<T>` as well as a `Task<Result<T>>`, for an async callback such as logging, and `maybe.ToResultAsync(async () => …)` works on a `Maybe<T>`.
- XML doc comments throughout the library.

### Changed

- **Breaking:** Wrap targets .NET 11 only.
- **Breaking:** `Maybe<T>`, `Result<T>` and `Either<TLeft, TRight>` are union structs, not reference types. `Some<T>`, `Ok<T>` and `Failure` are public cases you can pattern match on, and a `switch` over them is checked for exhaustiveness. `default(Maybe<T>)` is `None`. Code that checks `maybe is null`, uses `Maybe<T>?` or relies on inheritance must change.
- **Breaking:** `IEither.Match` is replaced by `TryGetLeft` and `TryGetRight`, and `IEither<TEither, TLeft, TRight>` is removed.
- **Breaking:** the `Failure` methods are renamed to follow the .NET naming guidelines: `Msg` is `WithMessage`, `Arg` is `WithArgs`, `Ctx` is `WithContext` (both overloads) and `Lvl` is `WithLevel`.
- **Breaking:** failures created from an exception, including by `R.Try` and `R.Fail(ex)`, set `Kind`: `Timeout` for a `TimeoutException` or a cancellation caused by one, `Cancelled` for any other `OperationCanceledException`, and `Unexpected` otherwise. An `AggregateException` that holds exactly one exception gets the kind of that exception, so a timeout reached through `task.Result` or `task.Wait()` is `Timeout`; one holding several exceptions is `Unexpected`. `Exception` still holds the original exception. `Kind` is part of equality, so these failures no longer equal one built by hand without a kind.
- **Breaking:** `M.Match`, `R.Match`, `E.Match` and their `MatchAsync` functions are internal. Call the extensions instead, such as `maybe.Match(…)` or `await task.MatchAsync(…)`.
- **Breaking:** `MatchIf` and `MatchIfAsync` take `fTrue` before `fFalse`, the same as `If`. Callers passing arguments by position must swap them.
- **Breaking:** `IUintId` and `IUintId<TId>` are renamed `IUIntId` and `IUIntId<TId>`, to match `UIntId<TId>` and `IULongId`.
- **Breaking:** `Wrap.Linq.ResultExtensions` is renamed `ResultToResultExtensions`, so it no longer clashes with `Wrap.Extensions.ResultExtensions` when both namespaces are imported. The assertion classes in `Wrap.Testing` are renamed too: `MaybeAssertionExtensions`, `ResultAssertionExtensions`, `FailureAssertionExtensions` and `EitherAssertionExtensions`.
- **Breaking:** every exception derives from `WrapException`, so `catch (WrapException)` catches them all. This includes `ModelBinderException` and the new `UnsafeUnwrapException` and `UnsafeUnwrapSingleException`.
- **Breaking:** `UnwrapSingle` is under `Unsafe()` and throws `UnsafeUnwrapSingleException`, which names the two types, when the list doesn't have exactly one item.
- **Breaking:** `F.GetMonadTypes`, `F.GetMonadValueType`, `F.IsNullableValueType` and `F.Wrap` are internal, and `IdTypeHandler.DefaultOrThrow` is `private protected`. They were implementation helpers.
- **Breaking:** `WrapCache` `GetValue`, `GetOrCreate` and `GetOrCreateAsync` return `Result<TValue>`, and `LastFailure` is removed, because every caller shared it. Value factories return `T` or `Result<T>` instead of `Maybe<T>`, and a `Failure` from a factory reaches the caller and is not cached. There is no locking any more: a factory can run more than once when calls for a missing key arrive together.
- **Breaking:** `IdTypeHandler<TId, TIdValue>` writes parameters itself, so its constructor takes the `DbType` of the ID value type. A handler derived from it outside Wrap passes that `DbType` to the base constructor and no longer needs its own `SetValue`.
- **Breaking:** invalid JSON for a `Maybe<T>` or a typed ID throws `JsonException`, instead of reading as `0` or `Guid.Empty`. JSON `null` is still `None`.
- **Breaking:** an MVC value that is present but doesn't parse fails binding with a ModelState error (a 400 with `[ApiController]`), instead of binding as `None`. Missing or empty values still bind as `None`.
- **Breaking:** `ToResult` no longer catches exceptions thrown by its `fNone` handler, or from awaiting a faulted task, so they reach the caller the same way as in `Bind`.
- **Breaking:** `Bind` and `Map` on lists of `Maybe<T>` run on every item. `FilterBind` and `FilterMap` still run only on `Some<T>` items.
- **Breaking:** values are written using `F.DefaultCulture` (en-GB unless you set it), not the current culture, in `ToString()` of `Maybe`, `Result`, `Either`, `Some`, `Ok`, `Left`, `Right` and `Monad`, in `Html.HiddenForMonad`, in `F.Format` with a single value, and in the `Unsafe().Unwrap()` and Dapper overflow exception messages. So `M.Wrap(1.5m).ToString()` is `1.5` on a French server, not `1,5`.
- **Breaking:** Dapper ID handlers throw `OverflowException` for a number stored as text that doesn't fit the ID type, such as `"3000000000"` for an `IntId` or `"5.5"`. Before, it silently became the default ID (0 or `Guid.Empty`). A whole number stored as text is read as that number, so `"42.0"`, `"1,000"` and `"4.2E1"` give an integer ID of 42, 1000 and 42. Text that isn't a number still reads as the default ID. The handlers also read whole `decimal` values (`5.0m`), and the Guid handler reads 16-byte arrays.
- Parameter names match across each sync and async family. This only breaks calls that use named arguments: `Unwrap` and `UnwrapAsync` take `fNone` on a `Maybe`, and `fFail` and `fValue` on a `Result`, where they took `getValue`, `ifFailed` and `returnThis`. `Unwrap` on an `Either` takes `fLeft` (was `getValue`). `ToResult` takes `fNone` (was `noneHandler`), `ToMaybe` takes `fFail` (was `fFailureHandler`), `R.Try` and `Map` take `handler` (was `e`), `IWrapCache` takes `options` (was `opt`), `WithContext` and `ToResult` take `className` and `functionName` (was `@class` and `function`), and the `Audit` and `AuditAsync` callback that receives the whole value is `f` (was `either`).
- `F.Format`, and so `Failure.ToString()`, never throws: literal braces are kept, `{{name}}` is literal text, and unsupported input returns the format string unchanged. A format with a single value, such as `F.Format("{0:0.00}", 1.5m)`, now applies the format, which it ignored before, so an invalid one, such as `F.Format("Total {0:Q}", 1.5m)`, returns the format string unchanged, as it already did for several values.
- The MVC binders return a string value as it is, rather than sending it through JSON and back. The bound value is the same.
- The `IWrapCache` docs say that entries have no expiry unless the options you pass set one.
- `M.ParseDateTime` keeps UTC times as UTC, instead of converting them to server local time. `M.ParseDateTimeOffset` reads input with no offset as UTC.
- `Failure.Exception` is left out of JSON, so a failed `Result` holding an exception can be written, and stack traces stay out of responses.
- `Some` and `Ok` values no longer allocate, and `Result<T>` stays small by keeping its failure in a box.
- `Wrap.Id.Testing` depends on `Rnd` 11.0.0.
- For contributors only, with no change to the packages: the build is now the only style check. `AnalysisLevel` is pinned to `11.0-recommended`, so a newer SDK can't add rules that fail CI, and CI fails on any warning except low-severity package vulnerabilities (NU1901). CI no longer runs `dotnet format`. Run `dotnet build -warnaserror` to see what CI will reject. `.editorconfig` now only holds settings that differ from the .NET defaults, and most style preferences are suggestions.
- For contributors only, with no change to the packages: the tests run in the `sv-SE` culture (decimal comma, Unicode minus), set in `tests/xunit.runner.json`, so a test or a value that uses the current culture instead of `F.DefaultCulture` fails on every machine, not only on one with a different locale. Fourteen tests that only passed in an English culture are fixed.
- For contributors only, with no change to the packages: the `Package smoke test` workflow packs every package, installs them in a separate xunit v3 project and runs one check per feature, so packaging mistakes and APIs that only work inside the repo fail CI. It also compiles every example in `docs/`. Run it locally with `apps/PackageSmoke/run.sh`.

### Removed

- **Breaking:** failure logging: `F.Log`, the logging hooks in `F`, the logging in `Audit`, and `R.Pass`. A `Failure` still carries a `LogLevel` for you to log yourself, and `LogLevel.ToMsLevel()` maps it.
- **Breaking:** the implicit conversions from `TLeft` and `TRight` to `Either<TLeft, TRight>`. They were ambiguous when both types matched a value, and otherwise could pick a side without warning. Use `new Left<T>(…)`, `new Right<T>(…)`, `E.WrapLeft` or `E.WrapRight`.
- **Breaking:** the one-callback `Audit` and `AuditAsync` overloads, such as `result.Audit(x => …)` or `maybe.Audit(fSome)`. A lambda fitted several of them, so the call didn't compile (CS0121). Use `IfOk`, `IfFailed`, `IfSome` or `IfNone`, the two-callback form, or the form that takes the whole value.
- **Breaking:** the `Select` methods that turned a `Maybe` into a `Result`. They made `from x in maybe select …` ambiguous (CS1940). Use `ToResult` then `Map`.
- **Breaking:** `ContinueIf`. Use `Filter`.
- **Breaking:** `F.Bind` and `Monad<TMonad, TValue>.Bind`, which only repeated `Wrap`.
- **Breaking:** `maybe.Unwrap(Func<None, T>)`, which added nothing over `Unwrap(Func<T>)` because `None` carries no value.
- **Breaking:** `result.GetSingle<TList, TSingle>()` and `result.GetSingle<TList, TSingle>(onError)`. Use `result.GetSingle(x => x.Value<TSingle>())`, which infers the types and checks at compile time that the list holds `TSingle` items. `FluentGetSingle<T>` can no longer be created directly: its constructor is internal.
- **Breaking:** the `FailureGenerator` and `NoneGenerator` testing helpers. Use `R.Fail(…)` and `M.None` or `default(Maybe<T>)`.
- The empty public `WrapCache` base class.

### Fixed

- `GetOrCreate` failed on every call when `IMemoryCache` had a `SizeLimit`.
- `F.Format` used the first argument twice in strings that mixed numbered and named placeholders, and could print the argument list's own `Length` for a `null` argument.
- `Wrap.Id.Testing` threw `FileNotFoundException` because the `Rnd` dependency was left out of the package.
- `new Monad<string>().ToString()` threw when the value wasn't set, and `HiddenForMonad` threw when the ID was `null`.

## [1.4.1] - 2026-11-29

### Changed

- Updated packages: `Microsoft.Extensions.*` 10.0.15 for .NET 8 and 9 (.NET 10 and later stay on 11.0.0), and `Rnd` 10.4.0 in `Wrap.Id.Testing`.

### Fixed

These fixes are back-ported from 2.0.0.

- `GetOrCreate`, `GetOrCreateAsync`, `SetValue` and `SetValueAsync` without options failed when `IMemoryCache` had a `SizeLimit`. Entries created without options now have a `Size` of 1.
- `Wrap.Id.Testing` threw `FileNotFoundException` because the `Rnd` dependency was left out of the package.
- `F.Format` used the first argument twice when a numbered placeholder came before named ones, and could print the argument array's own `Length` for a `null` argument.
- `new Monad<string>().ToString()` threw when the value wasn't set, and `HiddenForMonad` threw when the ID was `null`.
- Writing a failed `Result` that holds a thrown exception to JSON threw `NotSupportedException`. `FailureValue.Exception` is now left out of JSON, which also keeps stack traces out of responses.

## [1.4.0] - 2026-11-11

### Added

- .NET 11 as a target framework.

### Changed

- Updated packages: `Microsoft.Extensions.*` 11.0.0 for .NET 10 and later (.NET 8 and 9 stay on 10.0.14).

## [1.3.0] - 2026-11-07

### Added

- `Then()` extension for `Task<T>`.

### Changed

- **Breaking:** `Maybe<T>` `None` is written to JSON as `null`, and `null` reads back as `None`.
- **Breaking:** Dapper ID handlers throw `OverflowException` when a number doesn't fit the ID type, and send `DBNull` for null IDs.
- **Breaking:** async `IEnumerable` extension methods return `Task<IEnumerable<T>>` instead of `Task<List<T>>`.
- **Breaking:** `MapIfAsync` returns a `Failure` when the map function throws.
- **Breaking:** `ElementAtOrNone` returns `None` for a negative index.
- Failures are logged once when passed through `Bind` and `Map`, and compared by value only.
- `FirstOrNone`, `LastOrNone`, `ElementAtOrNone` and `SingleOrNone` read arrays and lists by index.
- `HiddenForMonad` avoids compiling an expression for simple properties.
- Updated packages.

### Fixed

- A race in `WrapCache` failures: it now uses per-key locks and allows nested `GetOrCreate` calls.
- The MVC model binder escapes input before parsing it as JSON.

## [1.2.10] - 2026-10-28

### Changed

- Updated packages.

## [1.2.9] - 2026-10-23

### Changed

- Updated packages.

## [1.2.8] - 2026-09-16

### Changed

- Updated packages.

## [1.2.7] - 2026-08-14

### Changed

- Updated packages.

## [1.2.6] - 2026-07-03

### Changed

- Updated packages.

## [1.2.5] - 2026-05-16

### Changed

- Updated packages.

## [1.2.4] - 2026-04-22

### Changed

- Updated packages.

## [1.2.3] - 2026-03-13

### Changed

- Updated packages.

### Fixed

- The assert message when args is empty.

## [1.2.2] - 2026-03-06

### Changed

- Performance improvements.
- Updated packages.

## [1.2.1] - 2026-02-20

### Changed

- Improved test coverage, and the NuGet packages are attached to each release.

## [1.2.0] - 2026-02-17

### Changed

- **Breaking:** `AddWrapConverters` is an extension of `IList<JsonConverter>`.
- A generic `Monad<T>` model binder provider.
- Explicit implementation of `IWithId.Id`.
- Updated packages.

## [1.1.0] - 2026-02-08

### Changed

- **Breaking:** the JSON implementation is brought together in the `Wrap` (All) package.
- **Breaking:** major updates to the `IEnumerable` extension methods.
- **Breaking:** numeric ID values are written to JSON as numbers.
- **Breaking:** `IUnion` and `Union` are renamed `IMonad` and `Monad`.
- **Breaking:** renamed function arguments for the `If` extensions.
- **Breaking:** improved ID interfaces for use in entities.
- LINQ queries can contain both `Maybe<T>` and `Result<T>`.
- Improved object `Wrap` and the performance of `F.Format`.

### Fixed

- `F.Format` when passed a single value.

## [1.0.0] - 2026-01-27

First release. Wrap C# values in monads: `Maybe<T>` (`Some<T>` or `None`), `Result<T>` (`Ok<T>` or `Failure`) and `Id<T>` strong IDs, composed with `Map`, `Bind` and LINQ query syntax. It followed 28 beta releases, from `1.0.0-beta.23092207` (22 September 2023) to `1.0.0-beta.26012610` (27 January 2026), which had no release notes.

[Unreleased]: https://github.com/bfren/wrap/compare/v2.0.0...HEAD
[2.0.0]: https://github.com/bfren/wrap/compare/v1.4.0...v2.0.0
[1.4.1]: https://github.com/bfren/wrap/compare/v1.4.0...v1.4.1
[1.4.0]: https://github.com/bfren/wrap/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/bfren/wrap/compare/v1.2.10...v1.3.0
[1.2.10]: https://github.com/bfren/wrap/compare/v1.2.9...v1.2.10
[1.2.9]: https://github.com/bfren/wrap/compare/v1.2.8...v1.2.9
[1.2.8]: https://github.com/bfren/wrap/compare/v1.2.7...v1.2.8
[1.2.7]: https://github.com/bfren/wrap/compare/v1.2.6...v1.2.7
[1.2.6]: https://github.com/bfren/wrap/compare/v1.2.5...v1.2.6
[1.2.5]: https://github.com/bfren/wrap/compare/v1.2.4...v1.2.5
[1.2.4]: https://github.com/bfren/wrap/compare/v1.2.3...v1.2.4
[1.2.3]: https://github.com/bfren/wrap/compare/v1.2.2...v1.2.3
[1.2.2]: https://github.com/bfren/wrap/compare/v1.2.1...v1.2.2
[1.2.1]: https://github.com/bfren/wrap/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/bfren/wrap/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/bfren/wrap/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/bfren/wrap/releases/tag/v1.0.0
