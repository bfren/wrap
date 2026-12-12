// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class IsFailureAndAsync_Tests
{
	public class With_Ok
	{
		[Fact]
		public async Task Returns_False_And_Does_Not_Call_Test()
		{
			// Arrange
			var input = R.Wrap(Rnd.Int);
			var fTest = Substitute.For<Func<Failure, bool>>();
			var fTestAsync = Substitute.For<Func<Failure, Task<bool>>>();

			// Act
			var r0 = await input.IsFailureAndAsync(fTestAsync);
			var r1 = await input.AsTask().IsFailureAndAsync(fTest);
			var r2 = await input.AsTask().IsFailureAndAsync(fTestAsync);

			// Assert
			Assert.False(r0);
			Assert.False(r1);
			Assert.False(r2);
			fTest.DidNotReceiveWithAnyArgs().Invoke(default);
			await fTestAsync.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}

	public class With_Failure
	{
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public async Task Returns_Test_Result_For_Failure(bool expected)
		{
			// Arrange
			var failure = R.Fail(Rnd.Str);
			var input = R.Fail<int>(failure);
			var fTest = Substitute.For<Func<Failure, bool>>();
			fTest.Invoke(failure).Returns(expected);
			var fTestAsync = Substitute.For<Func<Failure, Task<bool>>>();
			fTestAsync.Invoke(failure).Returns(expected);

			// Act
			var r0 = await input.IsFailureAndAsync(fTestAsync);
			var r1 = await input.AsTask().IsFailureAndAsync(fTest);
			var r2 = await input.AsTask().IsFailureAndAsync(fTestAsync);

			// Assert
			Assert.Equal(expected, r0);
			Assert.Equal(expected, r1);
			Assert.Equal(expected, r2);
			fTest.Received(1).Invoke(failure);
			await fTestAsync.Received(2).Invoke(failure);
		}
	}
}
