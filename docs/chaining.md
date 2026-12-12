# Chaining

Each method runs only on a value. A `None` or a `Failure` skips the rest of the chain and comes out at the end, so you check once.

| Method | What it does with a value |
|---|---|
| `Map(x => …)` | Changes it |
| `Bind(x => …)` | Runs something that returns another `Maybe` or `Result` |
| `Filter(x => …)` | Keeps it only if the test passes. On a `Result`, `Filter(x => …, x => R.Fail(…))` chooses the failure |
| `Inspect` | Runs an action and keeps the value |
| `InspectNone`, `InspectFailure` | Runs an action when there is no value |
| `Match(…)` | Ends the chain: one function for each case |
| `IsSomeAnd(x => …)`, `IsOkAnd(x => …)` | Ends the chain: `true` if there is a value and it passes the test |
| `IsNoneOr(x => …)` | Ends the chain: `true` if there is no value, or there is one and it passes the test |
| `IsFailureAnd(f => …)` | Ends the chain: `true` if there is a failure and it passes the test |
| `UnwrapOr(…)`, `UnwrapOrElse(…)` | Ends the chain: the value, or what to use instead |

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

| Method | What it does |
|---|---|
| `list.FirstOrNone()`, `LastOrNone()`, `SingleOrNone()`, `ElementAtOrNone(i)` | `None` instead of an exception |
| `list.FirstOrNone(x => x.IsActive)`, `LastOrNone(…)`, `SingleOrNone(…)` | The same, for the items that pass the test, as LINQ's `First(…)`, `Last(…)` and `Single(…)` do |
| `list.MaxOrNone()`, `MinOrNone()`, `MaxByOrNone(x => x.Age)`, `MinByOrNone(x => x.Age)` | The largest or smallest item, or `None` for an empty list, reading it once. `null` items are skipped |
| `list.AggregateOrNone((a, b) => a + b)` | Combines the items from first to last as LINQ's `Aggregate` without a seed does, or `None` for an empty list, as Rust's `reduce` does |
| `dictionary.GetValueOrNone(key)` | `None` for a missing key |
| `maybes.Values()`, `results.Values()` | The values of the `Some` or `Ok` items, unwrapped |
| `results.Failures()` | The `Failure` items |
| `results.Partition()` | Both at once, reading the list only once: `var (values, failures) = results.Partition();` |
| `maybes.Values().Where(test).Select(f)` | Converts the values that pass a test, dropping the `None` items |
| `results.Collect()`, `maybes.Collect()` | One `Result` or `Maybe` holding every value, or the first `Failure` or `None`, as Rust's `collect` does. `ids.Select(LoadAsync).CollectAsync()` loads each in turn and stops at the first failure |
| `strings.FilterMap(s => M.Parse<int>(s))` | Runs a function that returns a `Maybe` on each item and keeps the values, as Rust's `filter_map` does |
| `maybes.Iterate(f)` | Runs an action on each value |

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
