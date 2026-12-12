// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class FailureOrNone_Tests
{
	public class With_Failure
	{
		[Fact]
		public void Returns_Some_With_Failure()
		{
			// Arrange
			var failure = R.Fail(Rnd.Str);
			Result<int> input = failure;

			// Act
			var result = input.FailureOrNone();

			// Assert
			result.AssertSome(failure);
		}

		[Fact]
		public void Ok_With_Null__Returns_Some_With_Null_Value_Failure()
		{
			// Arrange
			Result<string?> input = new Ok<string?>(null);

			// Act
			var result = input.FailureOrNone();

			// Assert
			Assert.StartsWith("Null Result value", result.AssertSome().Message);
		}

		[Fact]
		public void Default__Returns_Some_With_Default_Failure()
		{
			// Arrange
			var input = default(Result<int>);

			// Act
			var result = input.FailureOrNone();

			// Assert
			Assert.Equal("Uninitialised Failure", result.AssertSome().Message);
		}
	}

	public class With_Ok
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var input = R.Wrap(Rnd.Int);

			// Act
			var result = input.FailureOrNone();

			// Assert
			result.AssertNone();
		}
	}
}
