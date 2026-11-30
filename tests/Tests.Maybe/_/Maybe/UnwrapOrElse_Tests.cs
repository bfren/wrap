// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Maybe_Tests;

public class UnwrapOrElse_Tests
{
	public class When_None
	{
		[Fact]
		public void UnwrapOr_Returns_Fallback()
		{
			// Arrange
			var none = default(Maybe<Guid>);
			var value = Rnd.Guid;

			// Act
			var result = none.UnwrapOr(value);

			// Assert
			Assert.Equal(value, result);
		}

		[Fact]
		public void UnwrapOrElse_Returns_Value_From_GetValue()
		{
			// Arrange
			var none = default(Maybe<Guid>);
			var value = Rnd.Guid;
			var getValue = Substitute.For<Func<Guid>>();
			getValue.Invoke().Returns(value);

			// Act
			var result = none.UnwrapOrElse(getValue);

			// Assert
			Assert.Equal(value, result);
		}
	}

	public class When_Some
	{
		[Fact]
		public void Returns_Value()
		{
			// Arrange
			var expected = Rnd.Str;
			var some = M.Wrap(expected);
			var getValue = Substitute.For<Func<string>>();

			// Act
			var r0 = some.UnwrapOr(Rnd.Str);
			var r1 = some.UnwrapOrElse(getValue);

			// Assert
			Assert.Equal(expected, r0);
			Assert.Equal(expected, r1);
			getValue.DidNotReceive().Invoke();
		}
	}
}
