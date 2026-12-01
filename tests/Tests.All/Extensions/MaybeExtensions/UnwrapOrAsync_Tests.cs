// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class UnwrapOrAsync_Tests
{
	[Fact]
	public async Task With_None_Returns_Fallback()
	{
		// Arrange
		var fallback = Rnd.Int;
		var input = default(Maybe<int>);

		// Act
		var result = await input.AsTask().UnwrapOrAsync(fallback);

		// Assert
		Assert.Equal(fallback, result);
	}

	[Fact]
	public async Task With_Some_Returns_Value()
	{
		// Arrange
		var value = Rnd.Int;
		var input = M.Wrap(value);

		// Act
		var result = await input.AsTask().UnwrapOrAsync(Rnd.Int);

		// Assert
		Assert.Equal(value, result);
	}
}
