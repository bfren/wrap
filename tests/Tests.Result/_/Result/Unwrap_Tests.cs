// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Result_Tests;

public class Unwrap_Tests
{
	public class With_No_Fallback
	{
		[Fact]
		public void When_Failure__Throws_UnsafeUnwrapException_With_Failure()
		{
			// Arrange
			var message = Rnd.Str;
			var input = R.Fail<int>(message);

			// Act
			var result = Record.Exception(() => input.Unwrap());

			// Assert
			var ex = Assert.IsType<Exceptions.UnsafeUnwrapException>(result);
			Assert.StartsWith("Called Unwrap() on a Failure: ", ex.Message);
			Assert.Contains(message, ex.Message);
			Assert.Null(ex.InnerException);
		}

		[Fact]
		public void When_Failure_With_Exception__Keeps_It_As_Inner_Exception()
		{
			// Arrange
			var exception = new ArgumentException(Rnd.Str);
			var input = R.Fail<int>(exception);

			// Act
			var result = Record.Exception(() => input.Unwrap());

			// Assert
			Assert.Same(exception, Assert.IsType<Exceptions.UnsafeUnwrapException>(result).InnerException);
		}

		[Fact]
		public void When_Ok__Returns_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);

			// Act
			var result = input.Unwrap();

			// Assert
			Assert.Equal(value, result);
		}
	}
}
