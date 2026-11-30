// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Exceptions;

namespace Wrap.Maybe_Tests;

public class Expect_Tests
{
	public class When_None
	{
		[Fact]
		public void Throws_UnsafeUnwrapException_With_Message()
		{
			// Arrange
			var message = Rnd.Str;
			var input = default(Maybe<int>);

			// Act
			var result = Record.Exception(() => input.Expect(message));

			// Assert
			Assert.Equal(message, Assert.IsType<UnsafeUnwrapException>(result).Message);
		}
	}

	public class When_Some
	{
		[Fact]
		public void Returns_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = M.Wrap(value);

			// Act
			var result = input.Expect(Rnd.Str);

			// Assert
			Assert.Equal(value, result);
		}
	}
}
