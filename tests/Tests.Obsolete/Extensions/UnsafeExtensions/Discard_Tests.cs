// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#pragma warning disable CS0618 // Maybe and Result Unsafe() are obsolete, removed in 3.0

namespace Wrap.Extensions.UnsafeExtensions_Tests;

public class Discard_Tests
{
	public class With_Left
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var failure = R.Fail<int>(Rnd.Str).Unsafe();

			// Act
			var result = failure.Discard();

			// Assert
			result.AssertNone();
		}
	}

	public class With_Right
	{
		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var wrapped = R.Wrap(value).Unsafe();

			// Act
			var result = wrapped.Discard();

			// Assert
			result.AssertSome(value);
		}
	}

	public class With_None
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var none = M.Wrap<int?>(null).Unsafe();

			// Act
			var result = none.Discard();

			// Assert
			result.AssertNone();
		}
	}

	public class With_Some
	{
		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var some = M.Wrap(value).Unsafe();

			// Act
			var result = some.Discard();

			// Assert
			result.AssertSome(value);
		}
	}
}
