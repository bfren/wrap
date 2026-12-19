# Chaining

Each method runs only on a value. A `None` or a `Failure` skips the rest of the chain and comes out at the end, so you check once.

| Method | What it does with a value |
|---|---|
| `Map(x => …)` | Changes it |
| `Bind(x => …)` | Runs something that returns another `Maybe` or `Result` |
| `Filter(x => …)` | Keeps it only if the test passes. On a `Result`, `Filter(x => …, x => R.Fail(…))` chooses the failure |
| `Match(…)` | Ends the chain: one function for each case |

The [cheat sheet](cheat-sheet.md#chaining) has the rest, such as `Inspect`, `OrElse` and `MapFailure`.

```csharp
var total = M.Parse<int>(input)
    .Filter(x => x > 0)
    .Map(x => x * price)
    .ToResult(() => R.Fail("Quantity {Input} is not valid", input))
    .Bind(Checkout);
```

## LINQ

With `using Wrap.Linq;`, query syntax works the same way. It stops at the first `None` or `Failure`:

```csharp
var order =
    from user in GetUser(1)
    from basket in GetBasket(user)
    select new Order(user, basket);
```

## Async

Every method has an `…Async` form. It takes sync and async callbacks in any mix, and works on a `Task<Maybe<T>>` or `Task<Result<T>>` too, so you can keep chaining after an `await`able call:

```csharp
var sent = await GetUserAsync(1)
    .MapAsync(user => user.Email)
    .BindAsync(email => SendAsync(email));
```

## Lists

`FirstOrNone()`, `MaxOrNone()` and the other `…OrNone` methods give `None` where LINQ would throw. On a list of `Maybe` or `Result`, `Values()` gives the values and drops the rest, and `Collect()` gives one `Maybe` or `Result` holding every value, or the first `None` or `Failure`. The [cheat sheet](cheat-sheet.md#lists) has them all.

To validate, collect every failure rather than stopping at the first: give each rule the same `Result<T>` type, run them all, and read `Failures()`. Wrap has no separate `Validation` type.

```csharp
Func<string, Result<string>>[] rules =
[
    x => x.Length > 0 ? x : R.Fail("Name is required"),
    x => x.Length <= 50 ? x : R.Fail("Name is too long")
];
var errors = rules.Select(rule => rule(input)).Failures().ToList();
```

## When you must have the value

`Unwrap()` gives the value or throws an `UnsafeUnwrapException`, and `Expect("why")` adds your message to it, as in Rust. Use them only where a missing value is a bug, such as in tests:

```csharp
var id = M.Parse<int>("7").Unwrap();
var port = M.Parse<int>("8080").Expect("the port is a number");
```

`foreach` over a `Maybe` or `Result` runs once when there is a value.

Next: [Typed IDs](ids.md).
