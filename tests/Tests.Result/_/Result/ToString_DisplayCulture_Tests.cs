// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Result_Tests;

// printing is text for people, so it follows the display culture the app sets (#232)
[Collection(nameof(DisplayCultureCollection))]
public class ToString_DisplayCulture_Tests
{
	[Fact]
	public void Uses_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = R.Wrap(1.5m).ToString();
		var ok = new Ok<decimal>(1.5m).ToString();

		// Assert
		Assert.Equal("1,5", result);
		Assert.Equal("Ok { Value = 1,5 }", ok);
	}

	[Fact]
	public void Parse__Uses_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var r0 = R.Parse<int>("~7".AsSpan());
		var r1 = R.Parse<int>("~7");

		// Assert
		r0.AssertOk(-7);
		r1.AssertOk(-7);
	}
}
