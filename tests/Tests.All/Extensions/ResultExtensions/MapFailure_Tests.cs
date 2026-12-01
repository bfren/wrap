// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class MapFailure_Tests
{
	public class With_Failure
	{
		[Fact]
		public void Calls_FFail_With_Failure_And_Returns_Its_Failure()
		{
			// Arrange
			var m0 = Rnd.Str;
			var m1 = Rnd.Str;
			var input = R.Fail<int>(m0);
			var fFail = Substitute.For<Func<Failure, Failure>>();
			fFail.Invoke(Arg.Any<Failure>()).Returns(x => x.Arg<Failure>().WithMessage(m1));

			// Act
			var result = input.MapFailure(fFail);

			// Assert
			fFail.Received(1).Invoke(Arg.Is<Failure>(f => f.Message == m0));
			result.AssertFailure(m1);
		}
	}

	public class With_Ok
	{
		[Fact]
		public void Returns_Ok_And_Does_Not_Call_FFail()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);
			var fFail = Substitute.For<Func<Failure, Failure>>();

			// Act
			var result = input.MapFailure(fFail);

			// Assert
			result.AssertOk(value);
			fFail.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}
}
