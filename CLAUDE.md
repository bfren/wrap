# Wrap - Development Guidelines for Claude Code

## Project Overview

**Wrap** is a functional monad library for .NET that brings together several mature projects:

- **Result<T>** - for handling success/failure outcomes
- **Maybe<T>** - for handling null/empty values (Some/None)
- **Id<T>** - strong type IDs (int, uint, long, ulong, Guid)
- **Caching** - distributed caching support
- **Common** - shared utilities

Published on [NuGet](https://www.nuget.org/packages/wrap/).

Work still to do is in GitHub issues, grouped by milestone (`2.x`, `3.0`). The design decisions to keep, and what has never been checked, are in `docs/decisions.md`. Read it before reopening a decision. Keep each entry to a line or two, and when an issue settles a decision, add it there.

## Shared rules

The shared bfren .NET rules (build and test, EditorConfig, style checking, layout, culture, tests) come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Wrap. The solution is `Wrap.slnx`.

## Supported .NET Versions

Wrap 2.x and later target **.NET 11 only** (`net11.0`), because it is built on C# 15 union types. `global.json` pins the .NET 11 SDK.

Wrap 1.x (.NET 8, 9, 10 and 11) lives on a maintenance branch and gets fixes only.

Targeting `net10.0` as well was tried and not merged: it works with PolySharp, but consumers need the .NET 11 SDK and C# 15 on .NET 10, which Microsoft doesn't support, and .NET 10 and 11 both reach end of support in November 2028. Point .NET 10 users to Wrap 1.x.

## Code Style & Quality

### File header

Every C# file in `src` and `apps` starts with `// Wrap: Functional Monads for .NET` / `// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019`.

### Culture

`F.DefaultCulture` is Wrap's own, so use it everywhere in Wrap. HTML input values must read back the way the model binders and `M.Parse*` read them. The `[Failure]` generator is the exception: it runs in the compiler, where `F` doesn't exist.

### XML Doc Comments

Use the `xml-docs` skill. In Wrap also:

- Some behaviour of the union types is intended, not a bug. Document it, don't report it:
  - `HasValue` is always `true`, so the compiler knows the union is never null (`default` is `None`).
  - `Value` boxes the current case and is used by reflection and serialisers.
  - `TryGetValue(out Some<T>)` fills `some` with `Some(default)` and returns `false` when the Maybe is `None`.
  - A `Some<T>` holding `null` becomes `None` when converted to `Maybe<T>`.

  The compiler calls `HasValue`, `Value` and `TryGetValue` for `is` patterns and `switch`, so say so in their docs.
- `<returns>` covers every outcome. For example, `!=` is also true when the Maybe is `None`, not only when the values differ.
- A `switch` over a union is checked for exhaustiveness, so `Match` is shorthand rather than a safety net. Don't write remarks that say otherwise.
- Write "Some value type." for a `T` that is a Maybe's value. Name the cases `Some{T}`, `None`, `Ok{T}` and `Failure`, never `NoneImpl`/`FailureImpl`, which no longer exist.
- Inside `static partial class M`, a bare `None` resolves to the `M.None` property. To mean the type, write `Wrap.None`. `dotnet format` simplifies `global::Wrap.None` to that, and `M.Wrap` doesn't interfere in a cref. In `bin/Debug/net11.0/Wrap.<Project>.xml`, `grep -oE 'cref="[^"]*None[^"]*"'` should show `T:Wrap.None`, not `P:Wrap.M.None`, wherever you meant the type.
- Do **not** apply IDE0004 (redundant cast) anywhere near `Maybe`/`Result`. A cast such as `(Maybe<T>)M.None` passed to an `object` parameter changes what gets boxed, so prefer `default(Maybe<T>)` there.

## Project Structure

```
/src/
  ├── All/                 # Convenience package importing all types
  ├── All.Mvc/             # MVC integration
  ├── All.Testing/         # Testing utilities
  ├── Caching/             # Distributed caching support
  ├── Common/              # Shared utilities
  ├── Id/                  # Strong type IDs
  ├── Id.Dapper/           # Dapper ORM integration for IDs
  ├── Id.Testing/          # ID testing utilities
  ├── Maybe/               # Maybe<T> monad (Some/None)
  ├── Maybe.Testing/       # Maybe testing utilities
  ├── Result/              # Result<T> monad (Ok/Failure)
  └── Result.Testing/      # Result testing utilities

/tests/
  ├── Tests.All/
  ├── Tests.All.Mvc/
  ├── Tests.Caching/
  ├── Tests.Common/
  ├── Tests.Common.Invariant/   # runs with InvariantGlobalization
  ├── Tests.Id/
  ├── Tests.Id.Dapper/
  ├── Tests.Maybe/
  └── Tests.Result/
```

## Key Implementation Notes

### Functional Programming Patterns

- **Railway-Oriented Programming**: LINQ extensions and method chaining for error handling
- **Async Support**: Full async/await support throughout
- **Monad Composition**: All types support monadic composition patterns

### Async Overloads
Every `…Async` extension has one overload for each sync/async mix of its callbacks, on both receivers:

- On `Maybe<T>` or `Result<T>`, every mix except all-sync, which is the non-async method. With n callbacks that is 2ⁿ − 1 overloads.
- On `Task<…>`, every mix including all-sync, which is 2ⁿ overloads.

Fewer allocations beat neater syntax. An `…Async` form on a `Task<…>` receiver awaits it directly: `async … => (await @this).X(…)`, or `await (await @this).XAsync(…)`. Never pass a lambda to a helper that awaits for you (Wrap had one, `Then`, and removed it): a lambda that captures a callback or argument allocates a closure on every call, and one that captures nothing saves nothing. A list form whose sync method is lazy returns a finished list, `[.. (await @this).X(…)]`, so nothing runs after the caller stops awaiting.

A callback is sync as `Action<…>`/`Func<…, TReturn>` and async as `Func<…, Task>`/`Func<…, Task<TReturn>>`, and a predicate is `Func<T, bool>` or `Func<T, Task<bool>>`. Order overloads by receiver (value, then `Task<…>`), then count through the callbacks from all-sync to all-async with the last callback changing fastest. The `Match` extensions are the public API: the static `M.Match` and `R.Match` functions behind them are internal.

Exceptions:

- `Audit`/`AuditAsync` have no mixed forms, because their callbacks are nullable and a mix would make `null` arguments ambiguous.

### Testing

- Each sub-project has corresponding test project
- Use of Testing utilities (Maybe.Testing, Result.Testing, Id.Testing) for creating test values
- Tests run on .NET 11 via GitHub Actions

## Guidelines for Changes

### When Adding Features

1. Add to appropriate sub-project (Maybe, Result, Id, Caching, Common)
2. Add corresponding test project updates
3. Build with `-warnaserror` and fix every warning
4. Ensure all tests pass
5. Update related Testing projects if public APIs change
6. For a new public feature, add one check to `apps/PackageSmoke/SmokeTests.cs` and run `apps/PackageSmoke/run.sh`, which tests the packed packages from outside the repo
7. Update the page in `docs/` that covers it, keeping it short: the XML docs hold the detail. Copy any new or changed example into `apps/PackageSmoke/DocsExamples.cs`, so the smoke test compiles it. Link between docs pages with relative links. Only `README.md` and the release notes use full links, because they are shown on NuGet and GitHub releases

### When Fixing Bugs

1. Add a test case that reproduces the bug first
2. Fix the bug in the implementation
3. Verify the test passes
4. Run full test suite to check for regressions

### When Updating Dependencies

- Changes to Directory.Packages.props affect all projects
- Verify all tests pass after dependency updates

## License

MIT - Copyright (c) 2019-2026 bfren (unless otherwise stated)
