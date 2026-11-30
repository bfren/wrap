// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#pragma warning disable CS0618 // tests of obsolete methods, which are removed in 3.0

namespace Wrap.Result_Tests;

public class Unwrap_Tests
{
	public class With_Handlers
	{
		public class When_Failure
		{
			[Fact]
			public void Calls_Failure_Handler()
			{
				// Arrange
				var value = R.Fail(Rnd.Str);
				var failure = R.Fail<int>(value);
				var handler = Substitute.For<Action<Failure>>();

				// Act
				_ = failure.Unwrap(f => { handler(f); return Rnd.Int; });
				_ = failure.Unwrap(handler, Substitute.For<Func<int>>());

				// Assert
				handler.Received(2).Invoke(value);
			}

			[Fact]
			public void Returns_Value_From_GetValue()
			{
				// Arrange
				var failure = R.Fail<Guid>(Rnd.Str);
				var value = Rnd.Guid;
				var getValue = Substitute.For<Func<Guid>>();
				getValue.Invoke().Returns(value);

				// Act
				var r0 = failure.Unwrap(_ => getValue());
				var r1 = failure.Unwrap(Substitute.For<Action<Failure>>(), getValue);

				// Assert
				Assert.Equal(value, r0);
				Assert.Equal(value, r1);
			}
		}

		public class When_Ok
		{
			[Fact]
			public void Returns_Value()
			{
				// Arrange
				var expected = Rnd.Str;
				var value = R.Wrap(expected);

				// Act
				var result = value.Unwrap(Substitute.For<Action<Failure>>(), Substitute.For<Func<string>>());

				// Assert
				Assert.Equal(expected, result);
			}
		}
	}

	public class With_No_Fallback
	{
		[Fact]
		public void When_Failure__Throws_UnsafeUnwrapException_With_Failure()
		{
			// Arrange
			var message = Rnd.Str;
			var input = R.Fail<int>(message);

			// Act
			var result = Record.Exception(() => input.Unwrap());

			// Assert
			var ex = Assert.IsType<Exceptions.UnsafeUnwrapException>(result);
			Assert.StartsWith("Called Unwrap() on a Failure: ", ex.Message);
			Assert.Contains(message, ex.Message);
			Assert.Null(ex.InnerException);
		}

		[Fact]
		public void When_Failure_With_Exception__Keeps_It_As_Inner_Exception()
		{
			// Arrange
			var exception = new ArgumentException(Rnd.Str);
			var input = R.Fail<int>(exception);

			// Act
			var result = Record.Exception(() => input.Unwrap());

			// Assert
			Assert.Same(exception, Assert.IsType<Exceptions.UnsafeUnwrapException>(result).InnerException);
		}

		[Fact]
		public void When_Ok__Returns_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);

			// Act
			var result = input.Unwrap();

			// Assert
			Assert.Equal(value, result);
		}
	}
}
