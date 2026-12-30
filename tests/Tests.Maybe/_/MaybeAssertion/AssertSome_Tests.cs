// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Xunit.Sdk;

namespace Wrap.Testing.MaybeAssertionExtensions_Tests;

public class AssertSome_Tests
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
		var result = M.Wrap(value).AssertSome(expected);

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
		void act() => M.Wrap(value).AssertSome(value + 1);

		// Assert
		_ = Assert.Throws<EqualException>(act);
	}

	[Fact]
	public void None__Throws_IsTypeException()
	{
		// Arrange
		var maybe = default(Maybe<int>);

		// Act
		void act() => maybe.AssertSome(Rnd.Int);

		// Assert
		_ = Assert.Throws<IsTypeException>(act);
	}
}
