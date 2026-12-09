// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Maybe_Tests;

// printing is text for people, and M.Parse* reads what people type, so both follow the display culture the app
// sets (#232)
[Collection(nameof(DisplayCultureCollection))]
public class ToString_DisplayCulture_Tests
{
	[Fact]
	public void Uses_DefaultCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var maybe = M.Wrap(1.5m).ToString();
		var some = new Some<decimal>(1.5m).ToString();

		// Assert
		Assert.Equal("1,5", maybe);
		Assert.Equal("Some { Value = 1,5 }", some);
	}

	[Theory]
	[InlineData("1,5", 1.5)]
	[InlineData("1.500", 1500)]
	public void ParseDecimal__Uses_DefaultCulture(string input, double expected)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = M.ParseDecimal(input);

		// Assert
		result.AssertSome((decimal)expected);
	}

	[Fact]
	public void ParseInt32__Uses_DefaultCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = M.ParseInt32("~7");

		// Assert
		result.AssertSome(-7);
	}
}
