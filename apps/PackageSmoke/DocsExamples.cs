// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

// A copy of every C# example in docs/*.md, pasted as written, so a change to the API that breaks an example fails CI.
// When you change an example in docs/, change it here too: reading them from the Markdown would mean writing every
// example to compile on its own (#158). The members around them only give them something to call.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Dapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using PackageSmoke.Docs; // for the [module: TypeHandler] examples, which sit outside the namespace
using Wrap;            // the types, and the M and R functions
using Wrap.Caching;
using Wrap.Dapper;
using Wrap.Extensions; // Map, Bind, Match and the other methods
using Wrap.Ids;
using Wrap.Json;
using Wrap.Linq;       // only for LINQ query syntax (from … select …)
using Wrap.Logging;
using Wrap.Testing;
using Xunit;

// ids.md, Using with Dapper.AOT
[module: TypeHandler(typeof(UserId), typeof(IntIdTypeHandler<UserId>))]
[module: TypeHandler(typeof(OrderId), typeof(GuidIdTypeHandler<OrderId>))]

namespace PackageSmoke.Docs;

public sealed record class User(string Name)
{
	public string Email => Name + "@example.com";
}
public sealed record class Basket(int Items);
public sealed record class Order(User User, Basket Basket);
public sealed record class Row(UserId Id, string Name);

// ids.md
public sealed record class UserId : IntId<UserId>;
public sealed record class OrderId : GuidId<OrderId>;
public sealed record class Postcode : Monad<Postcode, string>;

// cheat-sheet.md
public sealed record class Person : WithId<UserId, int>;

// json-and-caching.md
[JsonConverter(typeof(MonadJsonConverter<ProductId, int>))]
public sealed record class ProductId : IntId<ProductId>;

public sealed record class Product(ProductId Id, Maybe<string> Name);

// migration-v3.md
public sealed record class NotFound(string Key);
public union UserLookup(NotFound, User);

[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(string))]
public partial class AppJsonContext : JsonSerializerContext;

// maybe-and-result.md
public static partial class Fail
{
	[Failure("User {UserId} was not found", Kind = nameof(FailureKind.NotFound))]
	public static partial Failure UserNotFound(int userId);

	[Failure("Unable to read {Path}")]
	public static partial Failure Unreadable(Exception ex, string path);
}

public static class Kinds
{
	public static readonly FailureKind PayloadTooLarge =
		new("MyApp.PayloadTooLarge");
}

public static class Snippets
{
	// getting-started.md
	static Maybe<User> FindUser(int id) =>
		id == 1 ? new User("Ann") : M.None;

	static Result<User> GetUser(int id) =>
		FindUser(id).ToResult(() => R.Fail("User {Id} was not found", id));

	static string? Lookup(string key) => key == "x" ? null : key;
	static Result<Basket> GetBasket(User user) => new Basket(user.Name.Length);
	static Result<int> Checkout(int total) => total;
	static Task<Result<User>> GetUserAsync(int id) => Task.FromResult(GetUser(id));
	static Task<Result<bool>> SendAsync(string email) => Task.FromResult<Result<bool>>(email.Contains('@', StringComparison.Ordinal));
	static User LoadUser(int id) => id == 1 ? new("Ann") : new("Bob");

	// One method per docs page; each ends with GC.KeepAlive, so values the docs assign only to show them count as used

	public static void GettingStarted()
	{
		// getting-started.md
		var greeting = GetUser(1)
			.Map(user => $"Hello, {user.Name}!")
			.UnwrapOrElse(failure => failure.Message);

		F.DisplayCulture = CultureInfo.GetCultureInfo("en-US");
		CultureInfo.DefaultThreadCurrentCulture = F.DisplayCulture;

		GC.KeepAlive(greeting);
	}

	public static void MaybeAndResult(Microsoft.Extensions.Logging.ILogger logger)
	{
		// maybe-and-result.md
		Maybe<string> name = "Ann";               // Some("Ann")
		Maybe<string> nobody = M.None;            // None
		var fromNullable = M.Wrap(Lookup("x"));   // a null value becomes None
		var age = M.Parse<int>("42");             // Some(42); "abc" gives None
		_ = M.ParseEnum<DayOfWeek>("Monday");
		_ = M.ParseEnum<FileAccess>("Read, Write");
		_ = M.ParseEnum<FileAttributes>("ReadOnly, Hidden");

		Result<int> ok = 42;                                         // Ok(42)
		Result<int> failed = R.Fail("Age {Age} is too high", 200);   // a Failure
		var parsed = R.Try(() => int.Parse("42", F.DisplayCulture)); // an exception becomes a Failure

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

		var label2 = name.Match(fNone: () => "(no name)", fSome: x => x);
		var value = parsed.UnwrapOrElse(fFail: _ => 0);
		_ = parsed.InspectFailure(f => Console.WriteLine(f.Message));

		var someone = nobody.OrElse(() => name); // Some("Ann")
		var recovered = failed.OrElse(_ => R.Wrap(18)); // Ok(18)
		var explained = failed.MapFailure(f => f.WithMessage("Age is required")); // Failure("Age is required")
		var checkedAge = nobody.Map(x => R.Wrap(x.Length)).Transpose(); // Ok(None): no name is fine

		var failure = R.Fail("Order {Id} was not found", 7)
			.WithContext("Orders", "Get")
			.WithKind(FailureKind.NotFound)
			.WithLevel(LogLevel.Information);

		logger.Log(failure);
		logger.TryLog(failure); // the same, but ignores anything the logger throws

		var msLevel = failure.Level.ToMsLevel();

		GC.KeepAlive(new object?[] { nobody, fromNullable, age, ok, failed, text, label, label2, value, someone, recovered, explained, checkedAge, msLevel });
	}

	public static async Task Chaining(string input, int price)
	{
		// chaining.md
		var total = M.Parse<int>(input)
			.Filter(x => x > 0)
			.Map(x => x * price)
			.ToResult(() => R.Fail("Quantity {Input} is not valid", input))
			.Bind(Checkout);

		var order =
			from user in GetUser(1)
			from basket in GetBasket(user)
			select new Order(user, basket);

		var sent = await GetUserAsync(1)
			.MapAsync(user => user.Email)
			.BindAsync(email => SendAsync(email));

		_ = M.Parse<int>(input).IsSomeAnd(x => x > 0);
		_ = R.Wrap(price).IsOkAnd(x => x > 0);
		_ = M.Parse<int>(input).IsNoneOr(x => x > 0);
		_ = R.Wrap(price).IsFailureAnd(f => f.Kind == FailureKind.NotFound);

		var list = new[] { 1, 2 };
		var dictionary = new Dictionary<string, int> { ["a"] = 1 };
		var maybes = new[] { M.Wrap(1), default };
		var results = new[] { R.Wrap(1), R.Fail<int>("x") };
		_ = list.FirstOrNone();
		_ = list.LastOrNone();
		_ = list.SingleOrNone();
		_ = list.FirstOrNone(x => x > 1);
		_ = list.LastOrNone(x => x > 1);
		_ = list.SingleOrNone(x => x > 1);
		_ = list.ElementAtOrNone(1);
		var people = new[] { (Name: "Ann", Age: 40), (Name: "Bob", Age: 30) };
		_ = list.MaxOrNone();
		_ = list.MinOrNone();
		_ = people.MaxByOrNone(x => x.Age);
		_ = people.MinByOrNone(x => x.Age);
		_ = list.AggregateOrNone((a, b) => a + b);
		_ = dictionary.GetValueOrNone("a");
		_ = maybes.Values();
		_ = results.Values();
		_ = results.Failures();
		var (values, failures) = results.Partition();
		_ = maybes.Values().Where(x => x > 0).Select(x => x * 2);
		_ = results.Collect();
		_ = maybes.Collect();
		_ = await results.Select(x => x.AsTask()).CollectAsync();
		var strings = new[] { "1", "x" };
		_ = strings.FilterMap(s => M.Parse<int>(s));

		Func<string, Result<string>>[] rules =
		[
			x => x.Length > 0 ? x : R.Fail("Name is required"),
			x => x.Length <= 50 ? x : R.Fail("Name is too long")
		];
		var errors = rules.Select(rule => rule(input)).Failures().ToList();

		var id = M.Parse<int>("7").Unwrap();
		var port = M.Parse<int>("8080").Expect("the port is a number");

		GC.KeepAlive(new object?[] { total, order, sent, values, failures, errors, id, port });
	}

	public static async Task CheatSheet(Microsoft.Extensions.Logging.ILogger logger)
	{
		// cheat-sheet.md
		Maybe<string> name = "Ann";
		Maybe<string> nobody = M.None;
		Result<int> age = 42;
		Failure failure = R.Fail("Age {Age} is too high", 200);
		Result<int> failed = failure;
		int[] numbers = [3, 1, 2];
		Maybe<int>[] maybes = [1, M.None, 3];
		string[] words = ["Ann", "Bobby", "1"];
		Result<int>[] results = [1, failure, 3];

		// Creating values
		_ = M.Wrap(Environment.GetEnvironmentVariable("NOT_SET"));
		_ = M.True;
		_ = M.Parse<int>("42");
		_ = M.ParseDateOnly("2026-12-12");
		_ = M.ParseEnum<DayOfWeek>("Monday");
		_ = R.Wrap(42);
		_ = R.Ok();
		_ = R.Fail("Age {Age} is too high", 200);
		_ = R.Fail<int>("Age is required");
		_ = R.Fail(new TimeoutException());
		_ = R.Try(() => int.Parse("42", F.DisplayCulture));
		_ = R.Parse<int>("abc");
		_ = R.ParseDateOnly("2026-13-01");
		_ = R.ParseEnum<DayOfWeek>("Funday");
		_ = 42.Wrap();
		_ = 42.Wrap().ToMaybe();
		_ = await 42.WrapAsync().ToMaybeAsync();

		// Reading values
		_ = name switch { Some<string>(var x) => x, None => "?" };
		_ = age is Ok<int>(var years);
		_ = nobody is None;
		_ = age.Match(fFail: f => 0, fOk: x => x);
		_ = nobody.UnwrapOr("?");
		_ = failed.UnwrapOrElse(f => -1);
		_ = age.Unwrap();
		_ = age.Expect("age is set");
		_ = age.IsOkAnd(x => x > 18);
		_ = nobody.IsNoneOr(x => x.Length > 2);
		_ = failed.IsFailureAnd(f => f.Level == LogLevel.Warning);
		_ = M.True.IsTrue();
		foreach (var x in name)
		{
			Console.WriteLine(x);
		}

		// Chaining
		_ = name.Map(x => x.Length);
		_ = name.Bind(x => M.Parse<int>(x));
		_ = age.Filter(x => x > 50);
		_ = age.Filter(x => x > 50, x => R.Fail("Age {Age} is too low", x));
		_ = age.Inspect(x => Console.WriteLine(x));
		_ = failed.InspectFailure(f => Console.WriteLine(f));
		_ = age.Audit(fFail: f => Console.WriteLine(f), fOk: x => Console.WriteLine(x));
		_ = nobody.OrElse(() => name);
		_ = failed.MapFailure(f => f.WithKind(FailureKind.Invalid));
		_ = nobody.ToResult(() => R.Fail("No name"));
		_ = failed.ToMaybe();
		_ = failed.FailureOrNone();
		_ = nobody.Map(x => R.Wrap(x.Length)).Transpose();
		_ = R.Wrap(numbers).GetSingle(x => x.Value<int>());
		_ = from n in name from a in age.ToMaybe() select n.Length + a;

		// Failures
		_ = failure.ToString();
		_ = failure.WithMessage("Age {Age} is not allowed", 200);
		_ = failure.WithArgs(300);
		_ = failure.WithContext("Users", "Get");
		_ = failure.WithKind(FailureKind.Invalid);
		_ = failure.WithLevel(LogLevel.Error);
		logger.Log(failure);
		_ = failure.Level.ToMsLevel();

		// Lists
		_ = numbers.FirstOrNone();
		_ = numbers.SingleOrNone();
		_ = numbers.ElementAtOrNone(5);
		_ = numbers.MaxOrNone();
		_ = words.MaxByOrNone(x => x.Length);
		_ = numbers.AggregateOrNone((a, b) => a + b);
		_ = new Dictionary<string, int> { ["a"] = 1 }.GetValueOrNone("b");
		_ = maybes.Values();
		_ = results.Failures();
		var (values, failures) = results.Partition();
		_ = results.Collect();
		_ = words.FilterMap(s => M.Parse<int>(s));
		_ = maybes.Map(x => x * 2);

		// Async
		_ = await age.MapAsync(x => Task.FromResult(x + 1));
		_ = await age.AsTask().MapAsync(x => x + 1);
		_ = age.AsTask();
		_ = failure.AsTask<int>();
		_ = M.NoneAsTask<string>();
		_ = await R.TryAsync(() => File.ReadAllTextAsync("a.txt"));
		_ = await numbers.Select(x => R.Wrap(x).AsTask()).CollectAsync();

		// IDs
		UserId userId = UserId.Wrap(42);
		_ = new UserId { Value = 42 };
		_ = 42.WrapId<UserId>();
		_ = UserId.Wrap(42);
		_ = userId.Value;
		_ = userId == UserId.Wrap(42);
		_ = UserId.TryParse("42", null, out var parsed);
		SqlMapper.AddTypeHandler(new IntIdTypeHandler<UserId>());
		_ = IdGenerator.IntId<UserId>();

		GC.KeepAlive(new object?[] { values, failures, parsed });
	}

	public static void Ids(SqliteConnection db, WebApplication app)
	{
		// ids.md
		var userId = UserId.Wrap(42);
		var raw = userId.Value;              // 42

		app.MapGet("/users/{id}", (UserId id) => id.Value);

		SqlMapper.AddTypeHandler(new IntIdTypeHandler<UserId>());
		SqlMapper.AddTypeHandler(new GuidIdTypeHandler<OrderId>());

		var user = db.QuerySingle<Row>("SELECT id AS Id, name AS Name FROM users WHERE id = @Id", new { Id = userId });

		var postcode = Postcode.Wrap("AB1 2CD");
		var text = postcode.Value;           // "AB1 2CD"

		GC.KeepAlive(new object?[] { raw, user, text });
	}

	public static void JsonAndCaching(IWrapCache<string> cache)
	{
		// json-and-caching.md
		var options = new JsonSerializerOptions();
		options.Converters.AddWrapConverters();

		var builder = WebApplication.CreateBuilder();
		builder.Services.AddControllers()
			.AddJsonOptions(o => o.JsonSerializerOptions.Converters.AddWrapConverters());

		builder.Services.AddMemoryCache();
		builder.Services.AddWrapCache<string>();

		var user = cache.GetOrCreate("user:1", () => LoadUser(1));
		var cacheOptions = new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) };
		var fresh = cache.GetOrCreate("user:1", () => LoadUser(1), cacheOptions);

		GC.KeepAlive(new object?[] { user, fresh });
	}

	// testing.md, run as a test
	public static void Testing()
	{
		var user = GetUser(1).AssertOk();          // fails if it's a Failure
		Assert.Equal("Ann", user.Name);

		M.Parse<int>("42").AssertSome(42);         // fails if it's None or another value
		M.Parse<int>("abc").AssertNone();

		GetUser(99).AssertFailure()
			.AssertMessage("User {Id} was not found", 99);

		Fail.UserNotFound(99)
			.AssertMessage("User {UserId} was not found.", 99)
			.AssertKind(FailureKind.NotFound);

		var userId = IdGenerator.IntId<UserId>();
		var orderId = IdGenerator.GuidId<OrderId>();
		Assert.NotEqual(Guid.Empty, orderId.Value);
		_ = userId;
	}

	public static void MigrationV3()
	{
		// migration-v3.md
		UserLookup lookup = new User("Ann");
		var name = lookup switch
		{
			NotFound n => n.Key,
			User u => u.Name
		};
		Assert.Equal("Ann", name);

		IEnumerable<string?> items = ["a", null];
		IEnumerable<Monad<string?>> each = items.Select(x => x.Wrap());
		IEnumerable<Monad<string>> notNull = items.OfType<string>().Select(x => x.Wrap());

		GC.KeepAlive(new object[] { each, notNull });
	}
}

public class DocsTests
{
	[Fact]
	public void Testing_Page_Examples_Pass() =>
		Snippets.Testing();

	[Fact]
	public void Claims_In_The_Docs_Hold()
	{
		var options = new JsonSerializerOptions();
		options.Converters.AddWrapConverters();

		// ids.md and json-and-caching.md: an ID is written as its value, Some as the value, None as null
		Assert.Equal("""{"Id":42,"Some":42,"None":null}""",
			JsonSerializer.Serialize(new { Id = UserId.Wrap(42), Some = M.Wrap(42), None = default(Maybe<int>) }, options));

		// ids.md: another Monad is written as its value, and is equal to one with the same value
		Assert.Equal("\"AB1 2CD\"", JsonSerializer.Serialize(Postcode.Wrap("AB1 2CD"), options));
		Assert.Equal(Postcode.Wrap("AB1 2CD"), Postcode.Wrap("AB1 2CD"));

		// json-and-caching.md: the Failure object's properties, never Exception
		var json = JsonSerializer.Serialize(R.Fail(new InvalidOperationException("x")).WithMessage("m"), options);
		Assert.DoesNotContain("Exception", json, StringComparison.Ordinal);
		Console.WriteLine(json);

		// maybe-and-result.md: ToString fills in the template, WithContext gives Class.Method()
		var failure = R.Fail("Order {Id} was not found", 7).WithContext("Orders", "Get");
		Assert.Equal("Order 7 was not found", failure.ToString());
		Assert.Equal("Orders.Get()", failure.Context);
		Assert.Equal(LogLevel.Warning, R.Fail("x").Level);

		// maybe-and-result.md: context and level set by the generator
		Assert.Equal("Fail.UserNotFound()", Fail.UserNotFound(1).Context);
		Assert.Equal(LogLevel.Error, Fail.Unreadable(new IOException(), "p").Level);

		// maybe-and-result.md: a [Flags] list is read only when the combined value is a named member
		M.ParseEnum<FileAccess>("Read, Write").AssertSome(FileAccess.ReadWrite);
		M.ParseEnum<FileAttributes>("ReadOnly, Hidden").AssertNone();

		// maybe-and-result.md: default Result is a failure, R.Ok() is true
		_ = default(Result<int>).AssertFailure();
		R.Ok().AssertTrue();

		// chaining.md: Values() keeps only the values of the Some items, Unwrap throws on None
		Assert.Equal([1], new[] { M.Wrap(1), default }.Values());
		_ = Assert.Throws<Wrap.Exceptions.UnsafeUnwrapException>(() => default(Maybe<int>).Unwrap());
	}

	[Fact]
	public void Cheat_Sheet_Gives_What_It_Says()
	{
		Maybe<string> name = "Ann";
		Maybe<string> nobody = M.None;
		Result<int> age = 42;
		Failure failure = R.Fail("Age {Age} is too high", 200);
		Result<int> failed = failure;
		int[] numbers = [3, 1, 2];
		Maybe<int>[] maybes = [1, M.None, 3];
		string[] words = ["Ann", "Bobby", "1"];
		Result<int>[] results = [1, failure, 3];

		// Creating values
		M.Wrap(Environment.GetEnvironmentVariable("NOT_SET")).AssertNone();
		M.ParseDateOnly("2026-12-12").AssertSome(new DateOnly(2026, 12, 12));
		M.ParseEnum<DayOfWeek>("monday").AssertNone();
		Assert.Equal(FailureKind.Timeout, R.Fail(new TimeoutException()).Kind);
		R.Parse<int>("abc").AssertFailure();
		_ = R.ParseDateOnly("2026-13-01").AssertFailure();
		R.ParseDateOnly("2026-12-12").AssertOk(new DateOnly(2026, 12, 12));
		_ = R.ParseEnum<DayOfWeek>("Funday").AssertFailure();
		R.ParseEnum<DayOfWeek>("Monday").AssertOk(DayOfWeek.Monday);
		Maybe<int> fromMonad = 42.Wrap();
		fromMonad.AssertSome(42);
		Result<int> okFromMonad = 42.Wrap();
		okFromMonad.AssertOk(42);
		42.Wrap().ToMaybe().AssertSome(42);
		42.Wrap().ToResult().AssertOk(42);
		UserId.Wrap(42).ToMaybe().AssertSome(42);

		// Reading values
		Assert.True(failed.IsFailureAnd(f => f.Level == LogLevel.Warning));
		Assert.False(default(Maybe<bool>).IsTrue());
		Assert.False(default(Maybe<bool>).IsFalse());

		// Chaining
		name.Bind(x => M.Parse<int>(x)).AssertNone();
		Assert.Equal("Test returned false.", age.Filter(x => x > 50).AssertFailure().Message);
		age.Filter(x => x > 50).ToMaybe().AssertNone();
		Assert.Equal("Age 42 is too low", age.Filter(x => x > 50, x => R.Fail("Age {Age} is too low", x)).AssertFailure().ToString());
		failed.FailureOrNone().AssertSome(failure);
		age.FailureOrNone().AssertNone();
		Assert.Equal(FailureKind.Invalid, failed.MapFailure(f => f.WithKind(FailureKind.Invalid)).AssertFailure().Kind);
		nobody.ToResult(() => R.Fail("No name")).AssertFailure();
		nobody.Map(x => R.Wrap(x.Length)).Transpose().AssertOk().AssertNone();
		R.Wrap(numbers).GetSingle(x => x.Value<int>()).AssertFailure();
		R.Wrap(numbers.Take(1)).GetSingle(x => x.Value<int>()).AssertOk(3);
		(from n in name from a in age.ToMaybe() select n.Length + a).AssertSome(45);

		// Failures
		Assert.Equal("Age 200 is too high", failure.ToString());
		Assert.Equal("Age 300 is too high", failure.WithArgs(300).ToString());
		Assert.Equal("Users.Get()", failure.WithContext("Users", "Get").Context);

		// Lists
		numbers.FirstOrNone().AssertSome(3);
		numbers.SingleOrNone().AssertNone();
		numbers.ElementAtOrNone(5).AssertNone();
		numbers.MaxOrNone().AssertSome(3);
		words.MaxByOrNone(x => x.Length).AssertSome("Bobby");
		numbers.AggregateOrNone((a, b) => a + b).AssertSome(6);
		Assert.Equal([1, 3], maybes.Values());
		Assert.Equal([failure], results.Failures());
		Assert.Equal(failure, results.Collect().AssertFailure());
		Assert.Equal([1], words.FilterMap(s => M.Parse<int>(s)));
		Assert.Equal([M.Wrap(2), default, M.Wrap(6)], maybes.Map(x => x * 2));

		// IDs
		UserId userId = UserId.Wrap(42);
		Assert.Equal(42, UserId.Wrap(42).Value);
		Assert.True(userId == UserId.Wrap(42));
		Assert.Equal(userId, new UserId { Value = 42 });
		Assert.Equal(userId, 42.WrapId<UserId>());
		Assert.True(UserId.TryParse("42", null, out var parsed));
		Assert.Equal(userId, parsed);
		Assert.Equal(userId, new Person { Id = userId }.Id);
		Assert.NotEqual(Guid.Empty, IdGenerator.GuidId<OrderId>().Value);
	}
}
