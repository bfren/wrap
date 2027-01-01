# Changelog

All notable changes to Wrap are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

Entries up to 1.4.0 come from the GitHub release notes. 2.0.0 followed various betas and release candidates from 13 to 28 November 2026, which are not listed separately: the 2.0.0 entry lists every change since 1.4.0.

Wrap 1.x is maintained on the `v1` branch: releases after 1.4.1 are listed in its [changelog](https://github.com/bfren/wrap/blob/v1/CHANGELOG.md).

## [Unreleased]

Upgrading from 2.x? Start with [Moving from Wrap 2.x to 3.0](docs/migration-v3.md), which lists every breaking change and what replaces it.

### Added

- `OrElse` on `Maybe` and `Result` returns another Maybe or Result when there is no value (#166, #168).
- `Unwrap()`, `Expect(message)`, `UnwrapOr(value)` and `UnwrapOrElse(f)` return the value, as in Rust. Without one, the first two throw `UnsafeUnwrapException` and the others return the fallback (#176).
- `foreach` works on a `Result<T>`, as it already did on a `Maybe<T>` (#176).
- `Inspect`, `InspectNone` and `InspectFailure` run a callback and return the Maybe or Result unchanged. They replace `IfSome`, `IfOk`, `IfNone` and `IfFailed` (#176).
- `IsSomeAnd`, `IsNoneOr`, `IsOkAnd` and `IsFailureAnd` test the value or the failure, as in Rust (#176, #249, #251).
- `ToMaybe()` with no callback turns a `Failure` into `None`, and `FailureOrNone()` gives the failure as a `Maybe` (#176, #250).
- `MapFailure` changes the failure and keeps an `Ok` as it is, as Rust's `map_err` does (#176).
- `result.Filter(fTest, fFail)` lets you choose the failure when the test fails (#264).
- `Transpose()` turns a `Maybe<Result<T>>` into a `Result<Maybe<T>>` and back, for a value that is optional but must be valid when it is there (#176).
- `Values()` on a list of `Maybe` or `Result` returns the values. On a list of `Result`, `Failures()` returns the failures, and `Partition()` returns both. They replace the list `Filter`, `FilterMap(fTest, f)` and `FilterBind` (#176).
- `Collect()` turns a list of `Maybe` or `Result` into one holding every value, or the first `None` or `Failure`. `CollectAsync()` also works on a list of tasks (#176).
- `FilterMap(f)` on any list runs `f`, which returns a `Maybe`, and keeps the values. It replaces the two-callback `FilterMap(fTest, f)` (#176, #182).
- `FirstOrNone`, `LastOrNone` and `SingleOrNone` take a test, as LINQ's `First`, `Last` and `Single` do (#265).
- `MaxOrNone`, `MinOrNone`, `MaxByOrNone`, `MinByOrNone` and `AggregateOrNone` return `None` for an empty list, where LINQ can throw (#248).
- `ToMaybeAsync` and `ToResultAsync` work straight after `WrapAsync`, as in `await 42.WrapAsync().ToMaybeAsync()` (#354).
- `GetValueOrNone` works on an `IReadOnlyDictionary<TKey, TValue>` as well as an `IDictionary<TKey, TValue>` (#266).
- `M.Parse<T>` and `R.Parse<T>` parse any `IParsable<T>` or `ISpanParsable<T>` type, using `F.DisplayCulture` or the culture you pass (#247).
- `M.ParseEnum<T>` parses a member name or number, and returns `None` for anything that isn't a member, unlike `Enum.TryParse` (#176, #192).
- `R.ParseEnum`, `R.ParseDateOnly`, `R.ParseDateTime`, `R.ParseDateTimeOffset` and `R.ParseTimeOnly` return a `Failure` where the `M` functions return `None`. The date and time functions on both now take a culture (#272).
- ASP.NET Core binds typed IDs from a route or query string with no Wrap binder, as they implement `ISpanParsable<TId>` (#186, #232).
- A `Result<T>` can be read back from JSON, with no setup: an object with a `Value` property is `Ok`, and any other object is a `Failure` ([more](docs/json-and-caching.md#json)) (#342).
- Every package except the `….Testing` packages supports trimming and native AOT. `AddWrapConverters` doesn't: [JSON and caching](docs/json-and-caching.md#trimming-and-native-aot) shows what to use instead (#164).
- The `Wrap.Id.Dapper` handlers [work with Dapper.AOT](docs/ids.md#using-with-dapperaot) (#196).
- `logger.Log(failure)` logs a `Failure` to your own `ILogger`, and `logger.TryLog(failure)` does the same but ignores anything the logger throws (#239, #241, #305).

### Changed

- **Breaking:** `F.DefaultCulture` is now `F.DisplayCulture`, and is only for text people read or type. Rename it where you set it: IDs and database text now always use the invariant culture ([more](docs/migration-v3.md#culture)) (#232).
- **Breaking:** the `replaceIfNullOrEmpty` parameter of `F.Format` is now `replaceIfNullOrWhiteSpace`. Only a call that names the argument needs changing (#277).
- **Breaking:** `Wrap.Id` no longer depends on `Wrap.Maybe`. If your project got `Wrap.Maybe` only through `Wrap.Id` or `Wrap.Id.Testing`, add a reference to it (#305).
- **Breaking:** assigning `M.None` to a `Maybe<None>`, or a `Failure` to a `Result<Failure>`, gives the compiler error CS0457, where it used to be wrapped as a value with no error ([more](docs/migration-v3.md#maybe-and-result)) (#375).
- **Breaking:** `AssertOk(expected)` and `AssertSome(expected)` return the value, where they used to return nothing. Existing calls compile unchanged, but rebuild any library that calls them, and use a lambda where you pass the method itself as an `Action<T>` (#380).
- **Behaviour:** the default `F.DisplayCulture` is now Wrap's own fixed en-GB culture, not the operating system's, so some dates and numbers are written differently. [Culture](docs/migration-v3.md#culture) lists the differences, and how to keep the old output (#175).
- **Behaviour:** `Maybe<T>` is written to JSON as its value or `null` without `AddWrapConverters`, where it used to be written as `{"Value":42}` or `{}` ([more](docs/migration-v3.md#json)) (#164).
- **Behaviour:** an `Ok` holding a default value, such as `Ok(0)`, is written to JSON with its `Value` when you use `JsonIgnoreCondition.WhenWritingDefault`, where it used to be written as `{}` ([more](docs/migration-v3.md#json)) (#342).
- **Behaviour:** `WrapCache` entries stored without options expire after one hour, where they used to stay until the app restarted. To keep an entry with no expiry, pass options that set only `Size` (#198).
- **Behaviour:** `M.Parse<decimal>` accepts a trailing sign such as `"1-"` and rejects an exponent such as `"1e10"`, the opposite of `M.ParseDecimal` before. Other number types read as before (#247).
- **Behaviour:** `F.Format`, and so `Failure.ToString()`, writes a list as its items, such as `[1, 2]`, and leaves `{0}` in the text when its value is `null`. Check any test that compares this text (#305).
- **Behaviour:** in a message with named placeholders, `F.Format`, logging and `[Failure]` keep a number in braces as text, so `{Code} must match [0-9]{4}` needs no escaping. An array's values used to fill the number too ([more](docs/migration-v3.md#fformat)) (#365).
- **Behaviour:** `[Failure]` gives `WRAP003` when numbered placeholders skip a parameter, as `Order {1} failed` does with two. Its value used to be left out with no error (#365).
- **Behaviour:** `MapAsync` and `BindAsync` on a task of a list of `Maybe` or `Result`, with a sync callback, run it once per item before the task completes, not each time the list is read (#176).
- **Behaviour:** an async callback that throws before it returns a task now throws from the call to `BindAsync` or `MatchAsync`, not from the `await` ([more](docs/migration-v3.md#async-callbacks)) (#251, #254).
- **Behaviour:** a date or time parse call that passes no culture can now give the warning CA1304. Pass `F.DisplayCulture` to keep reading as before (#272).
- **Behaviour:** more of Wrap's own failures set `Kind`, which used to be empty. Text that `R.Parse<T>`, `R.ParseEnum` or an `R.Parse…` date or time function can't read gives `Invalid`, and a bug in the calling code, such as wrapping `null` as a `Result`, gives `Unexpected` ([more](docs/maybe-and-result.md#what-a-failure-holds)) (#379).
- **Behaviour:** the `Wrap.Id.Dapper` handlers throw `FormatException` for a database value that isn't an ID, such as the text `abc`, where they used to return the default ID ([more](docs/migration-v3.md#dapper)) (#351).
- `M.Wrap` and the implicit conversions to `Maybe<T>` accept a nullable value without a warning, so a `string?` gives a `Maybe<string>`. Declaring a `Maybe<string?>` from `M.Wrap(text)` now gives a nullability warning: write `M.Wrap<string?>(text)` (#332).
- `F.Format<T>` keeps the properties its placeholders read when an app is trimmed. A caller that passes on its own generic `T` may get IL2091, and needs the same `[DynamicallyAccessedMembers]` attribute on it (#164).
- Faster, with fewer allocations, above all in Result `Map`, `ToResult` on `None`, `BindAsync`, `MatchAsync`, `F.Format`, `WrapCache` hits and reading a `GuidId` with Dapper (#194, #251, #254, #309, #341).
- The `Wrap.Maybe.Testing`, `Wrap.Result.Testing` and `Wrap.Testing` packages need `xunit.v3` 4.0.4 or later: with an older version, restore fails with NU1107. `Wrap.Id.Testing` uses [`Rnd` 11.0.5](https://github.com/bfren/rnd/releases/tag/v11.0.5) (#223, #237, #310, #395).
- Each package has its own description on NuGet, and its project link goes to [the documentation](docs/README.md) instead of the wiki (#340).
- A new logo, which is also the icon of the NuGet packages. Unlike the old one, it is clear at small sizes (#385).
- For contributors only: the `Package smoke test` workflow also publishes and runs an app with native AOT (#296).

### Removed

- **Breaking:** `If`, `IfNot`, `MapIf`, `BindIf`, `MatchIf`, `IfSome`, `IfNone`, `IfOk`, `IfFailed`, `Unsafe()`, `Unwrap` with a fallback, and `Filter`, `FilterMap(fTest, f)` and `FilterBind` on lists are removed. Upgrade, then fix the compiler errors with the [migration guide](docs/migration-v3.md), which lists each replacement, and rebuild any library that was built against 2.x (#176, #182).
- **Breaking:** `Either<TLeft, TRight>` and everything that came with it, including the `Wrap.Either` packages, are removed. Declare a C# union of your own two cases instead ([more](docs/migration-v3.md#either)) (#183).
- **Breaking:** `M.ParseBool`, `M.ParseChar`, `M.ParseGuid` and the parse functions for each number type are removed. Use `M.Parse<T>`, so `M.ParseInt32(s)` becomes `M.Parse<int>(s)` (#247).
- **Breaking:** `Iterate` and `IterateAsync` on lists of `Maybe` and `Result` are removed. Use `foreach (var x in list.Values()) f(x);` (#271).
- **Breaking:** `Wrap()` and `WrapAsync()` no longer wrap each item of an `IEnumerable<T>`: they always wrap the whole value. Use `list.Select(x => x.Wrap())`, and look for old calls yourself, as some still compile ([more](docs/migration-v3.md#wrap-on-a-list)) (#352).
- **Breaking:** `MaybeJsonConverterFactory` is removed, as `Maybe<T>` no longer needs it. Delete any line that adds it (#270).
- **Breaking:** the `Wrap.Mvc` package is removed, as MVC binds typed IDs itself. A `Maybe<T>` or other `Monad` in a form model still compiles but loses its value with no error, so [find and replace those first](docs/migration-v3.md#mvc) (#318).

### Fixed

- `M.None` converts to `None`, and `R.Fail(…)` to a `Failure`, when `T` is `object` or another type they convert to, such as `ValueType`. They used to be wrapped as values, so a failure became an `Ok`, and `Some<object>` and `Ok<object>` were wrapped twice (#375).
- A `JsonException` for an invalid `Maybe<T>`, typed ID or other `Monad` property names the property in `Path`, such as `$.page`, where it used to give `$` (#294).
- Making a `Maybe<T>` from a struct value no longer allocates in code the JIT hasn't optimised yet (#235).
- Wrap no longer throws `TypeInitializationException` on first use in an app that runs with `InvariantGlobalization` (#175).
- `F.Format` no longer throws for a placeholder that matches two properties differing only by case, an indexer, or a property getter that throws (#164).
- `F.Format`, and so `Failure.ToString()`, pads a named placeholder with an alignment, such as `{Total,8}`, as it already did a numbered one. It used to leave the placeholder in the text and give its value to the next one (#365).
- A stray brace beside a placeholder, as in `{A {Id}}`, no longer stops `F.Format` filling in the message. `}}` is always written as one brace, as in `string.Format` (#365).
- `[Failure]` on a method with no values turns `{{` and `}}` in its message into single braces, where they used to be written doubled (#365).
- The ID type handlers in `Wrap.Id.Dapper` read database text with the invariant culture, so an app's own culture can't make them read a different ID (#247).
- A failed `Result<T>` has the hash code of its `Failure`. It used to be 0 for every failure, which made sets and dictionaries of failures very slow (#298).
- `SetValueAsync` on `IWrapCache` throws `ArgumentNullException` if the value factory returns `null`, as `SetValue` does, and keeps any existing entry (#298).
- `Message` and `Args` are empty in `default(Failure)`, where they used to be `null` (#342).
- `[Failure]` on an extension method reports WRAP005, which says that it isn't supported, where it used to give an unclear compiler error (#305).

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
