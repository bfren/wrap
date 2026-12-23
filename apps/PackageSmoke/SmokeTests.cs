// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using System.Net;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Wrap;
using Wrap.Caching;
using Wrap.Dapper;
using Wrap.Extensions;
using Wrap.Ids;
using Wrap.Json;
using Wrap.Linq;
using Wrap.Testing;
using Xunit;

namespace PackageSmoke;

// One check per package feature, run against the packed packages: the unit tests cover the details

public sealed record class UserId : IntId<UserId>;

public sealed record class User(UserId Id, string Name);

public sealed record class BigId : ULongId<BigId>;

[ApiController]
public sealed class IdsController : ControllerBase
{
	[HttpGet("/route/{id}")]
	public ulong Route(BigId id) =>
		id.Value;

	[HttpGet("/query")]
	public int Query(UserId? id) =>
		id?.Value ?? 0;

	[HttpPost("/form")]
	public int Form([FromForm] UserId id) =>
		id.Value;
}

public static partial class Fails
{
	[Failure("User {UserId} was not found", Kind = nameof(FailureKind.NotFound))]
	public static partial Failure UserNotFound(int userId);

	[Failure("Is {Path} locked?")]
	public static partial Failure Question(string path);

	[Failure("Unable to read {Path}.")]
	public static partial Failure Unreadable(Exception ex, string path);
}

public class SmokeTests
{
	[Fact]
	public void Maybe_And_Result_Work_With_Switch_And_Linq()
	{
		var none = M.Wrap((string?)null);
		none.AssertNone();
		M.Wrap("bob").Map(x => x.ToUpperInvariant()).AssertSome("BOB");

		var sum =
			from a in R.Wrap(1)
			from b in R.Wrap(2)
			select a + b;
		Assert.Equal(3, sum.AssertOk());

		var text = sum switch
		{
			Ok<int>(var x) => $"ok {x}",
			Failure f => f.Message
		};
		Assert.Equal("ok 3", text);
	}

	[Fact]
	public async Task Async_Extensions_Work()
	{
		var called = false;
		var result = await M.Wrap(1).AsTask().InspectNoneAsync(() => called = true);
		Assert.False(called);
		result.AssertSome(1);

		var fallback = await default(Maybe<int>).AsTask().OrElseAsync(() => M.Wrap(2));
		fallback.AssertSome(2);

		var recovered = await R.Fail<int>("x").AsTask().OrElseAsync(_ => R.Wrap(3));
		recovered.AssertOk(3);

		var changed = await R.Fail<int>("x").AsTask().MapFailureAsync(f => f.WithMessage("y"));
		changed.AssertFailure("y");

		var mapped = await R.Wrap(2).MapAsync(async x => { await Task.Yield(); return x * 2; });
		mapped.AssertOk(4);
	}

	[Fact]
	public void List_Values_Failures_And_Partition_Work()
	{
		Assert.Equal([1], new[] { M.Wrap(1), default }.Values());

		var results = new[] { R.Wrap(1), R.Fail<int>("x") };
		Assert.Equal([1], results.Values());
		Assert.Equal("x", Assert.Single(results.Failures()).Message);

		var (values, failures) = results.Partition();
		Assert.Equal([1], values);
		Assert.Single(failures);
	}

	[Fact]
	public async Task List_Collect_Stops_At_First_Failure()
	{
		Assert.Equal([1, 2], new[] { M.Wrap(1), M.Wrap(2) }.Collect().AssertSome());
		new[] { M.Wrap(1), default }.Collect().AssertNone();

		var results = new[] { R.Wrap(1), R.Fail<int>("x"), R.Fail<int>("y") };
		results.Collect().AssertFailure("x");
		(await results.Select(x => x.AsTask()).CollectAsync()).AssertFailure("x");
	}

	[Fact]
	public async Task List_FilterMap_Keeps_Some_Values()
	{
		string[] input = ["1", "x", "3"];
		Assert.Equal([1, 3], input.FilterMap(s => M.Parse<int>(s)));
		Assert.Equal([1, 3], await input.FilterMapAsync(s => M.Parse<int>(s).AsTask()));
	}

	[Fact]
	public void Parse_Reads_Any_Parsable_Type()
	{
		M.Parse<int>("42", CultureInfo.InvariantCulture).AssertSome(42);
		M.Parse<Guid>("x").AssertNone();
		R.Parse<decimal>("42.5", CultureInfo.InvariantCulture).AssertOk(42.5m);
		_ = R.Parse<int>("x").AssertFailure();
	}

	[Fact]
	public void IsSomeAnd_And_IsOkAnd_Test_The_Value()
	{
		Assert.True(M.Wrap(1).IsSomeAnd(x => x > 0));
		Assert.False(M.Wrap(1).IsSomeAnd(x => x < 0));
		Assert.False(default(Maybe<int>).IsSomeAnd(_ => true));
		Assert.True(R.Wrap(1).IsOkAnd(x => x > 0));
		Assert.False(R.Fail<int>("x").IsOkAnd(_ => true));
	}

	[Fact]
	public void IsNoneOr_And_IsFailureAnd_Test_The_Value()
	{
		Assert.True(default(Maybe<int>).IsNoneOr(_ => false));
		Assert.True(M.Wrap(1).IsNoneOr(x => x > 0));
		Assert.False(M.Wrap(1).IsNoneOr(x => x < 0));
		Assert.True(R.Fail<int>("x").IsFailureAnd(f => f.Message == "x"));
		Assert.False(R.Fail<int>("x").IsFailureAnd(_ => false));
		Assert.False(R.Wrap(1).IsFailureAnd(_ => true));
	}

	[Fact]
	public void ParseEnum_Accepts_Members_Only()
	{
		M.ParseEnum<DayOfWeek>("Monday").AssertSome(DayOfWeek.Monday);
		M.ParseEnum<DayOfWeek>("1").AssertSome(DayOfWeek.Monday);
		M.ParseEnum<DayOfWeek>("monday").AssertNone();
		M.ParseEnum<DayOfWeek>("7").AssertNone();
	}

	[Fact]
	public void R_Parse_Functions_Give_Failures_And_Read_A_Culture()
	{
		R.ParseDateOnly("2026-12-12").AssertOk(new DateOnly(2026, 12, 12));
		_ = R.ParseDateOnly("12/31/2026").AssertFailure();
		R.ParseDateOnly("12/31/2026", CultureInfo.InvariantCulture).AssertOk(new DateOnly(2026, 12, 31));
		M.ParseDateOnly("12/31/2026", CultureInfo.InvariantCulture).AssertSome(new DateOnly(2026, 12, 31));
		R.ParseEnum<DayOfWeek>("Monday").AssertOk(DayOfWeek.Monday);
		_ = R.ParseEnum<DayOfWeek>("Monday, Tuesday").AssertFailure("{Enum} cannot contain multiple values.", typeof(DayOfWeek).Name);
	}

	[Fact]
	public async Task Transpose_Swaps_Maybe_And_Result()
	{
		default(Maybe<Result<int>>).Transpose().AssertOk().AssertNone();
		M.Wrap(R.Fail<int>("x")).Transpose().AssertFailure("x");
		(await R.Fail<Maybe<int>>("x").AsTask().TransposeAsync()).AssertSome().AssertFailure("x");
	}

	[Fact]
	public void Result_ToMaybe_Drops_Failure()
	{
		R.Wrap(1).ToMaybe().AssertSome(1);
		R.Fail<int>("x").ToMaybe().AssertNone();
	}

	[Fact]
	public async Task WrapAsync_Chains_To_Maybe_And_Result()
	{
		(await 42.WrapAsync().ToMaybeAsync()).AssertSome(42);
		(await 42.WrapAsync().ToResultAsync()).AssertOk(42);
	}

	[Fact]
	public void GetValueOrNone_Works_On_Read_Only_And_Writable_Dictionaries()
	{
		var dictionary = new Dictionary<string, int> { ["a"] = 1 };
		IReadOnlyDictionary<string, int> readOnly = dictionary;
		IDictionary<string, int> writable = dictionary;

		dictionary.GetValueOrNone("a").AssertSome(1);
		readOnly.GetValueOrNone("a").AssertSome(1);
		writable.GetValueOrNone("b").AssertNone();
	}

	[Fact]
	public void Result_FailureOrNone_Keeps_Failure()
	{
		R.Wrap(1).FailureOrNone().AssertNone();
		Assert.Equal("x", R.Fail<int>("x").FailureOrNone().AssertSome().Message);
	}

	[Fact]
	public async Task Result_Filter_Uses_Chosen_Failure()
	{
		R.Wrap(5).Filter(x => x > 0, x => R.Fail("Age {Age} must be positive", x)).AssertOk(5);
		Assert.Equal("Age -1 must be positive", R.Wrap(-1).Filter(x => x > 0, x => R.Fail("Age {Age} must be positive", x)).AssertFailure().ToString());
		Assert.Equal("x", (await R.Wrap(-1).AsTask().FilterAsync(x => Task.FromResult(x > 0), x => R.Fail("x"))).AssertFailure().Message);
	}

	[Fact]
	public void Unwrap_Expect_And_Foreach_Work_As_In_Rust()
	{
		Assert.Equal(1, R.Wrap(1).Unwrap());
		var ex = Assert.Throws<Wrap.Exceptions.UnsafeUnwrapException>(() => R.Fail<int>("x").Expect("why"));
		Assert.StartsWith("why: ", ex.Message);
		foreach (var x in R.Wrap(2))
		{
			Assert.Equal(2, x);
		}

		// what replaces Unsafe().UnwrapSingle(…)
		Assert.Equal(7, M.Wrap<int[]>([7]).Bind(x => x.SingleOrNone()).Unwrap());
		Assert.Equal(7, R.Wrap<int[]>([7]).Bind(x => x.SingleOrNone().ToResult(() => R.Fail("Expected one item"))).Unwrap());
		_ = Assert.Throws<Wrap.Exceptions.UnsafeUnwrapException>(() => M.Wrap<int[]>([7, 8]).Bind(x => x.SingleOrNone()).Unwrap());
	}

	[Fact]
	public void First_Last_And_Single_Take_A_Test()
	{
		int[] list = [3, 9, 2, 8];
		list.FirstOrNone(x => x > 5).AssertSome(9);
		list.LastOrNone(x => x > 5).AssertSome(8);
		list.SingleOrNone(x => x < 3).AssertSome(2);
		list.SingleOrNone(x => x > 5).AssertNone();
		list.FirstOrNone(x => x > 10).AssertNone();
	}

	[Fact]
	public void Max_Min_And_Aggregate_Return_None_For_Empty_List()
	{
		int[] list = [3, 9, 2];
		int[] empty = [];
		list.MaxOrNone().AssertSome(9);
		list.MinOrNone().AssertSome(2);
		list.MaxByOrNone(x => -x).AssertSome(2);
		list.MinByOrNone(x => -x).AssertSome(9);
		list.AggregateOrNone((a, b) => a + b).AssertSome(14);
		empty.MaxOrNone().AssertNone();
		empty.MinOrNone().AssertNone();
		empty.MaxByOrNone(x => x).AssertNone();
		empty.MinByOrNone(x => x).AssertNone();
		empty.AggregateOrNone((a, b) => a + b).AssertNone();
	}

	[Fact]
	public void Failure_Generator_Writes_Methods()
	{
		Fails.UserNotFound(42)
			.AssertMessage("User {UserId} was not found.", 42)
			.AssertKind(FailureKind.NotFound);
		Assert.Equal("Is {Path} locked?", Fails.Question("/x").Message);

		var ex = new IOException("disk");
		var f = Fails.Unreadable(ex, "/tmp/x");
		Assert.Same(ex, f.Exception);
		Assert.Equal("Fails.Unreadable()", f.Context);
	}

	[Fact]
	public void Json_Source_Generated_Context_Round_Trips_Maybe_And_Marked_Id()
	{
		var options = new JsonSerializerOptions { TypeInfoResolver = Docs.AppJsonContext.Default };
		var product = new Docs.Product(new Docs.ProductId { Value = 7 }, M.None);

		var json = JsonSerializer.Serialize(product, options);

		Assert.Equal("""{"Id":7,"Name":null}""", json);
		Assert.Equal(product, JsonSerializer.Deserialize<Docs.Product>(json, options));
	}

	[Fact]
	public void Id_Parses_For_AspNetCore_Binding()
	{
		Assert.True(UserId.TryParse("7", null, out var id));
		Assert.Equal(7, id.Value);
		Assert.False(UserId.TryParse("x", null, out _));
	}

	[Fact]
	public async Task Mvc_Binds_Typed_Ids_With_No_Setup()
	{
		var token = TestContext.Current.CancellationToken;
		var builder = WebApplication.CreateBuilder();
		builder.Logging.ClearProviders();
		builder.WebHost.UseUrls("http://127.0.0.1:0");
		builder.Services.AddControllers();
		await using var app = builder.Build();
		app.MapControllers();
		await app.StartAsync(token);
		using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };

		Assert.Equal("18446744073709551615", await client.GetStringAsync("/route/18446744073709551615", token));
		Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/route/x", token)).StatusCode);
		Assert.Equal("7", await client.GetStringAsync("/query?id=7", token));
		Assert.Equal("0", await client.GetStringAsync("/query", token));

		using var form = new FormUrlEncodedContent([KeyValuePair.Create("id", "7")]);
		using var posted = await client.PostAsync("/form", form, token);
		Assert.Equal("7", await posted.Content.ReadAsStringAsync(token));
	}

	[Fact]
	public void Json_Round_Trips_Maybe_Id_And_Failure()
	{
		var options = new JsonSerializerOptions();
		options.Converters.AddWrapConverters();

		var json = JsonSerializer.Serialize(new { Id = new UserId { Value = 7 }, Nick = M.Wrap("b"), None = default(Maybe<string>) }, options);
		Assert.Equal("""{"Id":7,"Nick":"b","None":null}""", json);

		var back = JsonSerializer.Deserialize<Dictionary<UserId, Maybe<int>>>("""{"7":3,"8":null}""", options)!;
		back[new UserId { Value = 7 }].AssertSome(3);
		back[new UserId { Value = 8 }].AssertNone();

		var failure = JsonSerializer.Serialize(Fails.UserNotFound(1), options);
		Assert.Contains("\"Kind\":\"NotFound\"", failure, StringComparison.Ordinal);
	}

	[Fact]
	public void Json_Round_Trips_Result()
	{
		var json = JsonSerializer.Serialize(new[] { R.Wrap(42), Fails.UserNotFound(1) }, JsonSerializerOptions.Web);

		var back = JsonSerializer.Deserialize<Result<int>[]>(json, JsonSerializerOptions.Web)!;
		back[0].AssertOk(42);
		Assert.Equal(FailureKind.NotFound, back[1].AssertFailure().Kind);
	}

	[Fact]
	public void Dapper_Handler_Writes_And_Reads_Ids()
	{
		SqlMapper.AddTypeHandler(new IntIdTypeHandler<UserId>());
		using var db = new SqliteConnection("Data Source=:memory:");
		db.Open();
		_ = db.Execute("CREATE TABLE users (id INTEGER, name TEXT)");
		_ = db.Execute("INSERT INTO users VALUES (@Id, @Name)", new User(new UserId { Value = 5 }, "Ann"));

		var user = db.QuerySingle<User>("SELECT id AS Id, name AS Name FROM users");
		Assert.Equal(5, user.Id.Value);
		Assert.Equal("Ann", user.Name);
	}

	[Fact]
	public void Cache_Returns_Results_And_Does_Not_Cache_Failures()
	{
		var cache = new WrapCache<string>(new MemoryCache(new MemoryCacheOptions()));
		cache.GetOrCreate("a", () => 1).AssertOk(1);
		cache.GetOrCreate("a", () => 2).AssertOk(1);

		cache.GetOrCreate("b", () => R.Fail<int>("nope")).AssertFailure("nope");
		cache.GetOrCreate("b", () => 3).AssertOk(3);
	}

	[Fact]
	public void Logger_Logs_Failure_At_Its_Level_In_Its_Context()
	{
		var logger = new ListLogger();
		logger.Log(R.Fail("Order {Id} was not found", 7).WithContext("Orders", "Get"));

		var (level, message, scope) = Assert.Single(logger.Entries);
		Assert.Equal(LogLevel.Warning, level);
		Assert.Equal("Order 7 was not found", message);
		Assert.Equal("Orders.Get()", scope);

		logger.TryLog(R.Fail("x"));
		Assert.Equal(2, logger.Entries.Count);
	}

	[Fact]
	public void Testing_Assertions_Fail_When_They_Should()
	{
		_ = Assert.ThrowsAny<Exception>(() => M.Wrap(1).AssertNone());
		_ = Assert.ThrowsAny<Exception>(() => R.Fail<int>("x").AssertOk());
	}
}

/// <summary>
/// Records each entry with the scope open when it was written.
/// </summary>
internal sealed class ListLogger : ILogger
{
	private object? scope;

	public List<(LogLevel Level, string Message, object? Scope)> Entries { get; } =
		[];

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull
	{
		scope = state;
		return new Scope(this);
	}

	public bool IsEnabled(LogLevel logLevel) =>
		true;

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
		Entries.Add((logLevel, formatter(state, exception), scope));

	private sealed class Scope(ListLogger logger) : IDisposable
	{
		public void Dispose() =>
			logger.scope = null;
	}
}
