// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Xunit.Sdk;

namespace Wrap.Testing.ResultAssertionExtensions_Tests;

public class AssertOk_Tests
{
	public sealed record class Item(int Id);

	[Fact]
	public void Expected_Matches__Returns_Wrapped_Value()
	{
		// Arrange
		var id = Rnd.Int;
		var value = new Item(id);
		var expected = new Item(id);

		// Act
		var result = R.Wrap(value).AssertOk(expected);

		// Assert
		// the two are equal, so only the reference shows which one came back (#380)
		Assert.Same(value, result);
	}

	[Fact]
	public void Expected_Differs__Throws_EqualException()
	{
		// Arrange
		var value = Rnd.Int;

		// Act
		void act() => R.Wrap(value).AssertOk(value + 1);

		// Assert
		_ = Assert.Throws<EqualException>(act);
	}

	[Fact]
	public void Failure__Throws_IsTypeException()
	{
		// Arrange
		var failure = R.Fail<int>(Rnd.Str);

		// Act
		void act() => failure.AssertOk(Rnd.Int);

		// Assert
		_ = Assert.Throws<IsTypeException>(act);
	}
}
