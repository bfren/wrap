// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap.F_Tests;

public class DisplayCulture_Tests
{
	private static readonly DateTime Date =
		new(2026, 4, 3, 14, 5, 6);

	[Fact]
	public void Is_Read_Only()
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var result = culture.IsReadOnly;

		// Assert
		Assert.True(result);
	}

	[Fact]
	public void Short_Date__Parses_Day_First()
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var result = DateTime.Parse("03/04/2026", culture);

		// Assert
		Assert.Equal(new DateTime(2026, 4, 3), result);
	}

	[Theory]
	[InlineData("d", "03/04/2026")]
	[InlineData("D", "Friday 3 April 2026")]
	[InlineData("f", "Friday 3 April 2026 14:05")]
	[InlineData("F", "Friday 3 April 2026 14:05:06")]
	[InlineData("g", "03/04/2026 14:05")]
	[InlineData("G", "03/04/2026 14:05:06")]
	[InlineData("M", "3 April")]
	[InlineData("t", "14:05")]
	[InlineData("T", "14:05:06")]
	[InlineData("Y", "April 2026")]
	[InlineData("tt", "PM")]
	public void Dates__Use_British_Patterns(string format, string expected)
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var result = Date.ToString(format, culture);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void September__Is_Sep_Not_Sept()
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var result = new DateTime(2026, 9, 1).ToString("d MMM yyyy", culture);

		// Assert
		Assert.Equal("1 Sep 2026", result);
	}

	[Fact]
	public void Week__Starts_On_Sunday_With_First_Four_Day_Week()
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var first = culture.DateTimeFormat.FirstDayOfWeek;
		var rule = culture.DateTimeFormat.CalendarWeekRule;

		// Assert
		Assert.Equal(DayOfWeek.Sunday, first);
		Assert.Equal(CalendarWeekRule.FirstFourDayWeek, rule);
	}

	[Theory]
	[InlineData("N", 1234.5, "1,234.50")]
	[InlineData("N", -1234.5, "-1,234.50")]
	[InlineData("C", 1234.5, "£1,234.50")]
	[InlineData("C", -1234.5, "-£1,234.50")]
	[InlineData("P1", 0.125, "12.5%")]
	[InlineData("P1", -0.125, "-12.5%")]
	[InlineData("P", 0.125, "12.50%")]
	public void Numbers__Use_British_Patterns(string format, double value, string expected)
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var result = value.ToString(format, culture);

		// Assert
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(double.PositiveInfinity, "Infinity")]
	[InlineData(double.NegativeInfinity, "-Infinity")]
	[InlineData(double.NaN, "NaN")]
	public void Infinity_And_NaN__Use_Invariant_Symbols(double value, string expected)
	{
		// Arrange
		var culture = F.CreateDisplayCulture();

		// Act
		var result = value.ToString(culture);

		// Assert
		Assert.Equal(expected, result);
	}
}
