# Cheat sheet

Every method for `Maybe`, `Result` and typed IDs on one page, each with an example. The examples start from these values:

```csharp
Maybe<string> name = "Ann";
Maybe<string> nobody = M.None;
Result<int> age = 42;
Failure failure = R.Fail("Age {Age} is too high", 200);
Result<int> failed = failure;
int[] numbers = [3, 1, 2];
Maybe<int>[] maybes = [1, M.None, 3];
string[] words = ["Ann", "Bobby", "1"];
Result<int>[] results = [1, failure, 3];
```

Hover over a method in your editor for the detail. JSON, caching and testing have their own pages, listed in the [README](README.md).

## Creating values

| Method | Example | Gives |
|---|---|---|
| A value | `Maybe<string> name = "Ann";` | `Some("Ann")` |
| `M.None` | `Maybe<string> nobody = M.None;` | `None` |
| `M.Wrap` | `M.Wrap(Environment.GetEnvironmentVariable("NOT_SET"))` | `None` for `null`, otherwise `Some` |
| `M.True`, `M.False` | `M.True` | `Some(true)` |
| `M.Parse<T>` | `M.Parse<int>("42")` | `Some(42)`, or `None` for `"abc"` |
| `M.ParseDateOnly`, `M.ParseTimeOnly`, `M.ParseDateTime`, `M.ParseDateTimeOffset` | `M.ParseDateOnly("2026-12-12")` | `Some(2026-12-12)` |
| `M.ParseEnum<T>` | `M.ParseEnum<DayOfWeek>("Monday")` | `Some(Monday)`, or `None` for `"monday"`, as the names are case-sensitive |
| A value | `Result<int> age = 42;` | `Ok(42)` |
| `R.Wrap` | `R.Wrap(42)` | `Ok(42)`, where nothing gives the type, such as with `var` |
| `R.Ok()`, `R.True`, `R.False` | `R.Ok()` | `Ok(true)`: it worked, and there is no value to return |
| `R.Fail` | `R.Fail("Age {Age} is too high", 200)` | A `Failure`, which converts to any `Result<T>` |
| `R.Fail<T>` | `R.Fail<int>("Age is required")` | A `Result<int>` that is a `Failure`, where nothing gives the type |
| `R.Fail` with an exception | `R.Fail(new TimeoutException())` | A `Failure` holding the exception, with the kind `Timeout` |
| `R.Try` | `R.Try(() => int.Parse("42", F.DisplayCulture))` | `Ok(42)`, or a `Failure` if it throws |
| `R.Parse<T>` | `R.Parse<int>("abc")` | A `Failure`, or `Ok(42)` for `"42"` |
| `R.ParseDateOnly`, `R.ParseTimeOnly`, `R.ParseDateTime`, `R.ParseDateTimeOffset` | `R.ParseDateOnly("2026-13-01")` | A `Failure`, or `Ok(2026-12-12)` for `"2026-12-12"` |
| `R.ParseEnum<T>` | `R.ParseEnum<DayOfWeek>("Funday")` | A `Failure`, or `Ok(Monday)` for `"Monday"` |
| `Wrap` on a value | `42.Wrap()` | A `Monad<int>` holding `42`, which converts to a `Maybe<int>` or a `Result<int>` |
| `ToMaybe`, `ToResult` on a monad | `42.Wrap().ToMaybe()` | `Some(42)`. `ToResult` gives `Ok(42)`. Both work on an ID too |
| `ToMaybeAsync`, `ToResultAsync` after `WrapAsync` | `await 42.WrapAsync().ToMaybeAsync()` | `Some(42)`. `ToResultAsync` gives `Ok(42)`. For a task of an ID, use `(await task).ToMaybe()` |

The parse functions read what people type, using `F.DisplayCulture`. For text a machine wrote, pass `CultureInfo.InvariantCulture` as the second argument to `Parse<T>` or a date and time function.

## Reading values

| Method | Example | Gives |
|---|---|---|
| `switch` | `name switch { Some<string>(var x) => x, None => "?" }` | `"Ann"`. The compiler checks that every case is covered |
| `is` | `age is Ok<int>(var years)` | `true`, with `years` set to `42` |
| `is None`, `is Failure` | `nobody is None` | `true` |
| `Match` | `age.Match(fFail: f => 0, fOk: x => x)` | `42` |
| `UnwrapOr` | `nobody.UnwrapOr("?")` | `"?"` |
| `UnwrapOrElse` | `failed.UnwrapOrElse(f => -1)` | `-1`. The function runs only when there is no value |
| `Unwrap` | `age.Unwrap()` | `42`. Throws an `UnsafeUnwrapException` for a `None` or a `Failure`, so use it only where that is a bug |
| `Expect` | `age.Expect("age is set")` | `42`. Throws as `Unwrap` does, with your message |
| `IsSomeAnd`, `IsOkAnd` | `age.IsOkAnd(x => x > 18)` | `true`. `false` for a `None` or a `Failure` |
| `IsNoneOr` | `nobody.IsNoneOr(x => x.Length > 2)` | `true` |
| `IsFailureAnd` | `failed.IsFailureAnd(f => f.Level == LogLevel.Warning)` | `true` |
| `IsTrue`, `IsFalse` | `M.True.IsTrue()` | `true`. Both give `false` for a `None` or a `Failure` |
| `foreach` | `foreach (var x in name) { … }` | Runs once with `"Ann"`, and not at all for `None` |

## Chaining

Each method runs only on a value: a `None` or a `Failure` passes through unchanged. [Chaining](chaining.md) explains more.

| Method | Example | Gives |
|---|---|---|
| `Map` | `name.Map(x => x.Length)` | `Some(3)` |
| `Bind` | `name.Bind(x => M.Parse<int>(x))` | `None`, as `"Ann"` isn't a number |
| `Filter` | `age.Filter(x => x > 50)` | A `Failure` with the message `Test returned false.` On a `Maybe`, `None` |
| `Filter` with a failure | `age.Filter(x => x > 50, x => R.Fail("Age {Age} is too low", x))` | The `Failure` returned by the second function, which reads `"Age 42 is too low"`. It runs only when the test fails |
| `Inspect` | `age.Inspect(x => Console.WriteLine(x))` | `Ok(42)`, after writing `42` |
| `InspectNone`, `InspectFailure` | `failed.InspectFailure(f => Console.WriteLine(f))` | The same `Failure`, after writing it |
| `Audit` | `age.Audit(fFail: f => Console.WriteLine(f), fOk: x => Console.WriteLine(x))` | `Ok(42)`, after running the action for its case |
| `OrElse` | `nobody.OrElse(() => name)` | `Some("Ann")`. The fallback can be `None` or a `Failure` too |
| `MapFailure` | `failed.MapFailure(f => f.WithKind(FailureKind.Invalid))` | The `Failure`, now with the kind `Invalid` |
| `ToResult` | `nobody.ToResult(() => R.Fail("No name"))` | A `Failure`. `name` gives `Ok("Ann")` |
| `ToMaybe` | `failed.ToMaybe()` | `None`. `age` gives `Some(42)` |
| `FailureOrNone` | `failed.FailureOrNone()` | `Some(failure)`. `age` gives `None` |
| `Transpose` | `nobody.Map(x => R.Wrap(x.Length)).Transpose()` | `Ok(None)`: a `Maybe<Result<T>>` becomes a `Result<Maybe<T>>`, and back |
| `GetSingle` | `R.Wrap(numbers).GetSingle(x => x.Value<int>())` | A `Failure`, as `numbers` holds three items. A list of one item gives `Ok` holding it |
| LINQ | `from n in name from a in age.ToMaybe() select n.Length + a` | `Some(45)`, with `using Wrap.Linq;` |

## Failures

Each `With…` method returns a changed copy. [What a Failure holds](maybe-and-result.md#what-a-failure-holds) lists the properties.

| Method | Example | Gives |
|---|---|---|
| `ToString` | `failure.ToString()` | `"Age 200 is too high"` |
| `WithMessage` | `failure.WithMessage("Age {Age} is not allowed", 200)` | A copy with a new message and arguments |
| `WithArgs` | `failure.WithArgs(300)` | A copy with new arguments: `"Age 300 is too high"` |
| `WithContext` | `failure.WithContext("Users", "Get")` | A copy with the context `"Users.Get()"` |
| `WithKind` | `failure.WithKind(FailureKind.Invalid)` | A copy with the kind `Invalid` |
| `WithLevel` | `failure.WithLevel(LogLevel.Error)` | A copy logged as an error |
| `Log`, `TryLog` | `logger.Log(failure)` | Logs it to an `ILogger` at its level. `TryLog` ignores anything the logger throws |
| `ToMsLevel` | `failure.Level.ToMsLevel()` | The level as a `Microsoft.Extensions.Logging.LogLevel` |

## Lists

| Method | Example | Gives |
|---|---|---|
| `FirstOrNone`, `LastOrNone` | `numbers.FirstOrNone()` | `Some(3)`, or `None` for an empty list |
| `SingleOrNone` | `numbers.SingleOrNone()` | `None`, as there is more than one item |
| `FirstOrNone`, `LastOrNone`, `SingleOrNone` with a test | `numbers.FirstOrNone(x => x < 3)` | `Some(1)`, the first item that passes. `SingleOrNone(x => x > 2)` gives `Some(3)`, and `None` if no item or more than one passes |
| `ElementAtOrNone` | `numbers.ElementAtOrNone(5)` | `None`, as there is no item 5 |
| `MaxOrNone`, `MinOrNone` | `numbers.MaxOrNone()` | `Some(3)`, or `None` for an empty list |
| `MaxByOrNone`, `MinByOrNone` | `words.MaxByOrNone(x => x.Length)` | `Some("Bobby")` |
| `AggregateOrNone` | `numbers.AggregateOrNone((a, b) => a + b)` | `Some(6)`, or `None` for an empty list |
| `GetValueOrNone` | `new Dictionary<string, int> { ["a"] = 1 }.GetValueOrNone("b")` | `None`, as there is no key `"b"` |
| `Values` | `maybes.Values()` | `[1, 3]` |
| `Failures` | `results.Failures()` | `[failure]` |
| `Partition` | `var (values, failures) = results.Partition();` | `[1, 3]` and `[failure]`, reading the list once |
| `Collect` | `results.Collect()` | The `Failure`. With no failures, one `Ok` holding every value |
| `FilterMap` | `words.FilterMap(s => M.Parse<int>(s))` | `[1]` |
| `Map`, `Bind` | `maybes.Map(x => x * 2)` | `[Some(2), None, Some(6)]`, keeping the `None` items |

## Async

Most methods have an `…Async` form. It takes sync and async callbacks in any mix, and works on a `Maybe` or `Result` or on a `Task` of one.

| Method | Example | Gives |
|---|---|---|
| `…Async` with an async callback | `await age.MapAsync(x => Task.FromResult(x + 1))` | `Ok(43)` |
| `…Async` on a task | `await age.AsTask().MapAsync(x => x + 1)` | `Ok(43)`, so a chain carries on after an async call |
| `AsTask` | `age.AsTask()` | A finished `Task<Result<int>>`, for a method that returns a task but isn't `async` |
| `AsTask<T>` on a failure | `failure.AsTask<int>()` | A finished `Task<Result<int>>` holding the `Failure` |
| `M.NoneAsTask<T>` | `M.NoneAsTask<string>()` | A cached `Task<Maybe<string>>` holding `None` |
| `R.TryAsync` | `await R.TryAsync(() => File.ReadAllTextAsync("a.txt"))` | `Ok` holding the text, or a `Failure` if it throws |
| `CollectAsync` | `await numbers.Select(x => R.Wrap(x).AsTask()).CollectAsync()` | `Ok([3, 1, 2])`, awaiting each task in turn and stopping at the first `Failure` |

## IDs

These examples start from an ID type and a value. [Typed IDs](ids.md) explains more.

```csharp
public sealed record class UserId : IntId<UserId>;
UserId userId = UserId.Wrap(42);
```

| Method | Example | Gives |
|---|---|---|
| `IntId`, `UIntId`, `LongId`, `ULongId`, `GuidId` | `public sealed record class OrderId : GuidId<OrderId>;` | An ID type holding a `Guid` |
| `Wrap` | `UserId.Wrap(42)` | A `UserId` holding `42` |
| `WrapId`, `new` | `42.WrapId<UserId>()`, `new UserId { Value = 42 }` | The same. `WrapId` works in generic code, where the ID type is a type parameter |
| `Value` | `userId.Value` | `42` |
| `==` | `userId == UserId.Wrap(42)` | `true`, as IDs are records |
| `Parse`, `TryParse` | `UserId.TryParse("42", null, out var parsed)` | `true`, with `parsed` holding `42`. Both read with the invariant culture |
| `WithId` | `public sealed record class Person : WithId<UserId, int>;` | A record with an `Id` property of type `UserId` |
| `Monad` | `public sealed record class Postcode : Monad<Postcode, string>;` | A type holding any other value, made with `Postcode.Wrap("AB1 2CD")` |
| `AddTypeHandler`, in `Wrap.Id.Dapper` | `SqlMapper.AddTypeHandler(new IntIdTypeHandler<UserId>())` | Dapper reads and writes a `UserId` as an `int` |
| `IdGenerator`, in `Wrap.Testing` | `IdGenerator.IntId<UserId>()` | A `UserId` holding a random value, for tests |
