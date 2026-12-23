// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text.Json;
using AotSmoke;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Caching.Memory;
using Wrap;
using Wrap.Caching;
using Wrap.Dapper;
using Wrap.Extensions;

// Each check calls the packed packages as a native AOT app would and returns false on a wrong answer
(string Name, Func<bool> Check)[] checks =
[
	("Maybe round trips through a source-generated JSON context", () =>
	{
		var product = new Product(ProductId.Wrap(7), M.Wrap("Pen"), default);
		var json = JsonSerializer.Serialize(product, AotJsonContext.Default.Product);
		return json == """{"Id":7,"Name":"Pen","Colour":null}"""
			&& JsonSerializer.Deserialize(json, AotJsonContext.Default.Product) == product;
	}),
	("Failure serialises through a source-generated JSON context", () =>
		JsonSerializer.Serialize(new Failure("Not found."), AotJsonContext.Default.Failure).Contains("\"Message\":\"Not found.\"", StringComparison.Ordinal)
	),
	("Result round trips through a source-generated JSON context", () =>
	{
		var ok = JsonSerializer.Serialize(R.Wrap(42), AotJsonContext.Default.ResultInt32);
		var failure = JsonSerializer.Serialize(R.Fail<int>("Not found."), AotJsonContext.Default.ResultInt32);
		return ok == """{"Value":42}"""
			&& JsonSerializer.Deserialize(ok, AotJsonContext.Default.ResultInt32) is Ok<int>(42)
			&& JsonSerializer.Deserialize(failure, AotJsonContext.Default.ResultInt32) is Failure { Message: "Not found." };
	}),
	("Failure read from JSON can be written again", () =>
	{
		var json = JsonSerializer.Serialize(R.Fail<int>("Order {Id}", 5), AotJsonContext.Default.ResultInt32);
		var back = JsonSerializer.Deserialize(json, AotJsonContext.Default.ResultInt32);
		return JsonSerializer.Serialize(back, AotJsonContext.Default.ResultInt32) == json;
	}),
	("Typed ID parses with the invariant culture", () =>
		ProductId.Parse("42", null).Value == 42 && !ProductId.TryParse("4x", null, out _)
	),
	("Result chains with Bind and Map", () =>
		R.Wrap(20).Bind(x => R.Wrap(x + 1)).Map(x => x * 2) is Ok<int>(42)
	),
	("WrapAsync chains to a Maybe and a Result", () =>
		42.WrapAsync().ToMaybeAsync().GetAwaiter().GetResult() is Some<int>(42)
			&& 42.WrapAsync().ToResultAsync().GetAwaiter().GetResult() is Ok<int>(42)
	),
	("F.Format reads named properties", () =>
		F.Format("{Name} costs {Cost}", new Price("Pen", 2)) == "Pen costs 2"
	),
	("WrapCache stores and returns a value", () =>
	{
		using var memory = new MemoryCache(new MemoryCacheOptions());
		var cache = new WrapCache<string>(memory);
		return cache.GetOrCreate("p", () => 3).Map(x => x + 1) is Ok<int>(4)
			&& cache.GetValue<int>("p") is Ok<int>(3);
	}),
	("Id.Dapper handler writes and reads an ID", () =>
	{
		var handler = new IntIdTypeHandler<ProductId>();
		using var command = new SqliteCommand();
		var parameter = command.CreateParameter();
		handler.SetValue(parameter, ProductId.Wrap(5));
		return parameter.Value is 5 && handler.Parse(9L).Value == 9;
	})
];

var failed = checks.Where(c => !Run(c.Check)).Select(c => c.Name).ToList();
failed.ForEach(f => Console.Error.WriteLine($"FAILED: {f}"));
Console.WriteLine($"{checks.Length - failed.Count} of {checks.Length} AOT checks passed.");
return failed.Count == 0 ? 0 : 1;

static bool Run(Func<bool> check)
{
	try
	{
		return check();
	}
	catch (Exception e)
	{
		Console.Error.WriteLine(e);
		return false;
	}
}
