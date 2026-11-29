// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class OrElseAsync_Tests
{
	private static (Func<Failure, Task<Result<string>>> fFailAsync, Func<Failure, Result<string>> fFailSync) Setup(Result<string> fallback)
	{
		var fFailAsync = Substitute.For<Func<Failure, Task<Result<string>>>>();
		fFailAsync.Invoke(Arg.Any<Failure>()).Returns(Task.FromResult(fallback));

		var fFailSync = Substitute.For<Func<Failure, Result<string>>>();
		fFailSync.Invoke(Arg.Any<Failure>()).Returns(fallback);

		return (fFailAsync, fFailSync);
	}

	public class With_Failure
	{
		[Fact]
		public async Task Calls_FFail_With_Failure()
		{
			// Arrange
			var message = Rnd.Str;
			var input = R.Fail<string>(message);
			var (fFailAsync, fFailSync) = Setup(R.Wrap(Rnd.Str));

			// Act
			_ = await input.OrElseAsync(fFailAsync);
			_ = await input.AsTask().OrElseAsync(fFailSync);
			_ = await input.AsTask().OrElseAsync(fFailAsync);

			// Assert
			await fFailAsync.Received(2).Invoke(Arg.Is<Failure>(f => f.Message == message));
			fFailSync.Received().Invoke(Arg.Is<Failure>(f => f.Message == message));
		}

		[Fact]
		public async Task Returns_Ok_From_FFail()
		{
			// Arrange
			var input = R.Fail<string>(Rnd.Str);
			var value = Rnd.Str;
			var (fFailAsync, fFailSync) = Setup(R.Wrap(value));

			// Act
			var r0 = await input.OrElseAsync(fFailAsync);
			var r1 = await input.AsTask().OrElseAsync(fFailSync);
			var r2 = await input.AsTask().OrElseAsync(fFailAsync);

			// Assert
			r0.AssertOk(value);
			r1.AssertOk(value);
			r2.AssertOk(value);
		}

		[Fact]
		public async Task Returns_Failure_From_FFail()
		{
			// Arrange
			var input = R.Fail<string>(Rnd.Str);
			var message = Rnd.Str;
			var (fFailAsync, fFailSync) = Setup(R.Fail<string>(message));

			// Act
			var r0 = await input.OrElseAsync(fFailAsync);
			var r1 = await input.AsTask().OrElseAsync(fFailSync);
			var r2 = await input.AsTask().OrElseAsync(fFailAsync);

			// Assert
			r0.AssertFailure(message);
			r1.AssertFailure(message);
			r2.AssertFailure(message);
		}
	}

	public class With_Ok
	{
		[Fact]
		public async Task Does_Not_Call_FFail()
		{
			// Arrange
			var input = R.Wrap(Rnd.Str);
			var (fFailAsync, fFailSync) = Setup(R.Wrap(Rnd.Str));

			// Act
			_ = await input.OrElseAsync(fFailAsync);
			_ = await input.AsTask().OrElseAsync(fFailSync);
			_ = await input.AsTask().OrElseAsync(fFailAsync);

			// Assert
			await fFailAsync.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<Failure>());
			fFailSync.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<Failure>());
		}

		[Fact]
		public async Task Returns_Original_Value()
		{
			// Arrange
			var value = Rnd.Str;
			var input = R.Wrap(value);
			var (fFailAsync, fFailSync) = Setup(R.Wrap(Rnd.Str));

			// Act
			var r0 = await input.OrElseAsync(fFailAsync);
			var r1 = await input.AsTask().OrElseAsync(fFailSync);
			var r2 = await input.AsTask().OrElseAsync(fFailAsync);

			// Assert
			r0.AssertOk(value);
			r1.AssertOk(value);
			r2.AssertOk(value);
		}
	}
}
