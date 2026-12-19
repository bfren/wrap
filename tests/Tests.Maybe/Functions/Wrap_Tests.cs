// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class Wrap_Tests
{
	public class With_Null
	{
		public class Reference_Type
		{
			[Fact]
			public void Returns_None()
			{
				// Arrange

				// Act
				var result = M.Wrap<string>(null);

				// Assert
				result.AssertNone();
			}
		}

		public class Nullable_Reference_Type
		{
			[Fact]
			public void Returns_None()
			{
				// Arrange

				// Act
				var result = M.Wrap<string?>(null);

				// Assert
				result.AssertNone();
			}
		}

		public class Nullable_Value_Type
		{
			[Fact]
			public void Returns_None()
			{
				// Arrange

				// Act
				var result = M.Wrap<int?>(null);

				// Assert
				result.AssertNone();
			}
		}
	}

	// these check the annotations as well as the result: if M.Wrap stops accepting null, or infers T as string?,
	// act() gives a nullability warning, which fails CI (#332)
	public class With_Nullable_Reference
	{
		[Fact]
		public void Null_Returns_None()
		{
			// Arrange
			static Maybe<string> act(string? value) => M.Wrap(value);

			// Act
			var result = act(null);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Value_Returns_Some_With_Value()
		{
			// Arrange
			static Maybe<string> act(string? value) => M.Wrap(value);
			var value = Rnd.Str;

			// Act
			var result = act(value);

			// Assert
			result.AssertSome(value);
		}
	}

	public class With_Value
	{
		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.UIntPtr;

			// Act
			var result = M.Wrap(value);

			// Assert
			result.AssertSome(value);
		}
	}
}
