// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap.F_Tests;

public class DisplayCulture_Tests
{
	[Fact]
	public void Runs_In_Invariant_Globalization_Mode()
	{
		// Arrange

		// Act
		var result = Record.Exception(() => CultureInfo.GetCultureInfo("en-GB"));

		// Assert
		Assert.IsType<CultureNotFoundException>(result);
	}

	[Fact]
	public void Loads_And_Uses_British_Dates()
	{
		// Arrange

		// Act
		var result = DateTime.Parse("03/04/2026", F.DisplayCulture);

		// Assert
		Assert.Equal(new DateTime(2026, 4, 3), result);
	}

	[Fact]
	public void Parses_Dates_With_DisplayCulture()
	{
		// Arrange

		// Act
		var result = M.ParseDateTime("03/04/2026");

		// Assert
		Assert.Equal(new DateTime(2026, 4, 3), result.AssertSome());
	}
}
