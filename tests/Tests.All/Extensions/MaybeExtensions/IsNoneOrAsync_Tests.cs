// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class IsNoneOrAsync_Tests
{
	public class With_None
	{
		[Fact]
		public async Task Returns_True_And_Does_Not_Call_Test()
		{
			// Arrange
			var input = default(Maybe<int>);
			var fTest = Substitute.For<Func<int, bool>>();
			var fTestAsync = Substitute.For<Func<int, Task<bool>>>();

			// Act
			var r0 = await input.IsNoneOrAsync(fTestAsync);
			var r1 = await input.AsTask().IsNoneOrAsync(fTest);
			var r2 = await input.AsTask().IsNoneOrAsync(fTestAsync);

			// Assert
			Assert.True(r0);
			Assert.True(r1);
			Assert.True(r2);
			fTest.DidNotReceiveWithAnyArgs().Invoke(default);
			await fTestAsync.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}

	public class With_Some
	{
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public async Task Returns_Test_Result_For_Value(bool expected)
		{
			// Arrange
			var value = Rnd.Int;
			var input = M.Wrap(value);
			var fTest = Substitute.For<Func<int, bool>>();
			fTest.Invoke(value).Returns(expected);
			var fTestAsync = Substitute.For<Func<int, Task<bool>>>();
			fTestAsync.Invoke(value).Returns(expected);

			// Act
			var r0 = await input.IsNoneOrAsync(fTestAsync);
			var r1 = await input.AsTask().IsNoneOrAsync(fTest);
			var r2 = await input.AsTask().IsNoneOrAsync(fTestAsync);

			// Assert
			Assert.Equal(expected, r0);
			Assert.Equal(expected, r1);
			Assert.Equal(expected, r2);
			fTest.Received(1).Invoke(value);
			await fTestAsync.Received(2).Invoke(value);
		}
	}
}
