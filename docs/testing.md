# Testing

Add `Wrap.Testing` to an **xunit v3** test project. It doesn't install xunit, so the project must reference xunit v3 itself.

```csharp
using Wrap.Testing;
```

Each assertion fails the test with a clear message, and returns the value so you can check it further:

```csharp
var user = GetUser(1).AssertOk();          // fails if it's a Failure
Assert.Equal("Ann", user.Name);

M.ParseInt32("42").AssertSome(42);         // fails if it's None or another value
M.ParseInt32("abc").AssertNone();

GetUser(99).AssertFailure()
    .AssertMessage("User {Id} was not found", 99);

Fail.UserNotFound(99)
    .AssertMessage("User {UserId} was not found.", 99)
    .AssertKind(FailureKind.NotFound);
```

| For | Assertions |
|---|---|
| `Maybe<T>` | `AssertSome`, `AssertNone`, `AssertTrue`, `AssertFalse` |
| `Result<T>` | `AssertOk`, `AssertFailure`, `AssertTrue`, `AssertFalse` |
| `Failure` | `AssertMessage`, `AssertKind`, `AssertException` |
| `Either` | `AssertLeft`, `AssertRight` |

`AssertMessage` checks the args only when you pass some.

## Random IDs

`IdGenerator` makes typed IDs with random values. It works with any test framework:

```csharp
var userId = IdGenerator.IntId<UserId>();
var orderId = IdGenerator.GuidId<OrderId>();
```
