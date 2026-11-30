# Open items and decisions

What is still to do for Wrap 2.0.0, and the decisions that explain why the code is the way it is. Everything else from the earlier plans is done.

This file replaces four documents, which are kept in the git history at [`06396aa`](https://github.com/bfren/wrap/tree/06396aaa58534d937fbe6eebcbaf78bd7006cd1f/docs):

- `union-types-analysis.md`: the move to C# 15 union types, with the benchmark reasoning in section 10.
- `audit-plan.md`: six audits for bugs, all fixed or decided. A seventh audit, on 28 November 2026, is recorded in #157.
- `api-review.md`: the public API review behind #146 and #147, both done.
- `style-checks-plan.md`: making the build the only style gate, done.

Last checked against the code on 28 November 2026.

## To do

### At release

- [x] Once #159 is merged, replace the wiki Home page (it still describes Wrap 1) with links to `docs/`, where the documentation now lives. Its links point at `main`, so pushing it earlier would leave them broken.
- [x] After 2.0.0 is published, set `EnablePackageValidation` back to `true` in `src/Directory.Build.props`. `PackageValidationBaselineVersion` is already `2.0.0`.

### After 2.0.0

- [ ] Decide whether to add `Microsoft.CodeAnalysis.PublicApiAnalyzers`, so every change to the public API shows in review.
- [ ] Add the first group of methods from the comparison with F# (with FsToolkit), Rust and LanguageExt (30 November 2026), with the full set of async overloads. The names are decided (see **New method names** under Decisions):
  - `Collect`: `IEnumerable<Result<T>>` to `Result<IEnumerable<T>>`, stopping at the first failure, and the same for `Maybe`. An async form on `IEnumerable<Task<Result<T>>>` covers what `Traverse` would.
  - `Values`: the values of the `Some` or `Ok` items, unwrapped. It replaces the list `Filter()`, which keeps them wrapped. `Failures`: the failures of the `Failure` items.
  - `Partition`: a tuple `(Values, Failures)`.
  - `MapFailure(Func<Failure, Failure>)`, today written as `OrElse(f => R.Fail<T>(…))`.
  - `Transpose` between `Maybe<Result<T>>` and `Result<Maybe<T>>`.
  - `IsSomeAnd` and `IsOkAnd`, which take a test.
  - `FilterMap(Func<T, Maybe<TReturn>>)` on `IEnumerable<T>`, giving the values of the `Some` results, unwrapped (Rust `filter_map`). It sits next to the obsolete `FilterMap(fTest, f)`: the receiver and the number of callbacks differ, so the two don't clash.
  - `UnwrapOr(T value)`.
  - `M.ParseEnum<TEnum>`.
- [ ] In 2.x, add the new names and mark the old ones `[Obsolete]`, with the replacement in the message, so that 3.0 only removes them (see **Names for FP consistency** under Decisions). Each obsolete method calls its replacement. Move the tests and the `docs/` examples to the new names (CI fails on CS0618), and keep tests of the old methods under `#pragma warning disable CS0618` until 3.0.
  - Renames: `IfSome` and `IfOk` to `Inspect`, `IfFailed` to `InspectFailure`, `IfNone` to `InspectNone`, `Unwrap(fNone)` and `Unwrap(fFail)` to `UnwrapOrElse`.
  - Obsolete with a chain to use instead: `Result.Unwrap(fFail, fValue)` (`.InspectFailure(fFail).UnwrapOrElse(_ => fValue())`), `MapIf` and `BindIf` (`Filter(fTest).Map(f)` or `.Bind(f)`), `If` (`Bind(x => fTest(x) ? fTrue(x) : fFalse(x))`), `MatchIf` (`Match` with the same ternary), and on lists `Filter()` (`Values()`), `Filter(fTest)` (`Values().Where(fTest)`), `FilterMap(fTest, f)` and `FilterBind(fTest, f)` (`Values().Where(fTest).Select(f)`).
  - Update `docs/chaining.md` and `docs/migration-v2.md`, which name `FilterMap` and `FilterBind`, and write a 3.0 migration page listing the removals.
- [ ] Later, if they will be used: `ToNullable` (value and reference types need separate classes because of the constraints), `IAsyncEnumerable` forms of the list methods, and `IsNoneOr`.
- [ ] Design collecting every failure instead of stopping at the first (FsToolkit `Validation`), for form and DTO validation. It needs a `Failure` that can hold several, or a separate type.
- [x] Once 1.4.1 is released from `v1` (#161), copy its CHANGELOG entry to `main`, between 2.0.0 and 1.4.0.
- [ ] Decide how far to support trimming and native AOT (#164). No project sets `IsAotCompatible`, so apps that publish with AOT get no warning from Wrap. Building with `-p:IsAotCompatible=true` (29 November 2026) gave no warnings in Maybe, Result, Either, Id or Caching, and warnings in:
  - **All, JSON:** `MaybeJsonConverterFactory` and `MonadJsonConverterFactory` create converters with `MakeGenericType` and `Activator.CreateInstance`, and `MonadJsonConverterFactory` calls `GetConstructor` without annotations. The converters call `JsonSerializer` and `options.GetConverter` without type info, so they only work with a source-generated context that covers `T`. The source generator can't use these factories at all.
  - **All.Mvc:** both binder providers use `MakeGenericType` and `Activator`. `WrapModelBinder` copies a value by serialising it to JSON and reading it back, and creates a non-generic `JsonStringEnumConverter`. `HiddenForMonad` calls `expression.Compile()`, which falls back to the interpreter. MVC itself doesn't support AOT.
  - **Common:** `F.Format` finds named placeholders with `typeof(T).GetProperty`, so a trimmed property quietly formats as empty. `F.GetGenericTypeArguments` calls `GetInterfaces()` without annotations.
  - **Id.Dapper:** Dapper emits IL at runtime. Apps would need Dapper.AOT.

  The cheapest step is to set `IsAotCompatible` on the projects with no warnings (Common needs its two helpers annotated first), and mark the JSON and MVC entry points `[RequiresDynamicCode]` and `[RequiresUnreferencedCode]`. Proper AOT JSON support would mean converters registered for each type instead of the factories.

## Never checked

- The cache under load.
- MVC binding with `[ApiController]`. It was checked in a scratch app (a bad value gives a 400), but there is no test for it in the repo.
- `Html.TextBoxForMaybe` and `Html.CheckBoxForMaybe` rendered in a real view. Their tests check the arguments passed to MVC's helpers.
- The shared workflows in `bfren/dotnet` (`prepare.yml`, `test.yml`, `publish.yml` and `notify.yml`).
- The vendored JavaScript under `apps/AppMvc/wwwroot`.
- A native AOT publish of an app that uses Wrap. Only the analyzers have been run (see the AOT item above).
- Binary compatibility with the 2.0.0 betas, which only matters if anyone ships against them.

## Decisions

Each of these was looked at and kept on purpose. Change one only for a new reason.

### API shape

- **`x.Wrap()` returns a `Monad<T>`**, not a `Maybe<T>` or `Result<T>` like `M.Wrap` and `R.Wrap`. It converts implicitly to both, and projects that use Wrap rely on that (#146).
- **Every sync/async mix of the callbacks stays** in the `…Async` families. The rule and its exceptions are in CLAUDE.md (#147).
- **`Failure` stays a `readonly record struct`.** A record class would save one 40-byte copy but allocate a new object on every `WithMessage` or `WithContext` call, and make `default(Failure)` `null`.
- **`default(Result<T>)` is a `Failure`** with the message `Uninitialised Failure`. **`default(Either<TLeft, TRight>)` is `Left(default)`**, matching `default(Maybe<T>)` being `None`.
- **`Maybe<T>` has `GetEnumerator`**, so you can `foreach` over it. `Result<T>` and `Either` don't, except through `Unsafe()`.
- **`IEither` and `Unsafe` stay**, with `TryGetLeft` and `TryGetRight` in place of the old `IEither.Match`.
- **`Audit` ignores exceptions thrown by its callbacks**, so auditing never changes the result. Its docs say so.
- **`AssertMessage` doesn't check args when none are given**, so a test can check the message alone. Use `Assert.Empty(failure.Args)` to check there are none.
- **`GetSingle` has only the fluent form**, `result.GetSingle(x => x.Value<int>())`. It infers the list type, and checks at compile time that the list holds the item type. The explicit form, `GetSingle<List<int>, int>()`, is internal: it does the work behind the fluent one.
- **`R.Ok()` returns `Result<bool>`** holding `true`, so `Result<bool>` means either a yes/no answer or "it worked". A `Unit` type would add a type and break every caller.
- **`IMonad<T>.Value`, `IWithException.Exception` and `IWithId<TId, TValue>.Id` keep their `init` accessors.** Generic code sets them through the interface: `F.Wrap` creates monads with `new TMonad { Value = … }`, and a data layer can create entities with `new T { Id = … }`.
- **Callback parameters are named for the case they handle**: `fNone`, `fSome`, `fFail`, `fOk`, `fLeft` and `fRight`, with `fValue` for a fallback value. Sync and async forms of a method use the same names.
- **`Either` stays a plain two-case union in 2.x**, to `switch` over. It has `Match`/`MatchAsync`, `Unwrap`, `Unsafe`, `TryGetValue` and `AsTask`, and no `Bind`, `Map`, `IfLeft`/`IfRight`, `Filter`, `Audit`, LINQ or `OrElse`. A chaining API that treats `Right` as success, as `Unwrap` does, is a possible 3.0 feature. If it is added, it uses Result's method names.
- **Names for FP consistency** (30 November 2026). Method names should mean what they mean in Rust, F#, Haskell, Scala and LanguageExt, so people coming from those don't guess wrong. Where those differ, Rust's name wins if it fits C# and Wrap's own words (`Failure`, `Some`, `None`, `Ok`). A method that only joins two others is dropped in favour of the chain, unless its name says more than its steps (`Unwrap…`, `Inspect`, `OrElse`, `Audit`). Old names are marked `[Obsolete]` in 2.x, next to their replacements, and removed in 3.0.
  - Kept: `Map`, `Bind` (the C# FP name for Rust's `and_then`), `Filter`, `Match`, `OrElse`, LINQ, `ToMaybe`/`ToResult` (clearer than Rust's `ok()`/`ok_or()`), `…OrNone`, `GetValueOrNone`, `IsTrue`/`IsFalse`, `Then`, `Audit`, `Iterate` (F# `iter`), and `Unsafe().Unwrap()`, which throws as Rust's `unwrap()` does. On a list, `Map` and `Bind` work inside each item and keep the `None`s, because LINQ `Select` already works on the list itself (LanguageExt `MapT`).
  - `If` meant three things: a side effect (`IfSome`), a branch (`If`) and a filter (`MapIf`, which gives `None` when the test fails). The side effects become `Inspect` (Rust `inspect`), `InspectFailure` and `InspectNone`. `IfNone` especially had to go: in LanguageExt it means "the value or a fallback".
  - `Unwrap(fNone)` becomes `UnwrapOrElse`, because a Rust user expects `Unwrap` to throw. `UnwrapOr(value)` is added for a plain fallback.
  - `FilterMap` means Rust's `filter_map` (F# `choose`, Haskell `mapMaybe`, Elm `List.filterMap`), not a test followed by a map.
  - On Result, `Filter(fTest).Map(f)` fails with the same message as `MapIf` ("Test returned false."). Only the context changes, from `MapIf` to `Filter`.
- **New method names** (30 November 2026) follow the same rule.
  - Rust names: `Collect`, `Partition`, `Transpose`, `IsSomeAnd`, `IsOkAnd`, `FilterMap`, `UnwrapOr`, `UnwrapOrElse`, `Inspect`.
  - `Values`, not `Flatten`, which would read like `SelectMany`. `Failures` pairs with it.
  - `MapFailure` and `InspectFailure`, not `MapErr` and `InspectErr`: Wrap's word for it is `Failure`, never `Err`.
  - No `Traverse`: `xs.Select(f).Collect()` does it. No `Choose`: it is `FilterMap`.
  - No `TryFold`: `Try` already means "catch exceptions" (`R.Try`), and in .NET it usually means the bool-and-`out` pattern. `Aggregate(R.Wrap(seed), (acc, x) => acc.Bind(a => f(a, x)))` does the same, though it reads the whole list.
  - No `Zip` (LINQ covers it) and no `Flatten` (`Bind(x => x)` does it).
- **`ToMaybe` can only replace the failure on a `Task<Result<T>>`**: there is no `ToMaybe(Func<Failure, Maybe<T>>)` or `ToMaybeAsync(Func<Failure, Task<Maybe<T>>>)` on a plain `Result<T>`. A `T` converts to `Maybe<T>`, so on a `Result<string>` a logging lambda that returns a string, such as `f => Log(f)` or `async f => await LogAsync(f)`, would pick a replacing overload and return `Some` instead of `None`. `ToMaybe_Tests` and `ToMaybeAsync_Tests` hold this.

### Culture and formatting

- **`F.DefaultCulture` is one setting for the whole process**, en-GB by default. Wrap is a library, so the app sets it once at startup. Everything formats and parses with it (rule in CLAUDE.md).
- **`F.Format` looks up named placeholders on the static type `T`**, not the runtime type, so `F.Format("{Name}", (object)user)` leaves `{Name}` in the text. Nothing in Wrap calls it that way.
- **`F.Format` prints an array argument as its type name**, as `string.Format` does. Pass `string.Join(", ", names)` to show the values.
- **`F.Format` never throws.** Invalid input, including an invalid format such as `{0:Q}`, returns the format string unchanged.

### JSON

- **`None` is written as JSON `null`**, by Wrap's own converter, which takes priority over the built-in union handling (that would write `{}`). With `WhenWritingNull` a `None` is still written, because `Maybe<T>` is a struct. Use `WhenWritingDefault`, which skips `None` and still writes `Some(0)`.
- **In a nested `Maybe<Maybe<T>>`, `Some(None)` is written as `null`**, so it reads back as `None`.
- **A `Maybe<T>` can't be a dictionary key.** Typed IDs can.
- **The converters detect empty input by matching English exception text.** No clean fix was found: a reader passed in directly starts at `JsonTokenType.None` even when it holds valid JSON.

### MVC

- **A missing or empty `Maybe<T>` value binds as `None`, and a value that doesn't parse fails binding** (a 400 with `[ApiController]`). The attempted value for `None` is empty, so a form shown again leaves the field blank.
- **`Html.CheckBoxForMaybe` never gives `None`.** A checkbox always posts a value, so it binds as `Some(true)` or `Some(false)`. Use a select or radio buttons to keep `None`.

### Cache

- **`WrapCache` has no locking.** Calls for a missing key that arrive together each run their value factory, and the last value stored wins. A `shortcut:` comment in `WrapCache.cs` says when to add per-key de-duplication.
- **Options you pass must set `Size`.** Calls without options use `Size = 1`, which `MemoryCache` ignores when there is no size limit (#129).
- **Entries have no default expiry**, the same as `IMemoryCache` used directly, so with no size limit every key stays until it is removed. The `IWrapCache` docs say so. A default expiry was not added, because it would change behaviour (#157).
- **The sync and async `GetOrCreate` bodies stay as near-copies.** Merging them would mean blocking on async code.

### Dapper

- **A database value that is a number but doesn't fit the ID type throws `OverflowException`**, whether it is a number type or text such as `"3000000000"`. A whole number stored as text (`"42.0"`, `"1,000"`) is read as that number. Text that isn't a number gives the default ID, as `Parse_Tests` expects.
- **A 16-byte array is read as a Guid in `Guid.ToByteArray()` order.** Bytes in RFC 4122 order (MySQL `UUID_TO_BIN`, Oracle `SYS_GUID`) read back as a different Guid. A `shortcut:` comment in `GuidIdTypeHandler.cs` records this.

### Release and CI

- **Wrap 2.x targets .NET 11 only.** 1.x lives on the `v1` branch and gets fixes only. Targeting .NET 10 as well was tried and not merged (see CLAUDE.md).
- **`main`'s CHANGELOG lists every release, 1.x included.** The `v1` branch has its own CHANGELOG, updated in the same pull request as each fix. After each 1.x release, copy its entry to `main` in a separate commit, in version order (so 1.4.1 sits below 2.0.0), with its compare link. Nothing reads the CHANGELOG automatically, so it is kept for readers only (#160).
- **Allocation regressions are checked by the `Allocations` workflow**, not unit tests, because CI tests a Debug build, which boxes values that a Release build doesn't. The limits are in `apps/Benchmarks/allocations.json`.
- **The build is the only style gate**, so the shared workflow runs with `style: false` (see CLAUDE.md).
- **The packed packages are tested by the `Package smoke test` workflow**, which runs `apps/PackageSmoke/run.sh`: it packs every package, installs them in an xunit v3 project with its own package cache, and runs one check per feature. It also compiles a copy of every example in `docs/` (`DocsExamples.cs`), and runs the testing page's examples. The copy is kept by hand: pulling the examples out of the Markdown would mean writing every example to compile on its own. The project is listed in the solution as files, not a project, because it only restores from the packages the script packs. It covers what the unit tests can't: packaging mistakes, and APIs that only work through `InternalsVisibleTo`.
