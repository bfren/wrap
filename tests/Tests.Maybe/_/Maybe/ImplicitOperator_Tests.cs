// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Maybe_Tests;

public class ImplicitOperator_Tests
{
	public class With_Value
	{
		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.Int;

			// Act
			Maybe<int> result = value;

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
			var value = M.None;

			// Act
			Maybe<DateTime> result = value;

			// Assert
			result.AssertNone();
		}
	}

	// these check the annotation as well as the result: if the operator stops accepting null, act() gives a
	// nullability warning, which fails CI (#332)
	public class With_Nullable_Reference
	{
		[Fact]
		public void Null_Returns_None()
		{
			// Arrange
			static Maybe<string> act(string? value) => value;

			// Act
			var result = act(null);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Value_Returns_Some_With_Value()
		{
			// Arrange
			static Maybe<string> act(string? value) => value;
			var value = Rnd.Str;

			// Act
			var result = act(value);

			// Assert
			result.AssertSome(value);
		}
	}

	public class With_Monad
	{
		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var monad = Monad<int>.Wrap(value);

			// Act
			Maybe<int> result = monad;

			// Assert
			result.AssertSome(value);
		}

		// checks the annotation too, as With_Nullable_Reference does (#332)
		[Fact]
		public void Null_Returns_None()
		{
			// Arrange
			static Maybe<int> act(Monad<int>? monad) => monad;

			// Act
			var result = act(null);

			// Assert
			result.AssertNone();
		}
	}

	// a case also converts to T here, so without its own operator it is wrapped as a value (#375)
	public class Where_T_Is_A_Base_Of_The_Case
	{
		[Fact]
		public void Some_Assigned_To_Object()
		{
			// Arrange
			var value = Rnd.Str;
			var some = new Some<object>(value);

			// Act
			Maybe<object> result = some;

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Some_Returned()
		{
			// Arrange
			var value = Rnd.Str;
			var some = new Some<object>(value);
			Maybe<object> act() => some;

			// Act
			var result = act();

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Some_Passed_As_Argument()
		{
			// Arrange
			var value = Rnd.Str;
			var some = new Some<object>(value);
			static Maybe<object> act(Maybe<object> maybe) => maybe;

			// Act
			var result = act(some);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void None_Assigned_To_Object()
		{
			// Arrange
			var value = M.None;

			// Act
			Maybe<object> result = value;

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void None_Assigned_To_ValueType()
		{
			// Arrange
			var value = M.None;

			// Act
			Maybe<ValueType> result = value;

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void None_Assigned_To_Interface()
		{
			// Arrange
			var value = M.None;

			// Act
			Maybe<IEquatable<None>> result = value;

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void None_Returned()
		{
			// Arrange
			var value = M.None;
			Maybe<object> act() => value;

			// Act
			var result = act();

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void None_Passed_As_Argument()
		{
			// Arrange
			var value = M.None;
			static Maybe<object> act(Maybe<object> maybe) => maybe;

			// Act
			var result = act(value);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Value_Is_Still_Wrapped()
		{
			// Arrange
			var value = Rnd.Str;

			// Act
			Maybe<object> result = value;

			// Assert
			result.AssertSome(value);
		}
	}
}
