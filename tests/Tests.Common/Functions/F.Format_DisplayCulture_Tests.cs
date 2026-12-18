// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.F_Tests;

// F.Format writes text for people, so it follows the display culture the app sets (#232)
[Collection(nameof(DisplayCultureCollection))]
public class Format_DisplayCulture_Tests
{
	[Theory]
	[InlineData("{0}", 1.5, "1,5")]
	[InlineData("{0:0.00}", 1.5, "1,50")]
	[InlineData("{0:N0}", 1500, "1.500")]
	public void Uses_DisplayCulture(string format, double value, string expected)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = F.Format(format, (decimal)value);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Named_Placeholder__Uses_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = F.Format("{A:0.00}", new { A = 1.5m });

		// Assert
		Assert.Equal("1,50", result);
	}

	[Fact]
	public void List_Items__Use_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = F.Format("{A}", new { A = new List<decimal> { 1.5m, 2.5m } });

		// Assert
		Assert.Equal("[1,5, 2,5]", result);
	}
}

// Monad printing is text for people, so it follows the display culture the app sets (#232)
[Collection(nameof(DisplayCultureCollection))]
public class Monad_ToString_DisplayCulture_Tests
{
	[Fact]
	public void Uses_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = new Price().ToString();

		// Assert
		Assert.Equal("Price { Value = 1,5 }", result);
	}

	public sealed record class Price() : Monad<Price, decimal>(1.5m);
}
