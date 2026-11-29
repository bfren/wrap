// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class OrElse_Tests
{
	public class With_Failure
	{
		[Fact]
		public void Calls_FFail_With_Failure()
		{
			// Arrange
			var message = Rnd.Str;
			var input = R.Fail<string>(message);
			var fFail = Substitute.For<Func<Failure, Result<string>>>();

			// Act
			_ = input.OrElse(fFail);

			// Assert
			fFail.Received().Invoke(Arg.Is<Failure>(f => f.Message == message));
		}

		[Fact]
		public void Returns_Ok_From_FFail()
		{
			// Arrange
			var input = R.Fail<string>(Rnd.Str);
			var value = Rnd.Str;

			// Act
			var result = input.OrElse(_ => R.Wrap(value));

			// Assert
			result.AssertOk(value);
		}

		[Fact]
		public void Returns_Failure_From_FFail()
		{
			// Arrange
			var input = R.Fail<string>(Rnd.Str);
			var message = Rnd.Str;

			// Act
			var result = input.OrElse(_ => R.Fail<string>(message));

			// Assert
			result.AssertFailure(message);
		}

		[Fact]
		public void Value_From_FFail_Becomes_Ok()
		{
			// Arrange
			var message = Rnd.Str;
			var input = R.Fail<string>(message);

			// Act
			var result = input.OrElse(f => f.Message);

			// Assert
			result.AssertOk(message);
		}
	}

	public class With_Ok
	{
		[Fact]
		public void Does_Not_Call_FFail()
		{
			// Arrange
			var input = R.Wrap(Rnd.Str);
			var fFail = Substitute.For<Func<Failure, Result<string>>>();

			// Act
			_ = input.OrElse(fFail);

			// Assert
			fFail.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<Failure>());
		}

		[Fact]
		public void Returns_Original_Value()
		{
			// Arrange
			var value = Rnd.Str;
			var input = R.Wrap(value);

			// Act
			var result = input.OrElse(_ => R.Wrap(Rnd.Str));

			// Assert
			result.AssertOk(value);
		}
	}
}
