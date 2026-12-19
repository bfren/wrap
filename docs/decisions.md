# Decisions

Why the code is the way it is, and what has never been checked. Each decision was kept on purpose: change one only for a new reason. Each entry gives the outcome and a sentence of why. The linked issue or pull request has the full reasoning. Work still to do is in [GitHub issues](https://github.com/bfren/wrap/issues), by milestone.

Earlier plans are in the git history at [`06396aa`](https://github.com/bfren/wrap/tree/06396aaa58534d937fbe6eebcbaf78bd7006cd1f/docs): the move to union types (`union-types-analysis.md`), the bug audits (`audit-plan.md`, and #157), the API review (`api-review.md`, #146 and #147) and the style checks (`style-checks-plan.md`).

## API shape

- **`x.Wrap()` returns a `Monad<T>`**, not a `Maybe<T>` or `Result<T>`: it converts implicitly to both, and projects that use Wrap rely on that (#146).
- **Every sync/async mix of the callbacks stays** in the `…Async` families. The rule is in CLAUDE.md (#147, #254).
- **`Failure` stays a `readonly record struct`**: a record class would allocate on every `WithMessage` or `WithContext` call and make `default(Failure)` `null` (#108).
- **`IEither` and `Unsafe` were removed in 3.0**: `Unwrap()`, `Expect()` and iteration are on `Maybe` and `Result` themselves, as in Rust, and `UnwrapSingle` has no replacement, as Rust has none (#183).
- **Wrap throws only where you ask it to**: `Unwrap` and `Expect`. Exceptions from your callbacks (#123, #176):
  - **are caught where your code returns a plain value** (`Map`, and the projection in `Select` and `SelectMany`, on `Result`), through `R.Try`, so `Map(f)` differs from `Bind(x => R.Wrap(f(x)))`. Stopping would be a silent runtime break.
  - **are ignored by `Audit` and `Inspect`**, so watching a value never changes the result.
  - **are let through everywhere else**: a callback that returns a `Result`, `Maybe` or `Failure` reports failure through what it returns, and catching would hide the original failure.
- **Internal code uses `switch` over the union, not `M.Match` or `R.Match`**: a `switch` is a type check and a branch, where `Match` calls through delegates the JIT can't inline (#176).
- **A null check on a generic `T` stays a branch** (`if (x is not null)`), not a `bool` value: as a value, Tier-0 code boxes a struct `T` on every call (#235).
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
- **`Maybe` and `Result` keep `!` where they read their value field**, not `[AllowNull]` on the field: each read follows an `isSome` or `isOk` check, and `[AllowNull]` would let a `Some` store `null` without a warning (#277).

## API names

#176 has the full tables.

- **A name means what it means in Rust, F#, Haskell, Scala and LanguageExt**, so people coming from those don't guess wrong. Where those differ, Rust's name wins if it fits C# and Wrap's own words (`Failure`, `Some`, `None`, `Ok`) (#176).
- **A method that only joins two others is dropped** in favour of the chain (`Filter(fTest).Map(f)`, not `MapIf`), unless its name says more than its steps (`UnwrapOr`, `Inspect`, `OrElse`, `Audit`) (#176).
- **`Maybe` has no `Filter(fTest, fFail)`**: it would only join `ToResult(…)` and `Result`'s `Filter(fTest, fFail)` (#264).
- **`Unwrap` with a fallback became `UnwrapOrElse`**, because a Rust user expects `Unwrap()` to throw, as it now does. The `Expect` messages follow Rust's (#176).
- **A list method that replaces a LINQ method keeps LINQ's name, with `OrNone`**, and LINQ's meaning (`MaxByOrNone` takes a key): .NET users look for the LINQ name. Rust's name is used where LINQ has none (#248).
- **`FailureOrNone` is Rust's `err()`**: `Failure()` would read as the type, and `OrNone` says it gives a `Maybe` (#250).
- **No `TryFold`**: `Try` already means "catch exceptions" (`R.Try`), and in .NET the bool-and-`out` pattern (#176).

## Culture and formatting

- **`F.DisplayCulture` is only for text people read or type**: values a machine reads back use the invariant culture, so an app's locale can't turn the database text `"42.5"` into ID 425. The rule is in CLAUDE.md (#232).
- **The default culture is built by Wrap, not loaded from the operating system**: loading en-GB threw with `InvariantGlobalization`, and ICU's data changes between versions. `DisplayCulture_Tests` pins the formats (#175).
- **`F.Format` looks up named placeholders on the static type `T`**, not the runtime type: that is what makes the lookup trim-safe without consumers registering types (#121).
- **`F.Format` reads placeholder numbers with the invariant culture**: `{0}` is structure, not text people read (#277).
- **No `Format` extension methods on `CultureInfo`**: Wrap can't use them in place of `Convert.ToString`, as lists, a `null` from `ToString()` and exceptions come out differently, and each call allocates about 128 B more (#309).
- **`M.Parse<T>` and `R.Parse<T>` use each type's own default styles**, rather than Wrap's, so `decimal` allows a trailing sign but no exponent. IDs ignore the culture passed in and read with the invariant culture (#247).

## JSON

- **`Maybe<T>` is marked `[JsonConverter(typeof(MaybeJsonConverter<>))]`**, so it needs no registration and works with native AOT: System.Text.Json's own union handling writes `{"Value":42}` and can't read it back. Typed IDs need `AddWrapConverters`, or a closed `MonadJsonConverter<TMonad, TValue>` for AOT (#164).
- **The converters detect empty input by matching English exception text**: a reader passed in directly starts at `JsonTokenType.None` even when it holds valid JSON, so there is no cleaner test (#121).

## ASP.NET Core

- **`Wrap.Mvc` was removed in 3.0**: MVC binds typed IDs itself, and the rest of the package took more fixes than it was worth, as a binding mistake often gives a wrong value with no error. It stays in 1.x (#318).
- **Typed IDs implement `ISpanParsable<TId>`**, so ASP.NET Core binds them from a route or query string in Minimal APIs, native AOT included, and MVC. They read with the invariant culture whatever the provider passed in (#186, #232).
- **`Maybe<T>` doesn't implement `IParsable`**: under AOT it could only parse a fixed list of types, and Minimal APIs already bind `int?`, which `M.Wrap` turns into a `Maybe` (#186).

## Cache

- **Entries stored without options expire one hour after they are stored, not after they were last read**: a sliding expiry would keep a key that is read every few minutes forever (#157, #198).
- **The sync and async `GetOrCreate` bodies stay as near-copies**: merging them would mean blocking on async code (#121).
- **`WrapCache` names the calling method explicitly** in each failure context: `[CallerMemberName]` can't come after `Fail`'s `params`, and would take a helper's name (#277).

## Dapper

- **The ID handlers work with Dapper.AOT as they are**: native `DbValueHandler<T>` handlers would only save a box per value, for a second package and a second copy of the parse rules (#196).
- **`Wrap.Id.Dapper` stays `IsAotCompatible`**: rooted in a native AOT publish, its own code gives no warnings. Queries still need Dapper.AOT, because plain Dapper maps results by reflection, which is Dapper's code, not this package's (#296).

## Release and CI

- **The `….Testing` packages declare their `xunit.v3.assert` dependency**: hidden with `PrivateAssets="All"`, a consumer on an older xunit failed at runtime instead of at restore (#237).
- **Wrap 2.x and later target .NET 11 only**, because they are built on C# 15 union types. 1.x lives on the `v1` branch and gets fixes only. Also targeting `net10.0` worked with PolySharp but was not merged: consumers would need the .NET 11 SDK and C# 15 on .NET 10, which Microsoft doesn't support, and both reach end of support in November 2028. Point .NET 10 users to 1.x (#142).
- **`main`'s CHANGELOG lists every release, 1.x included.** After each 1.x release, copy its entry from the `v1` branch to `main` in a separate commit, in version order, with its compare link (#160).
- **No PublicApiAnalyzers**: package validation against the last release catches breaking changes, and additions are reviewed in the source diff (#180).
- **The packed packages are tested by the `Package smoke test` workflow** (`apps/PackageSmoke/run.sh`), which catches packaging mistakes and APIs that only work through `InternalsVisibleTo`. Its copy of the docs examples (`DocsExamples.cs`) is kept by hand: pulling them out of the Markdown would mean writing every example to compile on its own (#158).
- **The same workflow publishes `apps/AotSmoke` with native AOT** against those packages, with warnings as errors and every `IsAotCompatible` assembly rooted, so ILC compiles every method, not only those the app calls: the analyzers can miss a warning, and a consumer's publish would name only the assembly. All seven assemblies are rooted in one app: rooting a member marked `[RequiresUnreferencedCode]` gives no warning, only an unannotated caller does (#296).

## Never checked

No test or real use covers these yet.

- The cache under load.
- The shared workflows in `bfren/dotnet` (`prepare.yml`, `test.yml`, `publish.yml` and `notify.yml`).
- Binary compatibility with the 2.0.0 betas, which only matters if anyone ships against them.
