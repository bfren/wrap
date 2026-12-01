// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class UnwrapOrAsync_Tests
{
	[Fact]
	public async Task With_Failure_Returns_Fallback()
	{
		// Arrange
		var fallback = Rnd.Int;
		var input = R.Fail<int>(Rnd.Str);

		// Act
		var result = await input.AsTask().UnwrapOrAsync(fallback);

		// Assert
		Assert.Equal(fallback, result);
	}

	[Fact]
	public async Task With_Ok_Returns_Value()
	{
		// Arrange
		var value = Rnd.Int;
		var input = R.Wrap(value);

		// Act
		var result = await input.AsTask().UnwrapOrAsync(Rnd.Int);

		// Assert
		Assert.Equal(value, result);
	}
}
