# JSON, MVC and caching

## JSON

Add the Wrap converters to your `System.Text.Json` options:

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
- The converters don't support trimming or native AOT, so `AddWrapConverters` gives the trim and AOT warnings IL2026 and IL3050. The rest of Wrap, apart from the MVC binders, `Wrap.Id.Dapper` and the testing packages, is AOT-compatible.

## MVC

Add `Wrap.Mvc`, then register the model binders:

```csharp
builder.Services.AddControllersWithViews(o => o.ModelBinderProviders.AddWrapModelBinders());
```

Now a `Maybe<T>` or a typed ID can be an action parameter or a model property:

- A missing or empty value binds as `None`.
- A value that doesn't parse is a ModelState error, so `[ApiController]` returns a 400.
- `Maybe<enum>` binds from a name (`Monday`, `monday`) or a number.
- The binders don't support trimming or native AOT, as MVC itself doesn't.

In views:

```cshtml
@Html.HiddenForMonad(m => m.UserId)
@Html.TextBoxForMaybe(m => m.Nickname)
@Html.CheckBoxForMaybe(m => m.Subscribed)
```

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
- Entries never expire unless the options you pass say so. With no options, an entry stays until you remove it:
  ```csharp
  var options = new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) };
  var fresh = cache.GetOrCreate("user:1", () => LoadUser(1), options);
  ```
- Options you pass must set `Size`.
- There is no locking: when two calls ask for a missing key at the same time, both factories can run.

Next: [Testing](testing.md).
