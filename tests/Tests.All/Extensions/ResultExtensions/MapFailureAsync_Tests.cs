// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class MapFailureAsync_Tests
{
	private static (Func<Failure, Failure> fFail, Func<Failure, Task<Failure>> fFailAsync) Setup(string message)
	{
		var fFail = Substitute.For<Func<Failure, Failure>>();
		fFail.Invoke(Arg.Any<Failure>()).Returns(x => x.Arg<Failure>().WithMessage(message));

		var fFailAsync = Substitute.For<Func<Failure, Task<Failure>>>();
		fFailAsync.Invoke(Arg.Any<Failure>()).Returns(x => Task.FromResult(x.Arg<Failure>().WithMessage(message)));

		return (fFail, fFailAsync);
	}

	public class With_Failure
	{
		[Fact]
		public async Task Calls_FFail_With_Failure_And_Returns_Its_Failure()
		{
			// Arrange
			var m0 = Rnd.Str;
			var m1 = Rnd.Str;
			var input = R.Fail<int>(m0);
			var (fFail, fFailAsync) = Setup(m1);

			// Act
			var r0 = await input.MapFailureAsync(fFailAsync);
			var r1 = await input.AsTask().MapFailureAsync(fFail);
			var r2 = await input.AsTask().MapFailureAsync(fFailAsync);

			// Assert
			r0.AssertFailure(m1);
			r1.AssertFailure(m1);
			r2.AssertFailure(m1);
			fFail.Received(1).Invoke(Arg.Is<Failure>(f => f.Message == m0));
			await fFailAsync.Received(2).Invoke(Arg.Is<Failure>(f => f.Message == m0));
		}
	}

	public class With_Ok
	{
		[Fact]
		public async Task Returns_Ok_And_Does_Not_Call_FFail()
		{
			// Arrange
			var value = Rnd.Int;
			var input = R.Wrap(value);
			var (fFail, fFailAsync) = Setup(Rnd.Str);

			// Act
			var r0 = await input.MapFailureAsync(fFailAsync);
			var r1 = await input.AsTask().MapFailureAsync(fFail);
			var r2 = await input.AsTask().MapFailureAsync(fFailAsync);

			// Assert
			r0.AssertOk(value);
			r1.AssertOk(value);
			r2.AssertOk(value);
			fFail.DidNotReceiveWithAnyArgs().Invoke(default);
			await fFailAsync.DidNotReceiveWithAnyArgs().Invoke(default);
		}
	}
}
