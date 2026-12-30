// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap.Functions_Tests;

// text that can't be parsed is wrong input, so code that acts on the kind can tell it from a server error (#379)
public class ParseFailure_Kind_Tests
{
	private static void AssertInvalid<T>(Result<T> result) =>
		_ = result.AssertFailure().AssertKind(FailureKind.Invalid);

	[Fact]
	public void Parse__Is_Invalid()
	{
		AssertInvalid(R.Parse<int>("x"));
		AssertInvalid(R.Parse<int>("x".AsSpan()));
		AssertInvalid(R.Parse<int>("x", CultureInfo.InvariantCulture));
		AssertInvalid(R.Parse<int>("x".AsSpan(), CultureInfo.InvariantCulture));
	}

	[Fact]
	public void Parse__Null_Input__Is_Invalid() =>
		AssertInvalid(R.Parse<int>(null));

	[Fact]
	public void ParseDateOnly__Is_Invalid()
	{
		AssertInvalid(R.ParseDateOnly("x"));
		AssertInvalid(R.ParseDateOnly("x".AsSpan()));
	}

	[Fact]
	public void ParseDateTime__Is_Invalid()
	{
		AssertInvalid(R.ParseDateTime("x"));
		AssertInvalid(R.ParseDateTime("x".AsSpan()));
	}

	[Fact]
	public void ParseDateTimeOffset__Is_Invalid()
	{
		AssertInvalid(R.ParseDateTimeOffset("x"));
		AssertInvalid(R.ParseDateTimeOffset("x".AsSpan()));
	}

	[Fact]
	public void ParseTimeOnly__Is_Invalid()
	{
		AssertInvalid(R.ParseTimeOnly("x"));
		AssertInvalid(R.ParseTimeOnly("x".AsSpan()));
	}

	[Fact]
	public void ParseEnum__Not_A_Member__Is_Invalid()
	{
		AssertInvalid(R.ParseEnum<DayOfWeek>("x"));
		AssertInvalid(R.ParseEnum<DayOfWeek>("x".AsSpan()));
	}

	[Fact]
	public void ParseEnum__List_On_Plain_Enum__Is_Invalid()
	{
		AssertInvalid(R.ParseEnum<DayOfWeek>("Monday, Tuesday"));
		AssertInvalid(R.ParseEnum<DayOfWeek>("Monday, Tuesday".AsSpan()));
	}
}
