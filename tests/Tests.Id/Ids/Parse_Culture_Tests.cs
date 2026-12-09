// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Ids.Parse_Tests;

// IDs come from routes, query strings and the database, so they must read the same whatever display culture the app
// sets (#232)
[Collection(nameof(DisplayCultureCollection))]
public class Parse_Culture_Tests
{
	[Fact]
	public void TryParse__Ignores_DefaultCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var ok = IntTestId.TryParse("-7", null, out var id);

		// Assert
		Assert.True(ok);
		Assert.Equal(-7, id!.Value);
	}

	[Fact]
	public void TryParse_Span__Ignores_DefaultCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var ok = LongTestId.TryParse("-7".AsSpan(), null, out var id);

		// Assert
		Assert.True(ok);
		Assert.Equal(-7L, id!.Value);
	}

	[Fact]
	public void Parse__Ignores_DefaultCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = IntTestId.Parse("-7", null);

		// Assert
		Assert.Equal(-7, result.Value);
	}

	[Theory]
	[InlineData("1000")]
	[InlineData("+1000")]
	public void Whole_Number__Reads_The_Same_In_Any_DefaultCulture(string input)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var ok = ULongTestId.TryParse(input, null, out var id);

		// Assert
		Assert.True(ok);
		Assert.Equal(1000UL, id!.Value);
	}

	[Theory]
	[InlineData("1,000")]
	[InlineData("1.000")]
	[InlineData("~7")]
	public void Text_In_DefaultCulture_Format__Returns_False(string input)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var ok = IntTestId.TryParse(input, null, out var id);

		// Assert
		Assert.False(ok);
		Assert.Null(id);
	}
}
