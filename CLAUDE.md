# Wrap - Development Guidelines for Claude Code

## Project Overview

**Wrap** is a functional monad library for .NET (`Maybe<T>`, `Result<T>`, typed IDs, caching), published on [NuGet](https://www.nuget.org/packages/wrap/).

Work still to do is in GitHub issues, grouped by milestone. The design decisions to keep, and what has never been checked, are in `docs/decisions.md`. Read it before reopening a decision. When an issue settles a decision, add an entry there: the outcome, one sentence of why and the issue or PR link, which holds the rest of the reasoning.

## Shared rules

The shared bfren .NET rules come from the `dotnet` plugin in [bfren/dotnet](https://github.com/bfren/dotnet), turned on in `.claude/settings.json`. This file adds only what is specific to Wrap.

## Supported .NET Versions

Wrap 2.x and later target **.NET 11 only** (`net11.0`), because it is built on C# 15 union types. `global.json` pins the .NET 11 SDK. Wrap 1.x (.NET 8, 9, 10 and 11) lives on the `v1` branch and gets fixes only: point .NET 10 users to it. Why `net10.0` isn't targeted as well is in `docs/decisions.md`.

## Code Style & Quality

### Culture

`F.DisplayCulture` is for text people read or type: `F.Format`, monad `ToString()`, `M.Parse*`, the MVC HTML helpers and form values in the model binders. Values a machine reads back use `CultureInfo.InvariantCulture`: typed IDs, Id.Dapper reading database text, and route and query values, which the binders read with the culture ASP.NET Core gives each value (#232). HTML input values must read back the way the model binders read them. The `[Failure]` generator is the exception: it runs in the compiler, where `F` doesn't exist.

Assume apps set `CurrentCulture` to match `F.DisplayCulture`, as `docs/getting-started.md` recommends. A problem that only occurs when they don't match is not a finding. Nor is a placeholder form that `F.Format` documents as unsupported, such as alignment.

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

## Async Overloads

Every `…Async` extension has one overload for each sync/async mix of its callbacks: on `Maybe<T>` or `Result<T>` every mix except all-sync, which is the non-async method (2ⁿ − 1 for n callbacks), and on `Task<…>` every mix including all-sync (2ⁿ). `Audit`/`AuditAsync` have no mixed forms, because their callbacks are nullable and a mix would make `null` arguments ambiguous.

Fewer allocations beat neater syntax (#254):

- On a `Task<…>` receiver, await it directly: `async … => (await @this).X(…)`, or `await (await @this).XAsync(…)`. Never pass a lambda to a helper that awaits for you: it allocates a closure on every call.
- A list form whose sync method is lazy returns a finished list, `[.. (await @this).X(…)]`.
- On a `Maybe<T>` or `Result<T>` receiver, a form whose only `await` would be a callback's task is not `async`: it returns that task, or `Task.FromResult(…)`, `Task.CompletedTask` or `M.NoneAsTask<T>()` for the other case.

A callback is sync as `Action<…>`/`Func<…, TReturn>` and async as `Func<…, Task>`/`Func<…, Task<TReturn>>`, and a predicate is `Func<T, bool>` or `Func<T, Task<bool>>`. Order overloads by receiver (value, then `Task<…>`), then from all-sync to all-async with the last callback changing fastest. The `Match` extensions are the public API: the static `M.Match` and `R.Match` behind them are internal.

## When Adding Features

1. For a new public feature, add one check to `apps/PackageSmoke/SmokeTests.cs` and run `apps/PackageSmoke/run.sh`, which tests the packed packages from outside the repo. If it supports trimming and native AOT, add a call to `apps/AotSmoke/Program.cs` too and run `apps/AotSmoke/run.sh`, which publishes it with native AOT against the same packages. A new package marked `IsAotCompatible` also gets a `TrimmerRootAssembly` in `apps/AotSmoke/AotSmoke.csproj`.
2. Update the page in `docs/` that covers it, keeping it short: the XML docs hold the detail. Copy any new or changed example into `apps/PackageSmoke/DocsExamples.cs`, so the smoke test compiles it. Link between docs pages with relative links. Only `README.md` and the release notes use full links, because they are shown on NuGet and GitHub releases.
