// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseEnum_Tests
{
	public enum Colour
	{
		Red = 1,
		Green = 2
	}

	[Flags]
	public enum Access
	{
		None = 0,
		Read = 1,
		Write = 2,
		ReadWrite = Read | Write,
		Delete = 4
	}

	[Theory]
	[InlineData("Red", Colour.Red)]
	[InlineData("Green", Colour.Green)]
	[InlineData(" Red ", Colour.Red)]
	[InlineData("1", Colour.Red)]
	[InlineData("2", Colour.Green)]
	public void Member__Returns_Ok_With_Member(string input, Colour expected)
	{
		// Act
		var r0 = R.ParseEnum<Colour>(input.AsSpan());
		var r1 = R.ParseEnum<Colour>(input);

		// Assert
		r0.AssertOk(expected);
		r1.AssertOk(expected);
	}

	[Theory]
	[InlineData("")]
	[InlineData("red")]
	[InlineData("RED")]
	[InlineData("Blue")]
	[InlineData("0")]
	[InlineData("3")]
	[InlineData("-1")]
	public void Not_A_Member__Returns_Failure(string input)
	{
		// Act
		var r0 = R.ParseEnum<Colour>(input.AsSpan());
		var r1 = R.ParseEnum<Colour>(input);

		// Assert
		_ = r0.AssertFailure("'{Value}' is not defined in {Enum}.", input, typeof(Colour).Name);
		_ = r1.AssertFailure("'{Value}' is not defined in {Enum}.", input, typeof(Colour).Name);
	}

	[Fact]
	public void Null__Returns_Failure()
	{
		// Arrange
		string? input = null;

		// Act
		var r0 = R.ParseEnum<Colour>(input.AsSpan());
		var r1 = R.ParseEnum<Colour>(input);

		// Assert
		_ = r0.AssertFailure("'{Value}' is not defined in {Enum}.", string.Empty, typeof(Colour).Name);
		_ = r1.AssertFailure("'{Value}' is not defined in {Enum}.", null, typeof(Colour).Name);
	}

	[Theory]
	[InlineData("Sunday, Saturday")]
	[InlineData("Monday, Tuesday")]
	[InlineData("Monday,Friday")]
	public void List_On_Plain_Enum__Returns_Failure(string input)
	{
		// Act
		var r0 = R.ParseEnum<DayOfWeek>(input.AsSpan());
		var r1 = R.ParseEnum<DayOfWeek>(input);

		// Assert
		_ = r0.AssertFailure("{Enum} cannot contain multiple values.", typeof(DayOfWeek).Name);
		_ = r1.AssertFailure("{Enum} cannot contain multiple values.", typeof(DayOfWeek).Name);
	}

	[Theory]
	[InlineData("Read, Write")]
	[InlineData("3")]
	public void Flags_Combination_That_Is_A_Member__Returns_Ok(string input)
	{
		// Act
		var r0 = R.ParseEnum<Access>(input.AsSpan());
		var r1 = R.ParseEnum<Access>(input);

		// Assert
		r0.AssertOk(Access.ReadWrite);
		r1.AssertOk(Access.ReadWrite);
	}

	[Theory]
	[InlineData("Read, Delete")]
	[InlineData("5")]
	public void Flags_Combination_That_Is_Not_A_Member__Returns_Failure(string input)
	{
		// Act
		var r0 = R.ParseEnum<Access>(input.AsSpan());
		var r1 = R.ParseEnum<Access>(input);

		// Assert
		_ = r0.AssertFailure("'{Value}' is not defined in {Enum}.", input, typeof(Access).Name);
		_ = r1.AssertFailure("'{Value}' is not defined in {Enum}.", input, typeof(Access).Name);
	}
}
