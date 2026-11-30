// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Maybe_Tests;

public class Unwrap_Tests
{
	public class With_No_Fallback
	{
		[Fact]
		public void When_None__Throws_UnsafeUnwrapException()
		{
			// Arrange
			var input = default(Maybe<int>);

			// Act
			var result = Record.Exception(() => input.Unwrap());

			// Assert
			var ex = Assert.IsType<Exceptions.UnsafeUnwrapException>(result);
			Assert.Equal("Called Unwrap() on None.", ex.Message);
			Assert.Null(ex.InnerException);
		}

		[Fact]
		public void When_Some__Returns_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = M.Wrap(value);

			// Act
			var result = input.Unwrap();

			// Assert
			Assert.Equal(value, result);
		}
	}
}
