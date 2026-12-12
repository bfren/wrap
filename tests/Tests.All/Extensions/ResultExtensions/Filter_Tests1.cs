// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public partial class Filter_Tests
{
	public class With_FFail
	{
		private static Func<int, Failure> SetupFail(string message)
		{
			var fFail = Substitute.For<Func<int, Failure>>();
			fFail.Invoke(Arg.Any<int>()).Returns(R.Fail(message));
			return fFail;
		}

		public class With_Failure
		{
			[Fact]
			public void Returns_Failure_And_Does_Not_Call_FTest_Or_FFail()
			{
				// Arrange
				var value = Rnd.Str;
				var input = R.Fail<int>(value);
				var fTest = Setup(false);
				var fFail = SetupFail(Rnd.Str);

				// Act
				var result = input.Filter(fTest, fFail);

				// Assert
				result.AssertFailure(value);
				fTest.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
				fFail.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
			}
		}

		public class With_Ok
		{
			public class Predicate_Returns_False
			{
				[Fact]
				public void Calls_FFail_With_Value_And_Returns_Its_Failure()
				{
					// Arrange
					var value = Rnd.Int;
					var message = Rnd.Str;
					var input = R.Wrap(value);
					var fTest = Setup(false);
					var fFail = SetupFail(message);

					// Act
					var result = input.Filter(fTest, fFail);

					// Assert
					result.AssertFailure(message);
					fFail.Received(1).Invoke(value);
				}

				[Fact]
				public void Does_Not_Catch_Exception_From_FFail()
				{
					// Arrange
					var input = R.Wrap(Rnd.Int);
					var fTest = Setup(false);
					var fFail = Substitute.For<Func<int, Failure>>();
					fFail.Invoke(Arg.Any<int>()).Returns(_ => throw new InvalidOperationException());

					// Act
					// a block body, so the lambda is an Action: Result<int> is a struct, so Func<Result<int>> isn't a Func<object>
					var action = () => { _ = input.Filter(fTest, fFail); };

					// Assert
					_ = Assert.Throws<InvalidOperationException>(action);
				}
			}

			public class Predicate_Returns_True
			{
				[Fact]
				public void Returns_Ok_With_Value_And_Does_Not_Call_FFail()
				{
					// Arrange
					var value = Rnd.Int;
					var input = R.Wrap(value);
					var fTest = Setup(true);
					var fFail = SetupFail(Rnd.Str);

					// Act
					var result = input.Filter(fTest, fFail);

					// Assert
					result.AssertOk(value);
					fTest.Received(1).Invoke(value);
					fFail.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
				}
			}
		}
	}
}
