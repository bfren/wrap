// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class FailureOrNoneAsync_Tests
{
	public class With_Failure
	{
		[Fact]
		public async Task Returns_Some_With_Failure()
		{
			// Arrange
			var failure = R.Fail(Rnd.Str);
			var input = R.Fail<int>(failure).AsTask();

			// Act
			var result = await input.FailureOrNoneAsync();

			// Assert
			result.AssertSome(failure);
		}
	}

	public class With_Ok
	{
		[Fact]
		public async Task Returns_None()
		{
			// Arrange
			var input = R.Wrap(Rnd.Int).AsTask();

			// Act
			var result = await input.FailureOrNoneAsync();

			// Assert
			result.AssertNone();
		}
	}
}
