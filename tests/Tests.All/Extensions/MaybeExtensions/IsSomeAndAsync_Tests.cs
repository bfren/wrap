// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class IsSomeAndAsync_Tests
{
	public class With_None
	{
		[Fact]
		public async Task Returns_False_And_Does_Not_Call_Test()
		{
			// Arrange
			var input = default(Maybe<int>);
			var fTest = Substitute.For<Func<int, bool>>();
			var fTestAsync = Substitute.For<Func<int, Task<bool>>>();

			// Act
			var r0 = await input.IsSomeAndAsync(fTestAsync);
			var r1 = await input.AsTask().IsSomeAndAsync(fTest);
			var r2 = await input.AsTask().IsSomeAndAsync(fTestAsync);

			// Assert
			Assert.False(r0);
			Assert.False(r1);
			Assert.False(r2);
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
			var r0 = await input.IsSomeAndAsync(fTestAsync);
			var r1 = await input.AsTask().IsSomeAndAsync(fTest);
			var r2 = await input.AsTask().IsSomeAndAsync(fTestAsync);

			// Assert
			Assert.Equal(expected, r0);
			Assert.Equal(expected, r1);
			Assert.Equal(expected, r2);
			fTest.Received(1).Invoke(value);
			await fTestAsync.Received(2).Invoke(value);
		}
	}
}
