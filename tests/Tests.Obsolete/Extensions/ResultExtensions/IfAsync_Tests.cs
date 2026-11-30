// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#pragma warning disable CS0618 // tests of obsolete methods, which are removed in 3.0

namespace Wrap.Extensions.ResultExtensions_Tests;

public class IfAsync_Tests
{
	private static (Func<string, bool> fTest, Func<string, Result<int>> fTrue, Func<string, Result<int>> fFalse) Setup(bool predicateReturn)
	{
		var fTest = Substitute.For<Func<string, bool>>();
		fTest.Invoke(Arg.Any<string>()).Returns(predicateReturn);
		var fTrue = Substitute.For<Func<string, Result<int>>>();
		var fFalse = Substitute.For<Func<string, Result<int>>>();
		return (fTest, fTrue, fFalse);
	}

	public class With_Failure
	{
		[Fact]
		public async Task Returns_Failure()
		{
			// Arrange
			var value = Rnd.Str;
			var input = R.Fail<string>(value);
			var (fTest, fTrue, fFalse) = Setup(true);

			// Act
			var r0 = await input.IfAsync(fTest, async x => fTrue(x), async x => fFalse(x));
			var r1 = await input.IfAsync(fTest, async x => fTrue(x), fFalse);
			var r2 = await input.IfAsync(fTest, fTrue, async x => fFalse(x));
			var r3 = await input.AsTask().IfAsync(fTest, fTrue, fFalse);
			var r4 = await input.AsTask().IfAsync(fTest, async x => fTrue(x), fFalse);
			var r5 = await input.AsTask().IfAsync(fTest, fTrue, async x => fFalse(x));
			var r6 = await input.AsTask().IfAsync(fTest, async x => fTrue(x), async x => fFalse(x));

			// Assert
			r0.AssertFailure(value);
			r1.AssertFailure(value);
			r2.AssertFailure(value);
			r3.AssertFailure(value);
			r4.AssertFailure(value);
			r5.AssertFailure(value);
			r6.AssertFailure(value);
		}
	}

	public class With_Ok
	{
		public class Predicate_Returns_False
		{
			[Fact]
			public async Task Returns_fFalse_Result()
			{
				// Arrange
				var value = Rnd.Int;
				var input = R.Wrap(Rnd.Str);
				var (fTest, fTrue, fFalse) = Setup(false);
				fFalse.Invoke(Arg.Any<string>()).Returns(value);

				// Act
				var r0 = await input.IfAsync(fTest, async x => fTrue(x), async x => fFalse(x));
				var r1 = await input.IfAsync(fTest, async x => fTrue(x), fFalse);
				var r2 = await input.IfAsync(fTest, fTrue, async x => fFalse(x));
				var r3 = await input.AsTask().IfAsync(fTest, fTrue, fFalse);
				var r4 = await input.AsTask().IfAsync(fTest, async x => fTrue(x), fFalse);
				var r5 = await input.AsTask().IfAsync(fTest, fTrue, async x => fFalse(x));
				var r6 = await input.AsTask().IfAsync(fTest, async x => fTrue(x), async x => fFalse(x));

				// Assert
				r0.AssertOk(value);
				r1.AssertOk(value);
				r2.AssertOk(value);
				r3.AssertOk(value);
				r4.AssertOk(value);
				r5.AssertOk(value);
				r6.AssertOk(value);
			}
		}

		public class Predicate_Returns_True
		{
			[Fact]
			public async Task Returns_fTrue_Result()
			{
				// Arrange
				var value = Rnd.Int;
				var input = R.Wrap(Rnd.Str);
				var (fTest, fTrue, fFalse) = Setup(true);
				fTrue.Invoke(Arg.Any<string>()).Returns(value);

				// Act
				var r0 = await input.IfAsync(fTest, async x => fTrue(x), async x => fFalse(x));
				var r1 = await input.IfAsync(fTest, async x => fTrue(x), fFalse);
				var r2 = await input.IfAsync(fTest, fTrue, async x => fFalse(x));
				var r3 = await input.AsTask().IfAsync(fTest, fTrue, fFalse);
				var r4 = await input.AsTask().IfAsync(fTest, async x => fTrue(x), fFalse);
				var r5 = await input.AsTask().IfAsync(fTest, fTrue, async x => fFalse(x));
				var r6 = await input.AsTask().IfAsync(fTest, async x => fTrue(x), async x => fFalse(x));

				// Assert
				r0.AssertOk(value);
				r1.AssertOk(value);
				r2.AssertOk(value);
				r3.AssertOk(value);
				r4.AssertOk(value);
				r5.AssertOk(value);
				r6.AssertOk(value);
			}
		}
	}

	// Act-if-true special case
	public class Act_If_True
	{
		public class Predicate_Returns_False
		{
			[Fact]
			public async Task Returns_Original_Value()
			{
				// Arrange
				var value = Rnd.Int;
				var input = R.Wrap(value);
				var fTest = Substitute.For<Func<int, bool>>();
				fTest.Invoke(Arg.Any<int>()).Returns(false);
				var fThen = Substitute.For<Func<int, Result<int>>>();
				var fThenAsync = Substitute.For<Func<int, Task<Result<int>>>>();

				// Act
				var r0 = await input.IfAsync(fTest, fThenAsync);
				var r1 = await input.AsTask().IfAsync(fTest, fThen);
				var r2 = await input.AsTask().IfAsync(fTest, fThenAsync);

				// Assert
				r0.AssertOk(value);
				r1.AssertOk(value);
				r2.AssertOk(value);
			}
		}

		public class Predicate_Returns_True
		{
			[Fact]
			public async Task Returns_fThen_Result()
			{
				// Arrange
				var value = Rnd.Int;
				var input = R.Wrap(Rnd.Int);
				var fTest = Substitute.For<Func<int, bool>>();
				fTest.Invoke(Arg.Any<int>()).Returns(true);
				var fThen = Substitute.For<Func<int, Result<int>>>();
				fThen.Invoke(Arg.Any<int>()).Returns(value);
				var fThenAsync = Substitute.For<Func<int, Task<Result<int>>>>();
				fThenAsync.Invoke(Arg.Any<int>()).Returns(Task.FromResult<Result<int>>(value));

				// Act
				var r0 = await input.IfAsync(fTest, fThenAsync);
				var r1 = await input.AsTask().IfAsync(fTest, fThen);
				var r2 = await input.AsTask().IfAsync(fTest, fThenAsync);

				// Assert
				r0.AssertOk(value);
				r1.AssertOk(value);
				r2.AssertOk(value);
			}
		}
	}
}
