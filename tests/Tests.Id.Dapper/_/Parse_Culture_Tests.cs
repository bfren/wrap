// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Ids;

namespace Wrap.Dapper.Culture_Tests;

// database text must read the same whatever display culture the app sets, so a bad value is rejected rather than
// read as a different ID (#232)
[Collection(nameof(DisplayCultureCollection))]
public class Parse_Culture_Tests
{
	[Theory]
	[InlineData("42.5")]
	[InlineData(" 42.5 ")]
	public void Text_Not_Whole__Throws_OverflowException(string input)
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var handler = new IntIdTypeHandler<TestIntId>();

		// Act
		var result = Record.Exception(() => handler.Parse(input));

		// Assert
		var ex = Assert.IsType<OverflowException>(result);
		Assert.Contains("is not a whole number that fits in", ex.Message);
	}

	[Theory]
	[InlineData("1,000", 1000)]
	[InlineData("42.0", 42)]
	[InlineData("-42", -42)]
	public void Whole_Text_Number__Returns_Id(string input, int expected)
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var handler = new IntIdTypeHandler<TestIntId>();

		// Act
		var result = handler.Parse(input);

		// Assert
		Assert.Equal(expected, result.Value);
	}

	[Fact]
	public void Text_In_DisplayCulture__Int__Throws_FormatException()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var handler = new IntIdTypeHandler<TestIntId>();

		// Act
		var result = Record.Exception(() => handler.Parse("~42"));

		// Assert
		Assert.IsType<FormatException>(result);
	}

	[Fact]
	public void Text_In_DisplayCulture__Long__Throws_FormatException()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var handler = new LongIdTypeHandler<TestLongId>();

		// Act
		var result = Record.Exception(() => handler.Parse("~42"));

		// Assert
		Assert.IsType<FormatException>(result);
	}

	[Fact]
	public void Negative_Text__Unsigned__Throws_OverflowException()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var handler = new ULongIdTypeHandler<TestULongId>();

		// Act
		var result = Record.Exception(() => handler.Parse("-1"));

		// Assert
		var ex = Assert.IsType<OverflowException>(result);
		Assert.Contains("is not a whole number that fits in", ex.Message);
	}

	[Fact]
	public void Other_Types__Pass_Invariant_String_To_Parse()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var parse = Substitute.For<Func<string?, Maybe<int>>>();

		// Act
		_ = IntegerIdValue.Convert(42.5, parse);

		// Assert
		parse.Received(1).Invoke("42.5");
	}

	public sealed record class TestIntId : IntId<TestIntId>;

	public sealed record class TestLongId : LongId<TestLongId>;

	public sealed record class TestULongId : ULongId<TestULongId>;
}
