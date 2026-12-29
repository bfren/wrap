# Decisions

Choices with no code to put a comment beside: what was left out or removed, and what holds across the whole project. Each was made on purpose: change one only for a new reason. An entry gives the outcome and a sentence of why, and the linked issue or pull request has the rest. The reason for specific code is in a comment beside it, with its issue number, so `git grep '#176'` finds every comment about an issue.

Earlier plans are in the git history at [`06396aa`](https://github.com/bfren/wrap/tree/06396aaa58534d937fbe6eebcbaf78bd7006cd1f/docs): the move to union types (`union-types-analysis.md`), the bug audits (`audit-plan.md`, and #157), the API review (`api-review.md`, #146 and #147) and the style checks (`style-checks-plan.md`).

## API shape

- **`IEither` and `Unsafe` were removed in 3.0**: `Unwrap()`, `Expect()` and iteration are on `Maybe` and `Result` themselves, as in Rust, and `UnwrapSingle` has no replacement, as Rust has none (#183).
- **Wrap throws only where you ask it to**: `Unwrap` and `Expect`. Exceptions from your callbacks (#123, #176):
  - **are caught where your code returns a plain value** (`Map`, and the projection in `Select` and `SelectMany`, on `Result`), through `R.Try`, so `Map(f)` differs from `Bind(x => R.Wrap(f(x)))`. Stopping would be a silent runtime break.
  - **are ignored by `Audit` and `Inspect`**, so watching a value never changes the result.
  - **are let through everywhere else**: a callback that returns a `Result`, `Maybe` or `Failure` reports failure through what it returns, and catching would hide the original failure.
- **Internal code uses `switch` over the union, not `M.Match` or `R.Match`**: a `switch` is a type check and a branch, where `Match` calls through delegates the JIT can't inline (#176).
- **Callback parameters are named for the case they handle** (`fNone`, `fSome`, `fFail`, `fOk`, `fValue` for a fallback value), the same in sync and async forms (#147).
- **`Either` was removed in 3.0**: C# union types cover what it was for, and a chaining API that treated `Right` as success would only have copied `Result` (#183).
- **Wrap doesn't log.** `logger.Log(failure)` and `logger.TryLog(failure)` are extensions an app calls on its own `ILogger`, so there is nothing to set up globally (#239, #241).
- **No `Validation` type**: run rules that each return the same `Result<T>` and call `Failures()` or `Partition()`, rather than double the API for the rarer case (#181).
- **No `Flatten()`, `Zip` or `ValueTask` forms**: `Bind(x => x)` and LINQ query syntax already do the first two, and `ValueTask` overloads would be ambiguous for `async` lambdas (#274).
- **`Collect` and `Partition` return `IEnumerable<T>`, though the lists they return are finished**: `Result<T>` and `Maybe<T>` are structs and can't be covariant, so a `Result<IReadOnlyList<T>>` would not convert to the `Result<IEnumerable<T>>` that most signatures use (#357).
- **`Wrap()` has no form for a list**: one that wrapped each item made the result depend on whether a variable was declared as `IEnumerable<T>` or `List<T>`, and dropped `null` items with no sign. `list.Select(x => x.Wrap())` says what it does (#352).
- **`ToMaybeAsync` and `ToResultAsync` have no form for a task of a typed ID, or of a list of `Monad<T>`**: C# can't infer the value type from a `Task<UserId>`, and `WrapAsync` never returns a task of a list of monads. `(await task).ToMaybe()` works for both (#354).
- **Async callbacks take no `CancellationToken`**: it would double every `…Async` family. Capture the token in the lambda (#274).
- **Only `M.Wrap` and the implicit conversions turn a nullable value into a `Maybe` of the non-null type.** Every other method keeps the `T` it is given, so `Map(x => x.Nick)` on a `string?` gives a `Maybe<string?>`. Some could drop the `?`, but `MapAsync`, `GetValueOrNone` and others can't without warnings for callers that have no nulls, so you would have to remember which (#332).
- **A `Maybe<string>` assigned to a `Maybe<object>` is wrapped as a value**, giving `Some(Maybe<string>)`, and `Result` does the same: C# can't declare an operator for every other `T`, so it would need a type check on every conversion. `maybe.Map(x => (object)x)` does what you want (#375).

## API names

#176 has the full tables.

- **A name means what it means in Rust, F#, Haskell, Scala and LanguageExt**, so people coming from those don't guess wrong. Where those differ, Rust's name wins if it fits C# and Wrap's own words (`Failure`, `Some`, `None`, `Ok`) (#176).
- **A method that only joins two others is dropped** in favour of the chain (`Filter(fTest).Map(f)`, not `MapIf`), unless its name says more than its steps (`UnwrapOr`, `Inspect`, `OrElse`, `Audit`) (#176).
- **`Maybe` has no `Filter(fTest, fFail)`**: it would only join `ToResult(…)` and `Result`'s `Filter(fTest, fFail)` (#264).
- **A list method that replaces a LINQ method keeps LINQ's name, with `OrNone`**, and LINQ's meaning (`MaxByOrNone` takes a key): .NET users look for the LINQ name. Rust's name is used where LINQ has none (#248).
- **No `TryFold`**: `Try` already means "catch exceptions" (`R.Try`), and in .NET the bool-and-`out` pattern (#176).

## Culture and formatting

- **No `Format` extension methods on `CultureInfo`**: Wrap can't use them in place of `Convert.ToString`, as lists, a `null` from `ToString()` and exceptions come out differently, and each call allocates about 128 B more (#309).
- **`F.Format` doesn't pass numbered messages to `string.Format`**: it did until 3.0, to be faster, but that made a second reader with its own idea of what a placeholder is, which is how a value ended up in the wrong place. `TemplateReader` now reads every message, in about the same time, though a numbered message with three values allocates about 200 B more (#365).

## ASP.NET Core

- **`Wrap.Mvc` was removed in 3.0**: MVC binds typed IDs itself, and the rest of the package took more fixes than it was worth, as a binding mistake often gives a wrong value with no error. It stays in 1.x (#318).
- **`Maybe<T>` doesn't implement `IParsable`**: under AOT it could only parse a fixed list of types, and Minimal APIs already bind `int?`, which `M.Wrap` turns into a `Maybe` (#186).

## Release and CI

- **Wrap 2.x and later target .NET 11 only**, because they are built on C# 15 union types. 1.x lives on the `v1` branch and gets fixes only. Also targeting `net10.0` worked with PolySharp but was not merged: consumers would need the .NET 11 SDK and C# 15 on .NET 10, which Microsoft doesn't support, and both reach end of support in November 2028. Point .NET 10 users to 1.x (#142).
- **2.x gets no more releases**: 3.0 replaces it, so the 3.0 guide says to upgrade and then fix the compiler errors, not to clear `[Obsolete]` warnings on a 2.1 first. The 1.x to 2.0 guide was removed rather than maintained: the READMEs link to the copy at the `v2.0.0` tag (#336).
- **`main`'s CHANGELOG lists every release, 1.x included.** After each 1.x release, copy its entry from the `v1` branch to `main` in a separate commit, in version order, with its compare link (#160).
- **No PublicApiAnalyzers**: package validation against the last release catches breaking changes, and additions are reviewed in the source diff (#180). Validation is off for 3.0, which breaks the 2.0.0 baseline on purpose, and comes back with a 3.0.0 baseline once 3.0.0 is on NuGet (#345).
