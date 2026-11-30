// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Exceptions;

namespace Wrap.Result_Tests;

public class Expect_Tests
{
	public class When_Failure
	{
		[Fact]
		public void Throws_UnsafeUnwrapException_With_Message_Then_Failure()
		{
			// Arrange
			var message = Rnd.Str;
			var failure = Rnd.Str;
			var input = R.Fail<int>(failure);

			// Act
			var result = Record.Exception(() => input.Expect(message));

			// Assert
			var ex = Assert.IsType<UnsafeUnwrapException>(result);
			Assert.StartsWith(message + ": ", ex.Message);
			Assert.Contains(failure, ex.Message);
		}

		[Fact]
		public void With_Exception__Keeps_It_As_Inner_Exception()
		{
			// Arrange
			var exception = new ArgumentException(Rnd.Str);
			var input = R.Fail<int>(exception);

			// Act
			var result = Record.Exception(() => input.Expect(Rnd.Str));

			// Assert
			Assert.Same(exception, Assert.IsType<UnsafeUnwrapException>(result).InnerException);
		}
	}

	public class When_Ok
	{
		[Fact]
		public void Returns_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);

			// Act
			var result = input.Expect(Rnd.Str);

			// Assert
			Assert.Equal(value, result);
		}
	}
}
