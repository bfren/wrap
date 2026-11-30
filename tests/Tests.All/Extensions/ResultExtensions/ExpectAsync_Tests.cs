// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Exceptions;

namespace Wrap.Extensions.ResultExtensions_Tests;

public class ExpectAsync_Tests
{
	[Fact]
	public async Task Without_Value__Throws_UnsafeUnwrapException_Starting_With_Message()
	{
		// Arrange
		var message = Rnd.Str;
		var input = R.Fail<int>(Rnd.Str).AsTask();

		// Act
		var result = await Record.ExceptionAsync(() => input.ExpectAsync(message));

		// Assert
		Assert.StartsWith(message, Assert.IsType<UnsafeUnwrapException>(result).Message);
	}

	[Fact]
	public async Task With_Value__Returns_Value()
	{
		// Arrange
		var value = Rnd.Int;
		var input = R.Wrap(value).AsTask();

		// Act
		var result = await input.ExpectAsync(Rnd.Str);

		// Assert
		Assert.Equal(value, result);
	}
}
