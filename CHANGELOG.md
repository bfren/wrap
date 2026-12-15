# Changelog

All notable changes to Wrap 1.x are listed here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

This is the changelog for the `v1` maintenance branch, which targets .NET 8, 9, 10 and 11 and gets fixes only. Wrap 2.x and later are listed in the [changelog on `main`](https://github.com/bfren/wrap/blob/main/CHANGELOG.md). Entries up to 1.4.0 come from the GitHub release notes.

## [Unreleased]

### Fixed

These fixes are back-ported from 3.0.0.

- `HiddenForMonad` names the input correctly in a template with a field prefix. It added the prefix twice, such as `Address.Address.Id`, so the posted value was lost without an error.
- `SetValueAsync` on `IWrapCache` throws `ArgumentNullException` if the value factory returns `null`, as `SetValue` does for a `null` value, and keeps any existing entry. It used to store the `null`.

## [1.4.3] - 2026-12-13

### Fixed

These fixes are back-ported from 3.0.0.

- `F.Format` no longer throws for a named placeholder that matches two properties differing only by case (it uses the exact match), an indexer such as `{Item}` on a list (it stays in the text), or a property getter that throws (the format string is returned unchanged).
- Wrap no longer throws `TypeInitializationException` on first use in an app that runs with `InvariantGlobalization`, as apps from the .NET AOT templates do. When the operating system's en-GB can't be loaded, `F.DefaultCulture` falls back to the invariant culture with British date, currency and percent formats.

## [1.4.2] - 2026-12-09

### Changed

- Updated packages: `Microsoft.Extensions.*` 10.0.16 for .NET 8 and 9 and 11.0.1 for .NET 10 and later, and `Rnd` 11.0.2 in `Wrap.Id.Testing`.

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

[Unreleased]: https://github.com/bfren/wrap/compare/v1.4.3...v1
[1.4.3]: https://github.com/bfren/wrap/compare/v1.4.2...v1.4.3
[1.4.2]: https://github.com/bfren/wrap/compare/v1.4.1...v1.4.2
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
