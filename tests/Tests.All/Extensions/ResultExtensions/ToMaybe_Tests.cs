// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class ToMaybe_Tests
{
	public class With_Failure
	{
		[Fact]
		public void Calls_Handler()
		{
			// Arrange
			var input = R.Fail<int>(Rnd.Str);
			var handler = Substitute.For<Action<Failure>>();

			// Act
			_ = input.ToMaybe(handler);

			// Assert
			handler.ReceivedWithAnyArgs(1).Invoke(Arg.Any<Failure>());
		}

		[Fact]
		public void Returns_None()
		{
			// Arrange
			var input = R.Fail<int>(Rnd.Str);

			// Act
			var result = input.ToMaybe(_ => { });

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void No_Handler__Returns_None()
		{
			// Arrange
			var input = R.Fail<int>(Rnd.Str);

			// Act
			var result = input.ToMaybe();

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Handler_Returning_T__Still_Returns_None()
		{
			// Arrange
			var input = R.Fail<string>(Rnd.Str);
			static string log(Failure f) =>
				f.Message;

			// Act
			var result = input.ToMaybe(f => log(f));

			// Assert
			result.AssertNone();
		}
	}

	public class With_Ok
	{
		[Fact]
		public void Does_Not_Call_Handler()
		{
			// Arrange
			var input = R.Wrap(Rnd.Int);
			var handler = Substitute.For<Action<Failure>>();

			// Act
			_ = input.ToMaybe(handler);

			// Assert
			handler.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<Failure>());
		}

		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);

			// Act
			var result = input.ToMaybe(_ => { });

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void No_Handler__Returns_Some_With_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);

			// Act
			var result = input.ToMaybe();

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void No_Handler__Null_Value__Returns_None()
		{
			// Arrange
			Result<string?> input = new Ok<string?>(null);

			// Act
			var result = input.ToMaybe();

			// Assert
			result.AssertNone();
		}
	}
}
