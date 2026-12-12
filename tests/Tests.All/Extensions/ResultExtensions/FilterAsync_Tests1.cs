// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public partial class FilterAsync_Tests
{
	public class With_FFail
	{
		private static Func<int, Failure> SetupFail(string message)
		{
			var fFail = Substitute.For<Func<int, Failure>>();
			fFail.Invoke(Arg.Any<int>()).Returns(R.Fail(message));
			return fFail;
		}

		// every FilterAsync form that takes fFail: 3 on Result<int>, then 4 on Task<Result<int>>
		private static Func<Task<Result<int>>>[] Forms(Result<int> input, Func<int, bool> fTest, Func<int, Failure> fFail) =>
		[
			() => input.FilterAsync(fTest, async x => fFail(x)),
			() => input.FilterAsync(async x => fTest(x), fFail),
			() => input.FilterAsync(async x => fTest(x), async x => fFail(x)),
			() => input.AsTask().FilterAsync(fTest, fFail),
			() => input.AsTask().FilterAsync(fTest, async x => fFail(x)),
			() => input.AsTask().FilterAsync(async x => fTest(x), fFail),
			() => input.AsTask().FilterAsync(async x => fTest(x), async x => fFail(x))
		];

		private static Task<Result<int>[]> RunAll(Result<int> input, Func<int, bool> fTest, Func<int, Failure> fFail) =>
			Task.WhenAll(Forms(input, fTest, fFail).Select(form => form()));

		public class With_Failure
		{
			[Fact]
			public async Task Returns_Failure_And_Does_Not_Call_FTest_Or_FFail()
			{
				// Arrange
				var value = Rnd.Str;
				var input = R.Fail<int>(value);
				var fTest = Setup(false);
				var fFail = SetupFail(Rnd.Str);

				// Act
				var results = await RunAll(input, fTest, fFail);

				// Assert
				Assert.All(results, r => r.AssertFailure(value));
				fTest.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
				fFail.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
			}
		}

		public class With_Ok
		{
			public class Predicate_Returns_False
			{
				[Fact]
				public async Task Calls_FFail_With_Value_And_Returns_Its_Failure()
				{
					// Arrange
					var value = Rnd.Int;
					var message = Rnd.Str;
					var input = R.Wrap(value);
					var fTest = Setup(false);
					var fFail = SetupFail(message);

					// Act
					var results = await RunAll(input, fTest, fFail);

					// Assert
					Assert.Equal(7, results.Length);
					Assert.All(results, r => r.AssertFailure(message));
					fFail.Received(7).Invoke(value);
				}

				[Fact]
				public async Task Does_Not_Catch_Exception_From_FFail()
				{
					// Arrange
					var input = R.Wrap(Rnd.Int);
					var fTest = Setup(false);
					var fFail = Substitute.For<Func<int, Failure>>();
					fFail.Invoke(Arg.Any<int>()).Returns(_ => throw new InvalidOperationException());

					// Act
					var thrown = await Task.WhenAll(
						Forms(input, fTest, fFail).Select(form => Assert.ThrowsAsync<InvalidOperationException>(form))
					);

					// Assert
					Assert.Equal(7, thrown.Length);
				}
			}

			public class Predicate_Returns_True
			{
				[Fact]
				public async Task Returns_Ok_With_Value_And_Does_Not_Call_FFail()
				{
					// Arrange
					var value = Rnd.Int;
					var input = R.Wrap(value);
					var fTest = Setup(true);
					var fFail = SetupFail(Rnd.Str);

					// Act
					var results = await RunAll(input, fTest, fFail);

					// Assert
					Assert.All(results, r => r.AssertOk(value));
					fTest.Received(7).Invoke(value);
					fFail.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
				}
			}
		}
	}
}
