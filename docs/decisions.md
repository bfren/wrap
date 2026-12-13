# Decisions

Why the code is the way it is, and what has never been checked. Each decision was looked at and kept on purpose: change one only for a new reason. Work still to do is in [GitHub issues](https://github.com/bfren/wrap/issues), by milestone.

Earlier plans are in the git history at [`06396aa`](https://github.com/bfren/wrap/tree/06396aaa58534d937fbe6eebcbaf78bd7006cd1f/docs): the move to union types (`union-types-analysis.md`), the bug audits (`audit-plan.md`, and #157), the API review (`api-review.md`, #146 and #147) and the style checks (`style-checks-plan.md`).

## API shape

- **`x.Wrap()` returns a `Monad<T>`**, not a `Maybe<T>` or `Result<T>` like `M.Wrap` and `R.Wrap`. It converts implicitly to both, and projects that use Wrap rely on that (#146).
- **Every sync/async mix of the callbacks stays** in the `…Async` families. The rule and its exceptions are in CLAUDE.md (#147).
- **`Failure` stays a `readonly record struct`.** A record class would save one 40-byte copy but allocate a new object on every `WithMessage` or `WithContext` call, and make `default(Failure)` `null`.
- **`default(Result<T>)` is a `Failure`** with the message `Uninitialised Failure`.
- **`Maybe<T>` and `Result<T>` have `GetEnumerator`**, so you can `foreach` over them, as Rust iterates `Option` and `Result`.
- **`IEither` and `Unsafe` were removed in 3.0, with `Either`.** On `Maybe` and `Result`, `Unwrap()`, `Expect()` and iteration are on the type itself, as in Rust. `UnwrapSingle` has no replacement method, as Rust has none: `Bind(x => x.SingleOrNone())` gets the only item, as `and_then(|v| v.into_iter().exactly_one().ok())` does, and `Unwrap()`, `Expect()` or `UnwrapOrElse()` decide what a miss means.
- **Wrap throws only where you ask it to**: `Unwrap` and `Expect`. Exceptions from your callbacks follow one rule:
  - **Caught where your code returns a plain value**, because that is ordinary .NET code that throws: `Map` on a `Result` (and on a list of `Result`), and the projection in `Select` and `SelectMany` on `Result`. Each runs it through `R.Try`, so the exception becomes a `Failure` that keeps it, and `Map` takes an `R.ExceptionHandler` to change how. This makes `Map(f)` differ from `Bind(x => R.Wrap(f(x)))`. Stopping would be a silent runtime break, so it stays in 3.0 too unless there is a strong new reason.
  - **Ignored by `Audit` and `Inspect`**, so watching a value never changes the result. Their docs say so.
  - **Let through everywhere else**: a callback that returns a `Result`, `Maybe` or `Failure` (`Bind`, `OrElse`, `MapFailure`) is Wrap-aware and reports failure through what it returns, and tests, fallbacks and `Match` arms are your code. Catching there would hide the original failure (`MapFailure`, `OrElse`) or have nowhere to put the exception (every `Maybe` method).
- **Internal code uses `switch` over the union, not `M.Match` or `R.Match`**, which are only for the public `Match` extensions. A `switch` is a type check and a branch, where `Match` calls through delegates the JIT can't inline, and a lambda that captures anything allocates on every call. In a sync `switch` on a `Result`, use `_ =>` and `GetFailure()` rather than a `Failure f` arm, which makes the JIT set up a 40-byte local even on the `Ok` path (see `R.Match`).
- **A null check on a generic `T` stays a branch** (`if (x is not null)`), not a `bool` value (`isSome = x is not null`). As a value, code the JIT first compiles boxes a struct `T` on every call. In a branch, it doesn't (#235).
- **`AssertMessage` doesn't check args when none are given**, so a test can check the message alone. Use `Assert.Empty(failure.Args)` to check there are none.
- **`GetSingle` has only the fluent form**, `result.GetSingle(x => x.Value<int>())`. It infers the list type, and checks at compile time that the list holds the item type. The explicit form, `GetSingle<List<int>, int>()`, is internal: it does the work behind the fluent one.
- **`R.Ok()` returns `Result<bool>`** holding `true`, so `Result<bool>` means either a yes/no answer or "it worked". A `Unit` type would add a type and break every caller.
- **`IMonad<T>.Value` and `IWithId<TId, TValue>.Id` keep their `init` accessors.** Generic code sets them through the interface: `F.Wrap` creates monads with `new TMonad { Value = … }`, and a data layer can create entities with `new T { Id = … }`.
- **Callback parameters are named for the case they handle**: `fNone`, `fSome`, `fFail` and `fOk`, with `fValue` for a fallback value. Sync and async forms of a method use the same names.
- **`Either` was removed in 3.0** (#183). C# union types now cover what it was for: declare a union of your own two cases and `switch` over it. A chaining API that treated `Right` as success would only have copied `Result`. `IWithException` went too: only `Unsafe()` read it, and `Failure.Exception` is still there.
- **Wrap doesn't log.** 2.0 removed `F.Log` and the logging hooks in `F`. `logger.Log(failure)` and `logger.TryLog(failure)` (3.0) are extensions an app calls on its own `ILogger`, in Result next to `Failure`, so there is nothing to set up globally (#239, #241).
- **`ToMaybe` can only replace the failure on a `Task<Result<T>>`**: there is no `ToMaybe(Func<Failure, Maybe<T>>)` or `ToMaybeAsync(Func<Failure, Task<Maybe<T>>>)` on a plain `Result<T>`. A `T` converts to `Maybe<T>`, so on a `Result<string>` a logging lambda that returns a string, such as `f => Log(f)` or `async f => await LogAsync(f)`, would pick a replacing overload and return `Some` instead of `None`. `ToMaybe_Tests` and `ToMaybeAsync_Tests` hold this.
- **No `Validation` type** (FsToolkit, LanguageExt). To collect every failure, run rules that each return the same `Result<T>` and call `Failures()` or `Partition()` on the list. A second type that collects failures would double the API for the rarer case of building a value from fields of different types (#181).
- **`IsTrue` and `IsFalse` stay** on `Maybe<bool>` and `Result<bool>`: they read better than `IsSomeAnd(x => x)`, as `R.Ok()` returns `Result<bool>` (#274).
- **No `Flatten()`, `Zip` or `ValueTask` forms.** `Bind(x => x)` flattens, and LINQ query syntax combines values (`from a in x from b in y select (a, b)`). `ValueTask` overloads would be ambiguous for `async` lambdas, which the compiler infers as `Task` (#274).
- **Async callbacks take no `CancellationToken`**: it would double every `…Async` family. Capture the token in the lambda (#274).
- **`GetValueOrNone` has an `IDictionary` and an `IReadOnlyDictionary` overload**, and `[OverloadResolutionPriority]` picks the read-only one for a type that implements both, such as `Dictionary`, which would otherwise be ambiguous. Neither alone covers enough: `ExpandoObject` and ASP.NET Core's `ViewDataDictionary`, `TempDataDictionary` and `IHeaderDictionary` implement only `IDictionary` (#266).
- **`Maybe` and `Result` keep `!` where they read their value field**, not `[AllowNull]` on the field. Each read follows an `isSome` or `isOk` check, and the constructors keep `null` out of those cases, so `!` states a guarantee where it is relied on. `[AllowNull]` would only say `null` may be stored, and would let a `Some` store one without a warning (#277).

## API names

Decided in #176, which has the full tables.

- **A name means what it means in Rust, F#, Haskell, Scala and LanguageExt**, so people coming from those don't guess wrong. Where those differ, Rust's name wins if it fits C# and Wrap's own words (`Failure`, `Some`, `None`, `Ok`).
- **A method that only joins two others is dropped** in favour of the chain (`Filter(fTest).Map(f)`, not `MapIf`), unless its name says more than its steps (`UnwrapOr`, `Inspect`, `OrElse`, `Audit`).
- **`Maybe` has no `Filter(fTest, fFail)`**: it would have to return a `Result`, so it would only join `ToResult(…)` and `Filter(fTest, fFail)`. Write that chain instead (#264).
- **Old names were marked `[Obsolete]` in 2.x and are removed in 3.0**, with a [migration page](migration-v3.md) listing each replacement. They were never moved to a separate package in a release: a `Wrap.Obsolete` package was built after 2.0.0 and dropped before it was published (#176, #182).
- **`UnwrapOr` and the sync `UnwrapOrElse` are members of `Maybe<T>` and `Result<T>`**. Only the `…Async` forms are extensions.
- **`Failure`, never `Err`**: `MapFailure` and `InspectFailure`, not `MapErr` and `InspectErr`.
- **`Unwrap` with a fallback becomes `UnwrapOrElse`**, because a Rust user expects `Unwrap()` to throw, as it now does, next to `Expect(message)`. Both are members, like `UnwrapOr`, so `UnsafeUnwrapException` lives in Common. The messages follow Rust's: `Expect` on `None` gives only your message, and on a `Failure` your message then the `Failure`.
- **Dropping a `Failure` is the caller's choice, as in Rust**: `results.Values()` drops the `Failure` items with no callback, as `flatten()` does, because `Failures()` and `Partition()` keep them. `result.ToMaybe()` drops it as `ok()` does, next to `ToMaybe(fFail)`.
- **A list method that replaces a LINQ method keeps LINQ's name, with `OrNone`** (`FirstOrNone`, `MaxByOrNone`, `AggregateOrNone`), because .NET users look for the LINQ name. It also means what LINQ means: `MaxByOrNone` takes a key, as LINQ's `MaxBy` does, where Rust's `max_by` takes a comparer. Rust's name is used where LINQ has none (`FilterMap`, `Collect`, `Partition`) (#248).
- **`FilterMap` means Rust's `filter_map`**: run a function that returns a `Maybe` on each item and keep the values.
- **`IsNoneOr` was added after all**, beside `IsSomeAnd`, as Rust's `is_none_or`. #176 left it out until it was needed, but `IsSomeAnd` can't say "valid if missing" without negating both the test and the result (#251).
- **`UserId.Wrap(42)` is the preferred way to create an ID**, and the docs show it first: it is the shortest form and it says `Wrap`, like `M.Wrap` and `R.Wrap`. `new UserId { Value = 42 }` and `42.WrapId<UserId>()` stay, `WrapId` for generic code where the ID type is a type parameter (bfren/dotnet#71).
- **`FailureOrNone` is Rust's `err()`**, the counterpart of `ToMaybe()`, which is `ok()`. `Failure()` would read as the type, and `OrNone` says it gives a `Maybe`, as the list methods do (#250).
- **No `TryFold`**: `Try` already means "catch exceptions" (`R.Try`), and in .NET the bool-and-`out` pattern.

## Culture and formatting

- **`F.DisplayCulture` is only for text people read or type**, and is one setting for the whole process, en-GB by default. Wrap is a library, so the app sets it once at startup. `F.Format`, monad printing, `M.Parse…`, `TextBoxForMaybe`, `HiddenForMonad` and form values in the MVC binders use it. Values a machine reads back use `CultureInfo.InvariantCulture`, which apps can't change: typed IDs, `Id.Dapper`, and route and query values in the MVC binders, which follow the culture ASP.NET Core gives each value. So an app's locale can't turn the database text `"42.5"` into ID 425 (rule in CLAUDE.md, #232).
- **The default culture is built by Wrap, not loaded from the operating system**: the invariant culture with British date, currency and percent formats (`F.CreateDisplayCulture`). Loading en-GB threw in apps with `InvariantGlobalization`, and ICU's en-GB data can change between ICU versions. Only British conventions are copied, long dates have no comma after the day name (`Friday 3 April 2026`), and weeks start on Sunday. ICU quirks (`Sept`, three decimal places for `N` and `P`, `∞`, `am`/`pm`) stay invariant. `DisplayCulture_Tests` pins the formats, and `Tests.Common.Invariant` runs in invariant mode to check the culture loads there.
- **`F.Format` looks up named placeholders on the static type `T`**, not the runtime type, so `F.Format("{Name}", (object)user)` leaves `{Name}` in the text. Nothing in Wrap calls it that way. Keep it: it is what makes the lookup trim-safe without consumers registering types.
- **`F.Format` prints an array argument as its type name**, as `string.Format` does. Pass `string.Join(", ", names)` to show the values.
- **`F.Format` never throws.** Invalid input, including an invalid format such as `{0:Q}`, or a property getter that throws, returns the format string unchanged.
- **`F.Format` reads placeholder numbers with the invariant culture**: `{0}` is structure, not text people read, so `F.DisplayCulture` applies only to the values it formats (#277).
- **`M.Parse<T>` and `R.Parse<T>` replace a parse function for each type**, and use each type's own default styles rather than Wrap's, so `decimal` allows a trailing sign but no exponent. The MVC binders read the same way and don't fall back to JSON for those types, and the ID handlers read database text with the invariant culture. There is no separate form for IDs: they ignore the culture passed in, so `M.Parse<UserId>(s)` reads with the invariant culture whatever `F.DisplayCulture` is (#247).

## JSON

- **`Maybe<T>` is marked `[JsonConverter(typeof(MaybeJsonConverter<>))]`**, so it needs no registration and works with source generation and native AOT. The converter lives in `Wrap.Maybe` for that reason, forwarded from `Wrap`. System.Text.Json's own union handling doesn't fit: it writes `{"Value":42}` and `{}`, and can't read them back without a custom classifier. Typed IDs keep the factory in `AddWrapConverters`, because an open generic converter can't match a closed ID type such as `UserId`. For AOT, mark each one with a closed `MonadJsonConverter<TMonad, TValue>` (#164).
- **`None` is written as JSON `null`**, by Wrap's own converter, which takes priority over the built-in union handling (that would write `{}`). With `WhenWritingNull` a `None` is still written, because `Maybe<T>` is a struct. Use `WhenWritingDefault`, which skips `None` and still writes `Some(0)`.
- **In a nested `Maybe<Maybe<T>>`, `Some(None)` is written as `null`**, so it reads back as `None`.
- **A `Maybe<T>` can't be a dictionary key.** Typed IDs can.
- **The converters detect empty input by matching English exception text.** No clean fix was found: a reader passed in directly starts at `JsonTokenType.None` even when it holds valid JSON.

## MVC

- **A missing or empty `Maybe<T>` value binds as `None`, and a value that doesn't parse fails binding** (a 400 with `[ApiController]`). The attempted value for `None` is empty, so a form shown again leaves the field blank.
- **Typed IDs implement `ISpanParsable<TId>`**, so ASP.NET Core binds them from a route or query string in Minimal APIs, native AOT included, and MVC. Minimal APIs and the AOT request delegate generator find the static `TryParse` inherited from `IntId<TId>` and the other base types. They read with `CultureInfo.InvariantCulture` and ignore the provider passed in, so an ID reads the same whatever culture the app or caller uses (#232). The span overloads match the `M.Parse…` functions, though ASP.NET Core only calls the `string` ones. `IUtf8SpanParsable` is left out, as nothing in Wrap reads UTF-8. CA1000 is suppressed on them, as the interface needs static members on the type (#186).
- **`Maybe<T>` doesn't implement `IParsable`.** Minimal APIs already bind `int?`, which `M.Wrap` turns into a `Maybe`, and a missing `Maybe<int>` would still be a 400 without `= default`. `TryParse` can't call `T.TryParse` on an unconstrained `T`, so under AOT it could only parse a fixed list of types, and would reject valid values of any other type. It would also add a second way to parse beside `M.Parse…`. A prototype showed both (#186).
- **`Html.CheckBoxForMaybe` never gives `None`.** A checkbox always posts a value, so it binds as `Some(true)` or `Some(false)`. Use a select or radio buttons to keep `None`.

## Cache

- **`WrapCache` has no locking.** Calls for a missing key that arrive together each run their value factory, and the last value stored wins. A `shortcut:` comment in `WrapCache.cs` says when to add per-key de-duplication.
- **Options you pass are used as they are**, so they must set `Size` when the `MemoryCache` has a `SizeLimit`. Calls without options use `Size = 1`, which `MemoryCache` ignores when there is no size limit (#129).
- **Entries stored without options expire one hour after they are stored**, however often they are read. Absolute rather than sliding, so cached data is never more than an hour old and keys nobody reads are dropped; a sliding expiry would keep a key read every few minutes forever. With no locking, a popular key's factory can run several times at once when it expires, once an hour. Options you pass are used as they are, so options with no expiry keep the entry until it is removed (#157, #198).
- **The sync and async `GetOrCreate` bodies stay as near-copies.** Merging them would mean blocking on async code.
- **`WrapCache` names the calling method explicitly** in each failure context. `[CallerMemberName]` can't come after `Fail`'s `params`, and would silently take a helper's name if `Find` were called from one. `Context_Tests` holds each context (#277).

## Dapper

- **A database value that is a number but doesn't fit the ID type throws `OverflowException`**, whether it is a number type or text such as `"3000000000"`. A whole number stored as text (`"42.0"`, `"1,000"`) is read as that number. Text that isn't a number gives the default ID, as `Parse_Tests` expects.
- **A 16-byte array is read as a Guid in `Guid.ToByteArray()` order.** Bytes in RFC 4122 order (MySQL `UUID_TO_BIN`, Oracle `SYS_GUID`) read back as a different Guid. A `shortcut:` comment in `GuidIdTypeHandler.cs` records this.
- **The ID handlers work with Dapper.AOT as they are**, registered with `[module: TypeHandler(typeof(TId), typeof(THandler))]`: its generated code adapts a plain `SqlMapper.TypeHandler<T>`. Native `DbValueHandler<T>` handlers were left out: they would only save a box per value, for a second package and a second copy of the parse rules. Tested with Microsoft.Data.Sqlite under `dotnet run` and a native AOT publish, with no warnings (#196).

## Release and CI

- **Every package except the `….Testing` packages sets `IsAotCompatible`**, so the trim and AOT analyzers run on every build. The JSON converter factories and MVC model binders are marked `[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`, so an app that publishes with native AOT is warned where it calls `AddWrapConverters` or `AddWrapModelBinders`. The converters themselves read and write values through `options.GetTypeInfo<T>()`, so they are AOT-safe and use the app's source-generated context. Plain Dapper emits IL at runtime, so under AOT `Wrap.Id.Dapper` needs Dapper.AOT (see Dapper above). A native AOT publish of a console app using Maybe, Result, `F.Format`, and JSON through a source-generated context with a marked ID, ran with no warnings from Wrap. The cache was referenced but not called (#164).
- **The `….Testing` packages declare their `xunit.v3.assert` dependency**, at the version Wrap builds with. xunit pins its assert exactly, so a consumer on an older xunit fails at restore (NU1107) and must update xunit to match. Hidden with `PrivateAssets="All"`, it restored and built, then failed at runtime with `FileNotFoundException` (#237).
- **Wrap 2.x and later target .NET 11 only.** 1.x lives on the `v1` branch and gets fixes only. Targeting .NET 10 as well was tried and not merged (see CLAUDE.md).
- **The `[Failure]` generator writes `\n` everywhere**, not `AppendLine`, so the generated code is the same on every OS. `LineEndings_Tests` holds this (#277).
- **`main`'s CHANGELOG lists every release, 1.x included.** The `v1` branch has its own CHANGELOG, updated in the same pull request as each fix. After each 1.x release, copy its entry to `main` in a separate commit, in version order (so 1.4.1 sits below 2.0.0), with its compare link. Nothing reads the CHANGELOG automatically, so it is kept for readers only (#160).
- **Allocation regressions are checked by the `Allocations` workflow**, not unit tests, because CI tests a Debug build, which boxes values that a Release build doesn't. The limits are in `apps/Benchmarks/allocations.json`.
- **No PublicApiAnalyzers.** Package validation against the last release (`PackageValidationBaselineVersion` in `src/Directory.Build.props`) catches breaking changes, and additions are reviewed in the source diff (#180).
- **The build is the only style gate**, so the shared workflow runs with `style: false` (see CLAUDE.md).
- **The packed packages are tested by the `Package smoke test` workflow**, which runs `apps/PackageSmoke/run.sh`: it packs every package, installs them in an xunit v3 project with its own package cache, and runs one check per feature. It also compiles a copy of every example in `docs/` (`DocsExamples.cs`), and runs the testing page's examples. The copy is kept by hand: pulling the examples out of the Markdown would mean writing every example to compile on its own. The project is listed in the solution as files, not a project, because it only restores from the packages the script packs. It covers what the unit tests can't: packaging mistakes, and APIs that only work through `InternalsVisibleTo`.

## Never checked

No test or real use covers these yet.

- The cache under load.
- MVC binding with `[ApiController]`. It was checked in a scratch app (a bad value gives a 400), but there is no test for it in the repo.
- `Html.TextBoxForMaybe` and `Html.CheckBoxForMaybe` rendered in a real view. Their tests check the arguments passed to MVC's helpers.
- The shared workflows in `bfren/dotnet` (`prepare.yml`, `test.yml`, `publish.yml` and `notify.yml`).
- The vendored JavaScript under `apps/AppMvc/wwwroot`.
- Binary compatibility with the 2.0.0 betas, which only matters if anyone ships against them.
