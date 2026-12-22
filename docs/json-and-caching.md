# JSON and caching

## JSON

`Maybe<T>` and `Result<T>` need no setup. For typed IDs and [other `Monad` types](ids.md#other-monad-types), add the Wrap converters to your `System.Text.Json` options:

```csharp
var options = new JsonSerializerOptions();
options.Converters.AddWrapConverters();
```

In ASP.NET Core:

```csharp
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.AddWrapConverters());
```

| Value | JSON |
|---|---|
| `Some(42)` | `42` |
| `None` | `null` |
| `Ok(42)` | `{"Value":42}` |
| A typed ID | its value, such as `42` |
| A `Failure` | an object with `Message`, `Args`, `Context`, `Level` and `Kind`, but never `Exception` |

- Invalid JSON for a `Maybe<T>` or an ID throws `JsonException`.
- An object with a `Value` property reads as `Ok`, and any other object as a `Failure`. The name follows your options, so it is `value` with the web defaults.
- A `Failure` read back has no `Exception`, and each of its `Args` is a `JsonElement`. If it had either, it is not equal to the one written, and numbers and dates in its text may be formatted differently.
- A failure without `Message` or `Level`, such as `{}`, throws `JsonException`. JSON `null` reads as `default(Result<T>)`, which is a `Failure`.
- To leave `None` out, use `JsonIgnoreCondition.WhenWritingDefault`. `WhenWritingNull` doesn't skip it, because a `Maybe<T>` is a struct.

### Trimming and native AOT

`AddWrapConverters` uses reflection, so it gives the trim and AOT warnings IL2026 and IL3050. Skip it, and mark each ID or other `Monad` type with its converter instead. List your types in a source-generated context as usual, with the value type of each `Maybe<T>` and ID. List a `Result<T>` as itself, plus the type of any argument its failures hold, and `JsonElement` if you write a failure that was read from JSON:

```csharp
[JsonConverter(typeof(MonadJsonConverter<ProductId, int>))]
public sealed record class ProductId : IntId<ProductId>;

public sealed record class Product(ProductId Id, Maybe<string> Name);

[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(string))]
public partial class AppJsonContext : JsonSerializerContext;
```

The rest of Wrap supports AOT too, apart from the testing packages. `Wrap.Id.Dapper` needs Dapper.AOT (see [Using with Dapper.AOT](ids.md#using-with-dapperaot)).

## Caching

Add `Wrap.Caching`, then register it with a key type:

```csharp
builder.Services.AddMemoryCache();
builder.Services.AddWrapCache<string>();
```

Inject `IWrapCache<string>`. `GetValue` and `GetOrCreate` return a `Result<T>`:

```csharp
var user = cache.GetOrCreate("user:1", () => LoadUser(1));
```

- The factory can return a `T` or a `Result<T>`. A failure is returned to you and not cached.
- With no options, an entry expires one hour after it is stored, however often it is read. Options you pass are used as they are, so options with no expiry keep the entry until you remove it:
  ```csharp
  var options = new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) };
  var fresh = cache.GetOrCreate("user:1", () => LoadUser(1), options);
  ```
- If your `MemoryCache` has a `SizeLimit`, options you pass must set `Size`. Without options, each entry has a `Size` of 1. When the cache is full, `GetOrCreate` still returns the value but may not store it, so the next call runs the factory again.
- There is no locking: when two calls ask for a missing key at the same time, both factories can run.

Next: [Testing](testing.md).
