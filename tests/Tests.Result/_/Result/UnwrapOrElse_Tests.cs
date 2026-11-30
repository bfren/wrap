// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Result_Tests;

public class UnwrapOrElse_Tests
{
	public class When_Failure
	{
		[Fact]
		public void UnwrapOr_Returns_Fallback()
		{
			// Arrange
			var failure = R.Fail<Guid>(Rnd.Str);
			var value = Rnd.Guid;

			// Act
			var result = failure.UnwrapOr(value);

			// Assert
			Assert.Equal(value, result);
		}

		[Fact]
		public void UnwrapOrElse_Calls_Handler_With_Failure()
		{
			// Arrange
			var value = R.Fail(Rnd.Str);
			var failure = R.Fail<int>(value);
			var handler = Substitute.For<Func<Failure, int>>();

			// Act
			_ = failure.UnwrapOrElse(handler);

			// Assert
			handler.Received(1).Invoke(value);
		}

		[Fact]
		public void UnwrapOrElse_Returns_Value_From_Handler()
		{
			// Arrange
			var failure = R.Fail<Guid>(Rnd.Str);
			var value = Rnd.Guid;

			// Act
			var result = failure.UnwrapOrElse(_ => value);

			// Assert
			Assert.Equal(value, result);
		}
	}

	public class When_Ok
	{
		[Fact]
		public void Returns_Value()
		{
			// Arrange
			var expected = Rnd.Str;
			var ok = R.Wrap(expected);
			var handler = Substitute.For<Func<Failure, string>>();

			// Act
			var r0 = ok.UnwrapOr(Rnd.Str);
			var r1 = ok.UnwrapOrElse(handler);

			// Assert
			Assert.Equal(expected, r0);
			Assert.Equal(expected, r1);
			handler.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}
}
