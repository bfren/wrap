// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text.Json;

namespace Wrap.Functions_Tests;

// System.Text.Json won't write a Type, so the failure's arguments hold the type's name (#298)
public class ParseFailure_Json_Tests
{
	private static void AssertArgs<T>(Result<T> result, params string?[] expected)
	{
		// Act
		var json = JsonSerializer.Serialize(result.AssertFailure());
		_ = JsonSerializer.Serialize(result);

		// Assert
		using var document = JsonDocument.Parse(json);
		var args = document.RootElement.GetProperty(nameof(Failure.Args)).EnumerateArray().Select(x => x.GetString());
		Assert.Equal(expected, args);
	}

	[Fact]
	public void Parse__Can_Be_Serialised()
	{
		AssertArgs(R.Parse<int>("x"), "x", "Int32");
		AssertArgs(R.Parse<int>("x".AsSpan()), "x", "Int32");
		AssertArgs(R.Parse<int>(null), null, "Int32");
	}

	[Fact]
	public void Parse_Date_And_Time__Can_Be_Serialised()
	{
		AssertArgs(R.ParseDateOnly("x"), "x", "DateOnly");
		AssertArgs(R.ParseDateTime("x"), "x", "DateTime");
		AssertArgs(R.ParseDateTimeOffset("x"), "x", "DateTimeOffset");
		AssertArgs(R.ParseTimeOnly("x"), "x", "TimeOnly");
	}

	[Fact]
	public void ParseEnum__Not_A_Member__Can_Be_Serialised()
	{
		AssertArgs(R.ParseEnum<DayOfWeek>("x"), "x", "DayOfWeek");
		AssertArgs(R.ParseEnum<DayOfWeek>("x".AsSpan()), "x", "DayOfWeek");
	}

	[Fact]
	public void ParseEnum__List_On_Plain_Enum__Can_Be_Serialised()
	{
		AssertArgs(R.ParseEnum<DayOfWeek>("Monday, Tuesday"), "DayOfWeek");
		AssertArgs(R.ParseEnum<DayOfWeek>("Monday, Tuesday".AsSpan()), "DayOfWeek");
	}
}
