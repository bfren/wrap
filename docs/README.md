# Wrap documentation

Wrap gives C# three types that make missing values and failures part of the type, so you handle them instead of forgetting them:

- **`Maybe<T>`**: a value or nothing. It is `Some<T>` or `None`. Use it instead of `null`.
- **`Result<T>`**: a value or a reason it failed. It is `Ok<T>` or `Failure`. Use it instead of throwing.
- **Typed IDs**: `UserId` instead of `int`, so you can't pass an order ID where a user ID belongs.

## Pages

1. [Getting started](getting-started.md): install, `using`s and a first example.
2. [Maybe and Result](maybe-and-result.md): creating values, reading them, and what a `Failure` holds.
3. [Chaining](chaining.md): `Map`, `Bind`, `Filter`, `Match`, LINQ and async.
4. [Typed IDs](ids.md): defining IDs, and using them with Dapper and JSON.
5. [JSON and caching](json-and-caching.md).
6. [Testing](testing.md): assertions for xunit v3.
7. [Cheat sheet](cheat-sheet.md): every method for `Maybe`, `Result` and typed IDs, each with an example.

Moving from Wrap 1.x? Follow the [guide from the 2.0.0 release](https://github.com/bfren/wrap/blob/v2.0.0/docs/migration-v2.md) first, then the one for 3.0. From 2.x to 3.0? See [Moving from Wrap 2.x to 3.0](migration-v3.md). Every change is in the [CHANGELOG](../CHANGELOG.md).

Each method also has documentation in your editor: hover over it.
