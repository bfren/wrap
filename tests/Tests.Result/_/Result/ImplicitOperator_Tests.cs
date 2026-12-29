// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Result_Tests;

public class ImplicitOperator_Tests
{
	public class With_Value
	{
		[Fact]
		public void Returns_Ok_With_Value()
		{
			// Arrange
			var value = Rnd.Int;

			// Act
			Result<int> result = value;

			// Assert
			result.AssertOk(value);
		}
	}

	public class With_Failure
	{
		[Fact]
		public void Returns_Failure()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);

			// Act
			Result<DateTime> result = value;

			// Assert
			result.AssertFailure();
		}
	}

	public class With_Null
	{
		[Fact]
		public void Returns_Failure()
		{
			// Arrange
			static Result<string> act() => (string)null!;

			// Act
			var result = act();

			// Assert
			result.AssertFailure();
		}
	}

	public class With_Monad
	{
		[Fact]
		public void Returns_Ok_With_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var monad = Monad<int>.Wrap(value);

			// Act
			Result<int> result = monad;

			// Assert
			result.AssertOk(value);
		}

		[Fact]
		public void Null_Returns_Failure()
		{
			// Arrange
			var monad = (Monad<int>)null!;

			// Act
			Result<int> result = monad;

			// Assert
			result.AssertFailure();
		}
	}

	// a case also converts to T here, so without its own operator it is wrapped as a value (#375)
	public class Where_T_Is_A_Base_Of_The_Case
	{
		[Fact]
		public void Ok_Assigned_To_Object()
		{
			// Arrange
			var value = Rnd.Str;
			var ok = new Ok<object>(value);

			// Act
			Result<object> result = ok;

			// Assert
			result.AssertOk(value);
		}

		[Fact]
		public void Ok_Returned()
		{
			// Arrange
			var value = Rnd.Str;
			var ok = new Ok<object>(value);
			Result<object> act() => ok;

			// Act
			var result = act();

			// Assert
			result.AssertOk(value);
		}

		[Fact]
		public void Ok_Passed_As_Argument()
		{
			// Arrange
			var value = Rnd.Str;
			var ok = new Ok<object>(value);
			static Result<object> act(Result<object> result) => result;

			// Act
			var result = act(ok);

			// Assert
			result.AssertOk(value);
		}

		[Fact]
		public void Failure_Assigned_To_Object()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);

			// Act
			Result<object> result = value;

			// Assert
			Assert.Equal(value, result.AssertFailure());
		}

		[Fact]
		public void Failure_Assigned_To_ValueType()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);

			// Act
			Result<ValueType> result = value;

			// Assert
			Assert.Equal(value, result.AssertFailure());
		}

		[Fact]
		public void Failure_Assigned_To_Interface()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);

			// Act
			Result<IEquatable<Failure>> result = value;

			// Assert
			Assert.Equal(value, result.AssertFailure());
		}

		[Fact]
		public void Failure_Returned()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);
			Result<object> act() => value;

			// Act
			var result = act();

			// Assert
			Assert.Equal(value, result.AssertFailure());
		}

		[Fact]
		public void Failure_Passed_As_Argument()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);
			static Result<object> act(Result<object> result) => result;

			// Act
			var result = act(value);

			// Assert
			Assert.Equal(value, result.AssertFailure());
		}

		[Fact]
		public void Value_Is_Still_Wrapped()
		{
			// Arrange
			var value = Rnd.Str;

			// Act
			Result<object> result = value;

			// Assert
			result.AssertOk(value);
		}
	}
}
