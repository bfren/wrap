// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseEnum_Tests : Abstracts.Parse_Tests<ParseEnum_Tests.Colour>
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
	[InlineData("Red")]
	[InlineData("Green")]
	[InlineData(" Red ")]
	[InlineData("1")]
	[InlineData("2")]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, Enum.Parse<Colour>, M.ParseEnum<Colour>, M.ParseEnum<Colour>);

	[Theory]
	[InlineData("")]
	[InlineData("red")]
	[InlineData("RED")]
	[InlineData("Blue")]
	[InlineData("0")]
	[InlineData("3")]
	[InlineData("-1")]
	[InlineData("Red, Green")]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.ParseEnum<Colour>, M.ParseEnum<Colour>);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.ParseEnum<Colour>, M.ParseEnum<Colour>);

	[Theory]
	[InlineData("Read, Write")]
	[InlineData("3")]
	public void Flags_Combination_That_Is_A_Member_Returns_Some(string input)
	{
		// Act
		var r0 = M.ParseEnum<Access>(input.AsSpan());
		var r1 = M.ParseEnum<Access>(input);

		// Assert
		r0.AssertSome(Access.ReadWrite);
		r1.AssertSome(Access.ReadWrite);
	}

	[Theory]
	[InlineData("Monday, Tuesday")]
	[InlineData("Monday,Friday")]
	public void List_On_Plain_Enum_That_Combines_To_A_Member_Returns_None(string input)
	{
		// Act
		var r0 = M.ParseEnum<DayOfWeek>(input.AsSpan());
		var r1 = M.ParseEnum<DayOfWeek>(input);

		// Assert
		r0.AssertNone();
		r1.AssertNone();
	}

	[Theory]
	[InlineData("Read, Delete")]
	[InlineData("5")]
	public void Flags_Combination_That_Is_Not_A_Member_Returns_None(string input)
	{
		// Act
		var r0 = M.ParseEnum<Access>(input.AsSpan());
		var r1 = M.ParseEnum<Access>(input);

		// Assert
		r0.AssertNone();
		r1.AssertNone();
	}
}
