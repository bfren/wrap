# Plan: a Wrap.Obsolete package

Move every `[Obsolete]` member out of `Wrap` into a new `Wrap.Obsolete` package, so `Wrap` shows only the current API. Anyone who wants the old names adds one package. Steps 1–6 are done; step 7 (docs and the release note) is still to do.

## Release note

> To keep using names that Wrap 2.x has marked obsolete, add the `Wrap.Obsolete` package. A library built against an earlier 2.x release that calls an obsolete name must also be rebuilt, because the method has moved to another class and assembly: without a rebuild it throws `MissingMethodException` when the call runs, even with the package added.

Code that uses an obsolete name stops compiling on the next 2.x update until the package is added. That includes the six sites already running 2.x.

## What moves

| What | Where | How |
|---|---|---|
| `If`, `MapIf`, `BindIf`, `MatchIf`, `IfSome`/`IfOk`, `IfNone`/`IfFailed`, `Unsafe()` (Maybe and Result) | 14 files in `src/All/Extensions/Maybe` and `Result` | Whole files: every public member in them is obsolete |
| List `Filter`, `FilterMap`, `FilterBind` | 3 files in `src/All/Extensions/Enumerable` | Whole files |
| `UnwrapAsync` with a fallback | `MaybeExtensions.Unwrap.cs`, `ResultExtensions.Unwrap.cs` | Split: the no-argument `UnwrapAsync()` stays in `Wrap` |
| `Maybe.Unwrap(Func<T>)`, `Result.Unwrap(Func<Failure, T>)`, `Result.Unwrap(Action<Failure>, Func<T>)` | Members in `src/Maybe/Maybe.Value.cs` and `src/Result/Result.Value.cs` | Become extension methods in `ObsoleteValueExtensions`, in namespace `Wrap` so calls need no new `using`. Calls still compile: the current `Unwrap()` takes no arguments, so C# falls through to the extension |

Every moved member keeps `[Obsolete]` and its message, so code using the package still gets a warning that names the replacement.

## Decisions to make

- **Class names.** Use `ObsoleteMaybeExtensions`, `ObsoleteResultExtensions` and `ObsoleteEnumerableExtensions` in the `Wrap.Extensions` namespace. Two assemblies both defining `Wrap.Extensions.MaybeExtensions` would make an explicit `MaybeExtensions.X(…)` call ambiguous. Calls like `maybe.MapIf(…)` work whatever the class is called.
- **Internal calls.** `ResultExtensions.If` calls `PassFailure()`, which is internal to the Result assembly. Either give `Wrap.Obsolete` `InternalsVisibleTo` access, or rewrite `If`. A rewrite on `Bind` would add a closure, which the `If` benchmarks would catch. `R.DefaultExceptionHandler`, used by `MapIf`, is public. A build may show other internal calls.

## Packaging

- **Validation.** Package validation runs on local Release packs (through `LocalPackPath` in `src/Directory.Build.props`), against a 2.0.0 baseline for every packable project.
  - `Wrap` needs an API compat suppression file, written with `-p:ApiCompatGenerateSuppressionFile=true`. Without it, `dotnet pack`, and so `apps/PackageSmoke/run.sh`, fails.
  - `Wrap.Obsolete` has no 2.0.0 to compare with, so validation needs switching off for that project.
- **Metadata.** `src/Directory.Build.props` gives packages a generic description, so the project should set its own `<Description>`, as `Caching.csproj` does.
- **Smoke test.** `run.sh` packs the whole solution, so the new package is built automatically. It still needs an entry in `apps/PackageSmoke/Directory.Packages.props`, a reference in `PackageSmoke.csproj`, and a smoke check that an obsolete call compiles through the package.
- **Publishing.** The publish workflow packs through a shared workflow (`bfren/dotnet`) that hasn't been checked. Confirm it picks up a new project in the solution.

## Tests and other callers

- **Tests.** About 54 test files move to a new `tests/Tests.Obsolete` project: 52 in `Tests.All` (`EnumerableExtensions`, `MaybeExtensions`, `ResultExtensions` and `UnsafeExtensions`), plus the obsolete classes nested inside the `Unwrap_Tests` files in `Tests.Maybe` and `Tests.Result`. They keep their `CS0618` pragmas, because the moved methods keep `[Obsolete]`.
- **Benchmarks.** `AppBenchmarkv2` calls `If`, `MapIf`, `MatchIf`, `Filter`, `FilterMap` and `Unsafe()`, so it needs a project reference to `Wrap.Obsolete`.
- **Everything else.** Nothing else in `src` should call the obsolete methods, but only a build will confirm it.

## Steps

1. Create `src/Obsolete` (package `Wrap.Obsolete`, referencing `All`), with its own description and validation off.
2. Move the 17 whole files, split the 2 `Unwrap` files, and turn the 3 struct members into extensions. Rename the classes.
3. Sort out the internal calls the build reports.
4. Create `tests/Tests.Obsolete` and move the obsolete tests into it.
5. Reference the new project from `AppBenchmarkv2`, and add the package to the smoke test.
6. Build with `-warnaserror`, run all tests, write the suppression file, run `run.sh`, and run the Allocations check.
7. Update `docs/migration-v2.md`, `docs/decisions.md` and #182, and add the release note.
