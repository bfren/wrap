# Getting started

## Install

Wrap 2 and later need .NET 11. Add the `Wrap` package, which has everything except the integrations:

```bash
dotnet add package Wrap
```

Add `Wrap.Mvc`, `Wrap.Caching`, `Wrap.Id.Dapper` or `Wrap.Testing` when you need them.

## Usings

```csharp
using Wrap;            // the types, and the M, R and E functions
using Wrap.Extensions; // Map, Bind, Match and the other methods
using Wrap.Linq;       // only for LINQ query syntax (from … select …)
```

## A first example

```csharp
static Maybe<User> FindUser(int id) =>
    id == 1 ? new User("Ann") : M.None;

static Result<User> GetUser(int id) =>
    FindUser(id).ToResult(() => R.Fail("User {Id} was not found", id));

var greeting = GetUser(1)
    .Map(user => $"Hello, {user.Name}!")
    .UnwrapOrElse(failure => failure.Message);
```

- A `User` converts to `Maybe<User>` on its own, and `M.None` converts to any `Maybe<T>`.
- `ToResult` turns `None` into a failure, and `ToMaybe()` turns a failure into `None`.
- `Map` runs only when there is a value. A failure passes straight through.
- `UnwrapOrElse` gives you a plain value, and asks what to use instead of a failure.

## Set the culture once

Wrap formats and parses text that people read or type with `F.DisplayCulture`, never the server's culture, so output is the same on every machine. Unless you change it, it is Wrap's own fixed en-GB culture, which needs no culture data from the operating system and so also works with `InvariantGlobalization`. Set it once at startup:

```csharp
F.DisplayCulture = CultureInfo.GetCultureInfo("en-US");
```

In a web app, set ASP.NET Core's culture to match, so MVC's own fields read and write dates and numbers as Wrap's do:

```csharp
CultureInfo.DefaultThreadCurrentCulture = F.DisplayCulture;
```

This also changes any text your own code formats without naming a culture, such as a date in a CSV export. Request localization, if you use it, overrides it.

Values a machine reads back, such as typed IDs, database text and route or query values, always use the invariant culture, whatever you set here.

Next: [Maybe and Result](maybe-and-result.md).
