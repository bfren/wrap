# JSON, MVC and caching

## JSON

A `Maybe<T>` needs no setup: it is marked with its converter. For typed IDs and other `Monad` types, add the Wrap converters to your `System.Text.Json` options:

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
| A typed ID | its value, such as `42` |
| A `Failure` | an object with `Message`, `Args`, `Context`, `Level` and `Kind`, but never `Exception` |

- Invalid JSON for a `Maybe<T>` or an ID throws `JsonException`.
- To leave `None` out, use `JsonIgnoreCondition.WhenWritingDefault`. `WhenWritingNull` doesn't skip it, because a `Maybe<T>` is a struct.

### Trimming and native AOT

`AddWrapConverters` uses reflection, so it gives the trim and AOT warnings IL2026 and IL3050. Skip it, and mark each ID or other `Monad` type with its converter instead. List your types in a source-generated context as usual, with the value type of each `Maybe<T>` and ID:

```csharp
[JsonConverter(typeof(MonadJsonConverter<ProductId, int>))]
public sealed record class ProductId : IntId<ProductId>;

public sealed record class Product(ProductId Id, Maybe<string> Name);

[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(string))]
public partial class AppJsonContext : JsonSerializerContext;
```

The rest of Wrap supports AOT too, apart from the MVC binders and the testing packages. `Wrap.Id.Dapper` needs Dapper.AOT (see [Using with Dapper.AOT](ids.md#using-with-dapperaot)).

## MVC

Add `Wrap.Mvc`, then register the model binders:

```csharp
builder.Services.AddControllersWithViews(o => o.ModelBinderProviders.AddWrapModelBinders());
```

Now a `Maybe<T>` or a typed ID can be an action parameter or a model property:

- An empty value binds as `None`, or as `null` for a typed ID.
- A missing value isn't bound, as for `int?`: a parameter is `None` or `null`, and a property keeps its initial value.
- An ID that isn't nullable (`UserId`, not `UserId?`) is required: an empty value is a ModelState error, and so is a missing one, unless the property has an initial value.
- A value that doesn't parse is a ModelState error, so `[ApiController]` returns a 400.
- MVC's own binders read `[FromBody]`, as JSON, and a typed ID with `[FromHeader]`. A `Maybe<T>` with `[FromHeader]` isn't supported: it is always `None`.
- `Maybe<enum>` binds from a member name (`Monday`, `monday`) or a member's number. Any other number, or a list such as `Monday, Tuesday` on an enum without `[Flags]`, fails binding.
- The binders don't support trimming or native AOT, as MVC itself doesn't.

In views:

```cshtml
@Html.HiddenForMonad(m => m.UserId)
@Html.TextBoxForMaybe(m => m.Nickname)
@Html.CheckBoxForMaybe(m => m.Subscribed)
```

For a date, time or number input, pass its type: `@Html.TextBoxForMaybe(m => m.Born, new { type = "date" })`. The value is then written as HTML requires, such as `2026-04-03`, and read back the same way, whatever the culture.

A checkbox always posts a value, so `CheckBoxForMaybe` binds as `Some(true)` or `Some(false)`, never `None`.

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
- If your `MemoryCache` has a `SizeLimit`, options you pass must set `Size`. Without options, each entry has a `Size` of 1.
- There is no locking: when two calls ask for a missing key at the same time, both factories can run.

Next: [Testing](testing.md).
