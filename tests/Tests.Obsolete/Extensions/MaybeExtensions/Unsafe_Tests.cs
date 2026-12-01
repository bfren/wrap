// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#pragma warning disable CS0618 // Maybe and Result Unsafe() are obsolete, removed in 3.0

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class Unsafe_Tests
{
	public class With_None
	{
		[Fact]
		public void Returns_Unsafe_With_None()
		{
			// Arrange
			var input = default(Maybe<string>);

			// Act
			var result = input.Unsafe();

			// Assert
			Assert.IsType<Unsafe<Maybe<string>, None, string>>(result);
			result.Value.AssertNone();
		}
	}

	public class With_Some
	{
		[Fact]
		public void Returns_Unsafe_With_Some()
		{
			// Arrange
			var value = Rnd.Str;
			var input = M.Wrap(value);

			// Act
			var result = input.Unsafe();

			// Assert
			Assert.IsType<Unsafe<Maybe<string>, None, string>>(result);
			result.Value.AssertSome(value);
		}
	}
}
