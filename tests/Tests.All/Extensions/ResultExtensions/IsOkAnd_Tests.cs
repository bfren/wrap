// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class IsOkAnd_Tests
{
	public class With_Failure
	{
		[Fact]
		public void Returns_False_And_Does_Not_Call_Test()
		{
			// Arrange
			var input = R.Fail<int>(Rnd.Str);
			var fTest = Substitute.For<Func<int, bool>>();

			// Act
			var result = input.IsOkAnd(fTest);

			// Assert
			Assert.False(result);
			fTest.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}

	public class With_Ok
	{
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void Returns_Test_Result_For_Value(bool expected)
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);
			var fTest = Substitute.For<Func<int, bool>>();
			fTest.Invoke(value).Returns(expected);

			// Act
			var result = input.IsOkAnd(fTest);

			// Assert
			Assert.Equal(expected, result);
			fTest.Received(1).Invoke(value);
		}
	}
}
