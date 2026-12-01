// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class IsSomeAnd_Tests
{
	public class With_None
	{
		[Fact]
		public void Returns_False_And_Does_Not_Call_Test()
		{
			// Arrange
			var input = default(Maybe<int>);
			var fTest = Substitute.For<Func<int, bool>>();

			// Act
			var result = input.IsSomeAnd(fTest);

			// Assert
			Assert.False(result);
			fTest.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}

	public class With_Some
	{
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void Returns_Test_Result_For_Value(bool expected)
		{
			// Arrange
			var value = Rnd.Int;
			var input = M.Wrap(value);
			var fTest = Substitute.For<Func<int, bool>>();
			fTest.Invoke(value).Returns(expected);

			// Act
			var result = input.IsSomeAnd(fTest);

			// Assert
			Assert.Equal(expected, result);
			fTest.Received(1).Invoke(value);
		}
	}
}
