# Decisions

Why the code is the way it is, and what has never been checked. Each decision was kept on purpose: change one only for a new reason. Each entry gives the outcome and a sentence of why. The linked issue or pull request has the full reasoning. Work still to do is in [GitHub issues](https://github.com/bfren/wrap/issues), by milestone.

Earlier plans are in the git history at [`06396aa`](https://github.com/bfren/wrap/tree/06396aaa58534d937fbe6eebcbaf78bd7006cd1f/docs): the move to union types (`union-types-analysis.md`), the bug audits (`audit-plan.md`, and #157), the API review (`api-review.md`, #146 and #147) and the style checks (`style-checks-plan.md`).

## API shape

- **`x.Wrap()` returns a `Monad<T>`**, not a `Maybe<T>` or `Result<T>`: it converts implicitly to both, and projects that use Wrap rely on that (#146).
- **Every sync/async mix of the callbacks stays** in the `…Async` families. The rule is in CLAUDE.md (#147, #254).
- **`Failure` stays a `readonly record struct`**: a record class would allocate on every `WithMessage` or `WithContext` call and make `default(Failure)` `null` (#108).
- **`default(Result<T>)` is a `Failure`** with the message `Uninitialised Failure` (#108).
- **`Maybe<T>` and `Result<T>` have `GetEnumerator`**, so you can `foreach` over them, as Rust iterates `Option` and `Result` (#108).
- **`IEither` and `Unsafe` were removed in 3.0**: `Unwrap()`, `Expect()` and iteration are on `Maybe` and `Result` themselves, as in Rust, and `UnwrapSingle` has no replacement, as Rust has none (#183).
- **Wrap throws only where you ask it to**: `Unwrap` and `Expect`. Exceptions from your callbacks (#123, #176):
  - **are caught where your code returns a plain value** (`Map`, and the projection in `Select` and `SelectMany`, on `Result`), through `R.Try`, so `Map(f)` differs from `Bind(x => R.Wrap(f(x)))`. Stopping would be a silent runtime break.
  - **are ignored by `Audit` and `Inspect`**, so watching a value never changes the result.
  - **are let through everywhere else**: a callback that returns a `Result`, `Maybe` or `Failure` reports failure through what it returns, and catching would hide the original failure.
- **Internal code uses `switch` over the union, not `M.Match` or `R.Match`**: a `switch` is a type check and a branch, where `Match` calls through delegates the JIT can't inline (#176).
- **A null check on a generic `T` stays a branch** (`if (x is not null)`), not a `bool` value: as a value, Tier-0 code boxes a struct `T` on every call (#235).
- **`AssertMessage` doesn't check args when none are given**, so a test can check the message alone (#71).
- **`GetSingle` has only the fluent form**, `result.GetSingle(x => x.Value<int>())`: it infers the list type and checks at compile time that the list holds the item type (#147).
- **`R.Ok()` returns `Result<bool>`** holding `true`: a `Unit` type would add a type and break every caller (#146).
- **`IMonad<T>.Value` and `IWithId<TId, TValue>.Id` keep their `init` accessors**, because generic code sets them through the interface (`new TMonad { Value = … }`) (#146).
- **Callback parameters are named for the case they handle** (`fNone`, `fSome`, `fFail`, `fOk`, `fValue` for a fallback value), the same in sync and async forms (#147).
- **`Either` was removed in 3.0**: C# union types cover what it was for, and a chaining API that treated `Right` as success would only have copied `Result` (#183).
- **Wrap doesn't log.** `logger.Log(failure)` and `logger.TryLog(failure)` are extensions an app calls on its own `ILogger`, so there is nothing to set up globally (#239, #241).
- **`ToMaybe` can only replace the failure on a `Task<Result<T>>`**: a `T` converts to `Maybe<T>`, so on a plain `Result<string>` a logging lambda that returns a string would pick a replacing overload and return `Some` (#147).
- **No `Validation` type**: run rules that each return the same `Result<T>` and call `Failures()` or `Partition()`, rather than double the API for the rarer case (#181).
- **`IsTrue` and `IsFalse` stay** on `Maybe<bool>` and `Result<bool>`: they read better than `IsSomeAnd(x => x)` (#274).
- **No `Flatten()`, `Zip` or `ValueTask` forms**: `Bind(x => x)` and LINQ query syntax already do the first two, and `ValueTask` overloads would be ambiguous for `async` lambdas (#274).
- **Async callbacks take no `CancellationToken`**: it would double every `…Async` family. Capture the token in the lambda (#274).
- **`GetValueOrNone` has an `IDictionary` and an `IReadOnlyDictionary` overload**, with `[OverloadResolutionPriority]` on the read-only one: neither alone covers `Dictionary`, `ExpandoObject` and ASP.NET Core's dictionaries (#266).

## API names

#176 has the full tables.

- **A name means what it means in Rust, F#, Haskell, Scala and LanguageExt**, so people coming from those don't guess wrong. Where those differ, Rust's name wins if it fits C# and Wrap's own words (`Failure`, `Some`, `None`, `Ok`) (#176).
- **A method that only joins two others is dropped** in favour of the chain (`Filter(fTest).Map(f)`, not `MapIf`), unless its name says more than its steps (`UnwrapOr`, `Inspect`, `OrElse`, `Audit`) (#176).
- **`Maybe` has no `Filter(fTest, fFail)`**: it would only join `ToResult(…)` and `Result`'s `Filter(fTest, fFail)` (#264).
- **Old names were marked `[Obsolete]` in 2.x and are removed in 3.0**, listed in the [migration page](migration-v3.md). A `Wrap.Obsolete` package was built and dropped before it was published (#182).
- **`UnwrapOr` and the sync `UnwrapOrElse` are members of `Maybe<T>` and `Result<T>`**. Only the `…Async` forms are extensions (#176).
- **`Failure`, never `Err`**: `MapFailure` and `InspectFailure`, not `MapErr` and `InspectErr` (#176).
- **`Unwrap` with a fallback became `UnwrapOrElse`**, because a Rust user expects `Unwrap()` to throw, as it now does. The `Expect` messages follow Rust's (#176).
- **Dropping a `Failure` is the caller's choice, as in Rust**: `Values()` drops them as `flatten()` does, and `ToMaybe()` as `ok()` does (#176).
- **A list method that replaces a LINQ method keeps LINQ's name, with `OrNone`**, and LINQ's meaning (`MaxByOrNone` takes a key): .NET users look for the LINQ name. Rust's name is used where LINQ has none (#248).
- **`FilterMap` means Rust's `filter_map`**: run a function that returns a `Maybe` on each item and keep the values (#176).
- **`IsNoneOr` was added after all**, as Rust's `is_none_or`: `IsSomeAnd` can't say "valid if missing" without negating both the test and the result (#251).
- **`UserId.Wrap(42)` is the preferred way to create an ID**: it is the shortest form and says `Wrap`, like `M.Wrap` and `R.Wrap`. `WrapId` stays for generic code (bfren/dotnet#71).
- **`FailureOrNone` is Rust's `err()`**: `Failure()` would read as the type, and `OrNone` says it gives a `Maybe` (#250).
- **No `TryFold`**: `Try` already means "catch exceptions" (`R.Try`), and in .NET the bool-and-`out` pattern (#176).

## Culture and formatting

- **`F.DisplayCulture` is only for text people read or type**, one setting for the whole process, en-GB by default: values a machine reads back use the invariant culture, so an app's locale can't turn the database text `"42.5"` into ID 425. The rule is in CLAUDE.md (#232).
- **The default culture is built by Wrap, not loaded from the operating system**: loading en-GB threw with `InvariantGlobalization`, and ICU's data changes between versions. `DisplayCulture_Tests` pins the formats (#175).
- **`F.Format` looks up named placeholders on the static type `T`**, not the runtime type: that is what makes the lookup trim-safe without consumers registering types (#121).
- **`F.Format` prints an array argument as its type name**, as `string.Format` does (#133).
- **`F.Format` never throws**: invalid input, an invalid format or a getter that throws returns the format string unchanged (#112).
- **`M.Parse<T>` and `R.Parse<T>` use each type's own default styles**, rather than Wrap's, so `decimal` allows a trailing sign but no exponent. IDs ignore the culture passed in and read with the invariant culture (#247).

## JSON

- **`Maybe<T>` is marked `[JsonConverter(typeof(MaybeJsonConverter<>))]`**, so it needs no registration and works with native AOT: System.Text.Json's own union handling writes `{"Value":42}` and can't read it back. Typed IDs need `AddWrapConverters`, or a closed `MonadJsonConverter<TMonad, TValue>` for AOT (#164).
- **`None` is written as JSON `null`**. With `WhenWritingNull` it is still written, because `Maybe<T>` is a struct: use `WhenWritingDefault` (#133).
- **In a nested `Maybe<Maybe<T>>`, `Some(None)` is written as `null`**, so it reads back as `None` (#112).
- **A `Maybe<T>` can't be a dictionary key.** Typed IDs can (#133).
- **The converters detect empty input by matching English exception text**: a reader passed in directly starts at `JsonTokenType.None` even when it holds valid JSON, so there is no cleaner test (#121).

## MVC

- **A missing or empty `Maybe<T>` value binds as `None`, and a value that doesn't parse fails binding** (a 400 with `[ApiController]`), so a bad value is never silently `None` (#124).
- **Typed IDs implement `ISpanParsable<TId>`**, so ASP.NET Core binds them from a route or query string in Minimal APIs, native AOT included, and MVC. They read with the invariant culture whatever the provider passed in (#186, #232).
- **`Maybe<T>` doesn't implement `IParsable`**: under AOT it could only parse a fixed list of types, and Minimal APIs already bind `int?`, which `M.Wrap` turns into a `Maybe` (#186).
- **`Html.CheckBoxForMaybe` never gives `None`**, because a checkbox always posts a value. Use a select or radio buttons to keep `None` (#147).

## Cache

- **Options you pass are used as they are**, so they must set `Size` when the `MemoryCache` has a `SizeLimit`. Calls without options use `Size = 1` (#129).
- **Entries stored without options expire one hour after they are stored**, however often they are read: absolute rather than sliding, so cached data is never more than an hour old (#157, #198).
- **The sync and async `GetOrCreate` bodies stay as near-copies**: merging them would mean blocking on async code (#121).

## Dapper

- **A database value that is a number but doesn't fit the ID type throws `OverflowException`**, rather than wrapping round to a different ID. Text that isn't a number gives the default ID (#93).
- **The ID handlers work with Dapper.AOT as they are**: native `DbValueHandler<T>` handlers would only save a box per value, for a second package and a second copy of the parse rules (#196).

## Release and CI

- **Every package except the `….Testing` packages sets `IsAotCompatible`**, so the trim and AOT analyzers run on every build. `AddWrapConverters` and `AddWrapModelBinders` are marked `[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`, so an AOT app is warned where it calls them (#164, #196).
- **The `….Testing` packages declare their `xunit.v3.assert` dependency**: hidden with `PrivateAssets="All"`, a consumer on an older xunit failed at runtime instead of at restore (#237).
- **Wrap 2.x and later target .NET 11 only**, because they are built on C# 15 union types. 1.x lives on the `v1` branch and gets fixes only. Also targeting `net10.0` worked with PolySharp but was not merged: consumers would need the .NET 11 SDK and C# 15 on .NET 10, which Microsoft doesn't support, and both reach end of support in November 2028. Point .NET 10 users to 1.x (#142).
- **`main`'s CHANGELOG lists every release, 1.x included.** After each 1.x release, copy its entry from the `v1` branch to `main` in a separate commit, in version order, with its compare link (#160).
- **Allocation regressions are checked by the `Allocations` workflow**, not unit tests, because CI tests a Debug build, which boxes values that a Release build doesn't (#108).
- **No PublicApiAnalyzers**: package validation against the last release catches breaking changes, and additions are reviewed in the source diff (#180).
- **The build is the only style gate**, so the shared workflow runs with `style: false` (#140).
- **The packed packages are tested by the `Package smoke test` workflow** (`apps/PackageSmoke/run.sh`), which catches packaging mistakes and APIs that only work through `InternalsVisibleTo`. Its copy of the docs examples (`DocsExamples.cs`) is kept by hand: pulling them out of the Markdown would mean writing every example to compile on its own (#158).

## Never checked

No test or real use covers these yet.

- The cache under load.
- MVC binding with `[ApiController]`. It was checked in a scratch app (a bad value gives a 400), but there is no test for it in the repo.
- `Html.TextBoxForMaybe` and `Html.CheckBoxForMaybe` rendered in a real view. Their tests check the arguments passed to MVC's helpers.
- The shared workflows in `bfren/dotnet` (`prepare.yml`, `test.yml`, `publish.yml` and `notify.yml`).
- The vendored JavaScript under `apps/AppMvc/wwwroot`.
- Binary compatibility with the 2.0.0 betas, which only matters if anyone ships against them.
