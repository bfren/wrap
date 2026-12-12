// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class IsFailureAnd_Tests
{
	public class With_Ok
	{
		[Fact]
		public void Returns_False_And_Does_Not_Call_Test()
		{
			// Arrange
			var input = R.Wrap(Rnd.Int);
			var fTest = Substitute.For<Func<Failure, bool>>();

			// Act
			var result = input.IsFailureAnd(fTest);

			// Assert
			Assert.False(result);
			fTest.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}

	public class With_Failure
	{
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void Returns_Test_Result_For_Failure(bool expected)
		{
			// Arrange
			var failure = R.Fail(Rnd.Str);
			var input = R.Fail<int>(failure);
			var fTest = Substitute.For<Func<Failure, bool>>();
			fTest.Invoke(failure).Returns(expected);

			// Act
			var result = input.IsFailureAnd(fTest);

			// Assert
			Assert.Equal(expected, result);
			fTest.Received(1).Invoke(failure);
		}
	}
}
