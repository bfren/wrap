# Typed IDs

A typed ID wraps a number or a `Guid`, so `GetOrder(userId)` doesn't compile.

```csharp
public sealed record class UserId : IntId<UserId>;
public sealed record class OrderId : GuidId<OrderId>;
```

The base types are `IntId`, `UIntId`, `LongId`, `ULongId` and `GuidId`.

```csharp
var userId = UserId.Wrap(42);
var raw = userId.Value;              // 42
```

`new UserId { Value = 42 }` and `42.WrapId<UserId>()` give the same ID. `WrapId` also works in generic code, where the ID type is a type parameter.

IDs are records, so two IDs with the same value are equal.

## ASP.NET Core

IDs implement `ISpanParsable`, so ASP.NET Core binds them from a route or query string with no setup, in Minimal APIs (native AOT included) and MVC:

```csharp
app.MapGet("/users/{id}", (UserId id) => id.Value);
```

- A value that doesn't parse gives a 400, or a ModelState error in an MVC controller without `[ApiController]`.
- Declare the parameter as `UserId?` to make it optional: a missing value binds as `null`.
- Values are read with the invariant culture, whatever culture ASP.NET Core passes in or the app sets in `F.DisplayCulture`.
- MVC binds IDs in forms too, including in models and lists. In a view, write the ID's value under the ID's own name: `@Html.Hidden("UserId", Model.UserId.Value)`. `HiddenFor(m => m.UserId)` writes `UserId { Value = 42 }`, which doesn't bind back.
- Only IDs bind this way. For a `Maybe<T>`, or [another `Monad`](#other-monad-types), bind the value it holds, such as `int?`, then call `M.Wrap` or the type's own `Wrap`.
- `UserId.Parse("42", null)` and `UserId.TryParse(input, null, out var id)` work anywhere else, and take a `string` or a `ReadOnlySpan<char>`.

## Dapper

Add `Wrap.Id.Dapper` and register a handler for each ID type once at startup:

```csharp
SqlMapper.AddTypeHandler(new IntIdTypeHandler<UserId>());
SqlMapper.AddTypeHandler(new GuidIdTypeHandler<OrderId>());
```

Then use IDs as parameters and in the types you read:

```csharp
var user = db.QuerySingle<User>("SELECT id AS Id, name AS Name FROM users WHERE id = @Id", new { Id = userId });
```

- A `null` ID is written as `DBNull`.
- With SQL Server, use `IntId` or `LongId`, not `UIntId` or `ULongId`: it has no unsigned integer types, so `SqlParameter` throws `ArgumentException`.
- A number that doesn't fit the ID type throws `OverflowException`, even when it is stored as text.
- Any other value that isn't an ID throws `FormatException`, such as the text `abc`, or bytes for a `GuidId` that aren't 16 long.
- Empty text, or text that is only spaces, reads as the default ID (`0` or `Guid.Empty`).
- A `GuidId` stored as 16 bytes is read in `Guid.ToByteArray()` order. Bytes in RFC 4122 order, such as MySQL's `UUID_TO_BIN` writes, read as a different ID with no error: return them as text from the query instead, for example with `BIN_TO_UUID`.

### Using with Dapper.AOT

[Dapper.AOT](https://aot.dapperlib.dev/) ignores `SqlMapper.AddTypeHandler`. Register the same handlers with attributes instead, alongside `[module: DapperAot]`:

```csharp
[module: TypeHandler(typeof(UserId), typeof(IntIdTypeHandler<UserId>))]
[module: TypeHandler(typeof(OrderId), typeof(GuidIdTypeHandler<OrderId>))]
```

- Use the non-generic `TypeHandler`: the generic `TypeHandler<TValue, THandler>` is obsolete and doesn't accept these handlers.
- A value that isn't an ID always throws `OverflowException` or `FormatException` directly. Plain Dapper wraps it in a `DataException` when the ID is a property or constructor parameter of the type you read, but not when you read the ID itself, as in `QuerySingle<UserId>`.

## JSON

With the Wrap converters (see [JSON](json-and-caching.md#json)), an ID is written as its value, `42`, and can be a dictionary key.

## Other Monad types

An ID is a `Monad`: a record that holds one value, which can't be `null`. To give any other value its own type, inherit from `Monad` with your type and the type it holds:

```csharp
public sealed record class Postcode : Monad<Postcode, string>;
```

```csharp
var postcode = Postcode.Wrap("AB1 2CD");
var text = postcode.Value;           // "AB1 2CD"
```

Two with the same value are equal, and the Wrap converters write one to JSON as its value. Binding from a route, query string or form, and the Dapper handlers, work only for typed IDs.

Next: [JSON and caching](json-and-caching.md).
