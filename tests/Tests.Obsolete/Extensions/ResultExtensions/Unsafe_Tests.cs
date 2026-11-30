// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#pragma warning disable CS0618 // Maybe and Result Unsafe() are obsolete, removed in 3.0

namespace Wrap.Extensions.ResultExtensions_Tests;

public class Unsafe_Tests
{
	public class With_Failure
	{
		[Fact]
		public async Task Returns_Failure_Value()
		{
			// Arrange
			var input = R.Fail<int>(Rnd.Str);

			// Act
			var r0 = input.Unsafe();
			var r1 = await input.AsTask().Unsafe();

			// Assert
			Assert.Equal(input, r0.Value);
			Assert.Equal(input, r1.Value);
		}
	}

	public class With_Ok
	{
		[Fact]
		public async Task Returns_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);

			// Act
			var r0 = input.Unsafe();
			var r1 = await input.AsTask().Unsafe();

			// Assert
			Assert.Equal(input, r0.Value);
			Assert.Equal(input, r1.Value);
		}
	}
}
