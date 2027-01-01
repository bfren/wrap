# Changelog

All notable changes to Wrap are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

Entries up to 1.4.0 come from the GitHub release notes. Prereleases are not listed: each entry covers every change since the last stable release.

Wrap 1.x is maintained on the `v1` branch: releases after 1.4.1 are listed in its [changelog](https://github.com/bfren/wrap/blob/v1/CHANGELOG.md).

## [Unreleased]

## [3.0.0] - 2027-01-01

Wrap 3 follows Rust's `Option` and `Result` more closely, with fewer ways to do the same thing. It removes `Either` and `Wrap.Mvc`, uses less memory, and supports trimming and native AOT.

Upgrading from 2.x? [Moving from Wrap 2.x to 3.0](docs/migration-v3.md) lists what replaces each removed name, and what compiles but behaves differently.

### Removed

- **Breaking:** `If`, `IfNot`, `MapIf`, `BindIf`, `MatchIf`, `IfSome`, `IfNone`, `IfOk`, `IfFailed`, `Unsafe()` and `Unwrap` with a fallback ([replacements](docs/migration-v3.md#maybe-and-result)) ([#176], [#182]).
- **Breaking:** `Filter`, `FilterMap(fTest, f)`, `FilterBind`, `Iterate` and `IterateAsync` on lists of `Maybe` and `Result` ([replacements](docs/migration-v3.md#lists-of-maybe-and-result)) ([#176], [#182], [#271]).
- **Breaking:** `M.ParseInt32` and the other parse functions for a single type, except dates and times. Use `M.Parse<T>` ([#247]).
- **Breaking:** `Either` and the `Wrap.Either` packages. [Declare a C# union](docs/migration-v3.md#either) instead ([#183]).
- **Breaking:** the `Wrap.Mvc` package, as MVC binds typed IDs itself. [Read this first](docs/migration-v3.md#mvc) if you use it, as a `Maybe<T>` in a form model loses its value with no error ([#318]).
- **Breaking:** `MaybeJsonConverterFactory`, which `Maybe<T>` no longer needs ([#270]).

### Changed

- **Breaking:** `F.DefaultCulture` is now `F.DisplayCulture`, and is only for text people read or type. IDs and database text always use the invariant culture. The default is a fixed en-GB culture, the same on every server ([more](docs/migration-v3.md#culture)) ([#175], [#232]).
- **Breaking:** `Wrap()` and `WrapAsync()` on an `IEnumerable<T>` wrap the whole list, not each item ([more](docs/migration-v3.md#wrap-on-a-list)) ([#352]).
- **Breaking:** assigning `M.None` to a `Maybe<None>`, or a `Failure` to a `Result<Failure>`, is a compiler error ([#375]).
- **Breaking:** `AssertOk(expected)` and `AssertSome(expected)` return the value ([#380]).
- **Breaking:** the `replaceIfNullOrEmpty` parameter of `F.Format` is now `replaceIfNullOrWhiteSpace` ([#277]).
- **Breaking:** `Wrap.Id` no longer depends on `Wrap.Maybe` ([#305]).
- **Behaviour:** `Maybe<T>` is written to JSON as its value or `null` with no setup, and `Ok(0)` keeps its `Value` when default values are ignored ([more](docs/migration-v3.md#json)) ([#164], [#342]).
- **Behaviour:** `WrapCache` entries stored without options expire after one hour ([#198]).
- **Behaviour:** the `Wrap.Id.Dapper` handlers throw `FormatException` for a value that isn't an ID, where they used to return the default ID ([more](docs/migration-v3.md#dapper)) ([#351]).
- **Behaviour:** `F.Format` and `Failure.ToString()` write a list as its items, such as `[1, 2]`, and leave `{0}` in the text when its value is `null`. A message with named placeholders keeps a number in braces as text ([more](docs/migration-v3.md#fformat)) ([#305], [#365]).
- **Behaviour:** `[Failure]` gives `WRAP003` when numbered placeholders skip a parameter ([#365]).
- **Behaviour:** more of Wrap's own failures set `Kind`: `Invalid` for text that can't be parsed, and `Unexpected` for a bug in the calling code ([more](docs/maybe-and-result.md#what-a-failure-holds)) ([#379]).
- **Behaviour:** a callback that throws before it returns a task throws from the call to `BindAsync` or `MatchAsync`, not from the `await` ([more](docs/migration-v3.md#async-callbacks)) ([#251], [#254]).
- **Behaviour:** `MapAsync` and `BindAsync` on a task of a list, with a sync callback, run it once per item before the task completes ([#176]).
- **Behaviour:** `M.Parse<decimal>` accepts `"1-"` and rejects `"1e10"`, the opposite of `M.ParseDecimal` ([#247]).
- `M.Wrap` and the implicit conversions to `Maybe<T>` accept a nullable value without a warning ([#332]).
- Faster, with fewer allocations, above all in `Map`, `BindAsync`, `MatchAsync`, `F.Format` and `WrapCache` ([#194], [#235], [#251], [#254], [#309], [#341]).
- The testing packages need `xunit.v3` 4.0.4 or later, and `Wrap.Id.Testing` uses [`Rnd` 11.0.5](https://github.com/bfren/rnd/releases/tag/v11.0.5) ([#223], [#237], [#310], [#395]).
- A new logo, and a description for each package on NuGet ([#340], [#385]).

### Added

- **Getting the value out:** `Unwrap()`, `Expect(message)`, `UnwrapOr(value)` and `UnwrapOrElse(f)`, and `foreach` on a `Result<T>` ([#176]).
- **Chaining:** `OrElse`, `Inspect`, `InspectNone`, `InspectFailure`, `MapFailure`, `Transpose`, `FailureOrNone`, `ToMaybe()` with no callback, and `result.Filter(fTest, fFail)` to choose the failure. `ToMaybeAsync` and `ToResultAsync` work straight after `WrapAsync` ([#166], [#168], [#176], [#250], [#264], [#354]).
- **Testing the value:** `IsSomeAnd`, `IsNoneOr`, `IsOkAnd` and `IsFailureAnd` ([#176], [#249], [#251]).
- **Lists of `Maybe` and `Result`:** `Values`, `Failures`, `Partition`, `Collect` and `CollectAsync` ([#176]).
- **Any list:** `FilterMap(f)`, `MaxOrNone`, `MinOrNone`, `MaxByOrNone`, `MinByOrNone` and `AggregateOrNone`. `FirstOrNone`, `LastOrNone` and `SingleOrNone` take a test, and `GetValueOrNone` works on an `IReadOnlyDictionary` ([#176], [#182], [#248], [#265], [#266]).
- **Parsing:** `M.Parse<T>` and `R.Parse<T>` for any `IParsable<T>` type, `M.ParseEnum` and `R.ParseEnum`, and date and time functions on `R`. The date and time functions take a culture ([#176], [#192], [#247], [#272]).
- **JSON:** a `Result<T>` can be read back ([more](docs/json-and-caching.md#json)) ([#342]).
- **Typed IDs:** ASP.NET Core binds them from a route or query string with no setup, and the Dapper handlers [work with Dapper.AOT](docs/ids.md#using-with-dapperaot) ([#186], [#196], [#232]).
- **Logging:** `logger.Log(failure)` and `logger.TryLog(failure)` log a `Failure` to your own `ILogger` ([#239], [#241], [#305]).
- **Trimming and native AOT:** every package except the testing ones supports both, apart from [`AddWrapConverters`](docs/json-and-caching.md#trimming-and-native-aot) ([#164]).

### Fixed

- `M.None` and `R.Fail(…)` convert correctly to `Maybe<object>` and `Result<object>`. A failure used to become an `Ok` ([#375]).
- Wrap no longer throws on first use in an app that runs with `InvariantGlobalization` ([#175]).
- `F.Format` and `Failure.ToString()` apply the alignment in `{Total,8}`, cope with a stray brace, and no longer throw for a property that can't be read ([#164], [#365]).
- `[Failure]` on a method with no values writes `{{` and `}}` as single braces ([#365]).
- `[Failure]` on an extension method reports `WRAP005`, not an unclear compiler error ([#305]).
- The `Wrap.Id.Dapper` handlers no longer read database text with the app's own culture, which could give a different ID ([#247]).
- A `JsonException` for a `Maybe<T>` or typed ID property names the property in `Path` ([#294]).
- `SetValueAsync` on `IWrapCache` throws if the factory returns `null`, and keeps the existing entry ([#298]).
- Failed results no longer all have the same hash code ([#298]).
- `Message` and `Args` are empty in `default(Failure)`, not `null` ([#342]).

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

[Unreleased]: https://github.com/bfren/wrap/compare/v3.0.0...HEAD
[3.0.0]: https://github.com/bfren/wrap/compare/v2.0.0...v3.0.0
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

[#164]: https://github.com/bfren/wrap/issues/164
[#166]: https://github.com/bfren/wrap/issues/166
[#168]: https://github.com/bfren/wrap/issues/168
[#175]: https://github.com/bfren/wrap/issues/175
[#176]: https://github.com/bfren/wrap/issues/176
[#182]: https://github.com/bfren/wrap/issues/182
[#183]: https://github.com/bfren/wrap/issues/183
[#186]: https://github.com/bfren/wrap/issues/186
[#192]: https://github.com/bfren/wrap/issues/192
[#194]: https://github.com/bfren/wrap/issues/194
[#196]: https://github.com/bfren/wrap/issues/196
[#198]: https://github.com/bfren/wrap/issues/198
[#223]: https://github.com/bfren/wrap/issues/223
[#232]: https://github.com/bfren/wrap/issues/232
[#235]: https://github.com/bfren/wrap/issues/235
[#237]: https://github.com/bfren/wrap/issues/237
[#239]: https://github.com/bfren/wrap/issues/239
[#241]: https://github.com/bfren/wrap/issues/241
[#247]: https://github.com/bfren/wrap/issues/247
[#248]: https://github.com/bfren/wrap/issues/248
[#249]: https://github.com/bfren/wrap/issues/249
[#250]: https://github.com/bfren/wrap/issues/250
[#251]: https://github.com/bfren/wrap/issues/251
[#254]: https://github.com/bfren/wrap/issues/254
[#264]: https://github.com/bfren/wrap/issues/264
[#265]: https://github.com/bfren/wrap/issues/265
[#266]: https://github.com/bfren/wrap/issues/266
[#270]: https://github.com/bfren/wrap/issues/270
[#271]: https://github.com/bfren/wrap/issues/271
[#272]: https://github.com/bfren/wrap/issues/272
[#277]: https://github.com/bfren/wrap/issues/277
[#294]: https://github.com/bfren/wrap/issues/294
[#298]: https://github.com/bfren/wrap/issues/298
[#305]: https://github.com/bfren/wrap/issues/305
[#309]: https://github.com/bfren/wrap/issues/309
[#310]: https://github.com/bfren/wrap/issues/310
[#318]: https://github.com/bfren/wrap/issues/318
[#332]: https://github.com/bfren/wrap/issues/332
[#340]: https://github.com/bfren/wrap/issues/340
[#341]: https://github.com/bfren/wrap/issues/341
[#342]: https://github.com/bfren/wrap/issues/342
[#351]: https://github.com/bfren/wrap/issues/351
[#352]: https://github.com/bfren/wrap/issues/352
[#354]: https://github.com/bfren/wrap/issues/354
[#365]: https://github.com/bfren/wrap/issues/365
[#375]: https://github.com/bfren/wrap/issues/375
[#379]: https://github.com/bfren/wrap/issues/379
[#380]: https://github.com/bfren/wrap/issues/380
[#385]: https://github.com/bfren/wrap/issues/385
[#395]: https://github.com/bfren/wrap/issues/395
