# Maybe and Result

`Maybe<T>` and `Result<T>` are structs, so they are never `null`. `default(Maybe<T>)` is `None`, and `default(Result<T>)` is a failure.

## Maybe

```csharp
Maybe<string> name = "Ann";               // Some("Ann")
Maybe<string> nobody = M.None;            // None
var fromNullable = M.Wrap(Lookup("x"));   // a null value becomes None
var age = M.Parse<int>("42");             // Some(42); "abc" gives None
```

`M.Parse<T>` reads any type that implements `IParsable<T>`, such as the number types, `bool`, `char` and `Guid`, and gives `None` if it can't. It uses `F.DisplayCulture`, as it reads what people type: for text a machine wrote, pass `CultureInfo.InvariantCulture` as the second argument. `M.ParseDateTime`, `M.ParseDateTimeOffset`, `M.ParseDateOnly` and `M.ParseTimeOnly` read dates and times, and take a culture in the same way. `M.ParseEnum<DayOfWeek>("Monday")` reads a member name, which is case-sensitive, or its number, and gives `None` for anything that isn't a member. A list such as `"Read, Write"` is read only for a `[Flags]` enum, and only when the combined value is itself a named member: `M.ParseEnum<FileAccess>("Read, Write")` gives `ReadWrite`, but `M.ParseEnum<FileAttributes>("ReadOnly, Hidden")` gives `None`. Each has an `R` form, such as `R.Parse<T>` and `R.ParseDateOnly`, which gives a `Failure` instead of `None`.

## Result

```csharp
Result<int> ok = 42;                                         // Ok(42)
Result<int> failed = R.Fail("Age {Age} is too high", 200);   // a Failure
var parsed = R.Try(() => int.Parse("42", F.DisplayCulture)); // an exception becomes a Failure
```

`R.Ok()` is a `Result<bool>` holding `true`, for "it worked" when there is no value to return.

## Reading the value

Use a `switch`. The compiler checks that it covers every case:

```csharp
var text = parsed switch
{
    Ok<int>(var x) => $"Got {x}",
    Failure f => f.Message
};

var label = name switch
{
    Some<string>(var x) => x,
    None => "(no name)"
};
```

Or use `Match`, `UnwrapOrElse` or an `Inspect…` method:

```csharp
var label2 = name.Match(fNone: () => "(no name)", fSome: x => x);
var value = parsed.UnwrapOrElse(fFail: _ => 0);
_ = parsed.InspectFailure(f => Console.WriteLine(f.Message));
```

To try another source when a Maybe is `None`, or recover when a Result is a `Failure`, use `OrElse`. The fallback is a Maybe or a Result too, so it can also be `None` or a `Failure`:

```csharp
var someone = nobody.OrElse(() => name);        // Some("Ann")
var recovered = failed.OrElse(_ => R.Wrap(18)); // Ok(18)
```

To change the failure and stay a `Failure`, as Rust's `map_err` does, use `MapFailure`:

```csharp
var explained = failed.MapFailure(f => f.WithMessage("Age is required")); // Failure("Age is required")
```

For a value that is optional but must be valid when it is there, `Transpose` turns a `Maybe<Result<T>>` into a `Result<Maybe<T>>`, as Rust's `transpose` does. `Transpose` on a `Result<Maybe<T>>` turns it back:

```csharp
var checkedAge = nobody.Map(x => R.Wrap(x.Length)).Transpose(); // Ok(None): no name is fine
```

## What a Failure holds

| Property | What it is |
|---|---|
| `Message` | A template such as `"Age {Age} is too high"`, kept as written |
| `Args` | The values for the template, such as `[200]` |
| `Context` | Where it happened, such as `"Users.Get()"` |
| `Level` | How serious it is, as a `LogLevel` (`Warning` unless set) |
| `Kind` | What sort of failure it is, such as `FailureKind.NotFound` |
| `Exception` | The exception, when it came from one |

`failure.ToString()` fills in the template. Each `With…` method returns a changed copy:

```csharp
var failure = R.Fail("Order {Id} was not found", 7)
    .WithContext("Orders", "Get")
    .WithKind(FailureKind.NotFound)
    .WithLevel(LogLevel.Information);
```

The kinds are `Invalid`, `NotFound`, `Conflict`, `Unauthenticated`, `Forbidden`, `Unavailable`, `Timeout`, `Cancelled` and `Unexpected`. A failure made from an exception gets `Timeout`, `Cancelled` or `Unexpected` on its own.

The `R.Parse…` functions give `Invalid`, and a bug in the calling code, such as wrapping `null` as a `Result`, gives `Unexpected`. A parse failure's message includes the text, and an app may show the message of an `Invalid` failure to the client. If the text didn't come from the user, change the kind with `MapFailure`.

Wrap's other failures have no kind, because only your app knows what they mean: a missing cache entry, for example, or a `None` turned into a `Result`.

To add your own kind, prefix it with your app's name:

```csharp
public static readonly FailureKind PayloadTooLarge =
    new("MyApp.PayloadTooLarge");
```

Wrap doesn't log failures: to log one, pass it to your `ILogger`. It is logged at its `Level`, with its exception and arguments, inside a scope named by its `Context`. The text is the same as `failure.ToString()`:

```csharp
logger.Log(failure);
logger.TryLog(failure); // the same, but ignores anything the logger throws
```

To log it another way, `failure.Level.ToMsLevel()` converts its level for `Microsoft.Extensions.Logging`.

## Writing failures with [Failure]

Put `[Failure]` on a `static partial` method, and Wrap writes the body when you build. Placeholders are filled in parameter order, so give each one the name of its parameter:

```csharp
public static partial class Fail
{
    [Failure("User {UserId} was not found", Kind = nameof(FailureKind.NotFound))]
    public static partial Failure UserNotFound(int userId);

    [Failure("Unable to read {Path}")]
    public static partial Failure Unreadable(Exception ex, string path);
}
```

- The context is set for you, to `Fail.UserNotFound()`.
- The message ends with one full stop: `"User {UserId} was not found."`. A message ending with `?` or `!` is kept as it is.
- An `Exception` parameter is stored in the failure rather than used in the message, and makes the level `Error`.
- A number in braces is text when the message also has named placeholders, so `"{Code} must match [0-9]{4}"` works as it is. Without any, double the braces: `"Must match [0-9]{{4}}"`.
- Mistakes are build errors, `WRAP001` to `WRAP007`, such as a different number of placeholders and parameters. The exception is `WRAP004`, a placeholder whose name differs from its parameter's, which is a warning.

Next: [Chaining](chaining.md).
