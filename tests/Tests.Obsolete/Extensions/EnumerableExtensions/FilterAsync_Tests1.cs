// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

#pragma warning disable CS0618 // tests of obsolete methods, which are removed in 3.0

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public partial class FilterAsync_Tests
{
	public class With_Failure
	{
		[Fact]
		public async Task Does_Not_Call_Predicate()
		{
			// Arrange
			IEnumerable<Result<int>> list = [R.Fail(Rnd.Str), R.Fail(Rnd.Str), R.Fail(Rnd.Str)];
			var fTest = Substitute.For<Func<int, bool>>();

			// Act
			_ = await list.FilterAsync(async x => fTest(x));
			_ = await Task.FromResult(list).FilterAsync(fTest);
			_ = await Task.FromResult(list).FilterAsync(async x => fTest(x));

			// Assert
			fTest.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<int>());
		}

		[Fact]
		public async Task Returns_Empty_List()
		{
			// Arrange
			IEnumerable<Result<int>> list = [R.Fail(Rnd.Str), R.Fail(Rnd.Str), R.Fail(Rnd.Str)];
			var fTest = Substitute.For<Func<int, bool>>();

			// Act
			var r0 = await list.FilterAsync(async x => fTest(x));
			var r1 = await Task.FromResult(list).FilterAsync(fTest);
			var r2 = await Task.FromResult(list).FilterAsync(async x => fTest(x));

			// Assert
			Assert.Empty(r0);
			Assert.Empty(r1);
			Assert.Empty(r2);
		}
	}

	public class With_Ok
	{
		public class Predicate_Returns_False
		{
			[Fact]
			public async Task Returns_Empty_List()
			{
				// Arrange
				IEnumerable<Result<int>> list = [R.Wrap(Rnd.Int), R.Wrap(Rnd.Int), R.Wrap(Rnd.Int)];
				var fTest = Substitute.For<Func<int, bool>>();
				fTest.Invoke(Arg.Any<int>()).Returns(false);

				// Act
				var r0 = await list.FilterAsync(async x => fTest(x));
				var r1 = await Task.FromResult(list).FilterAsync(fTest);
				var r2 = await Task.FromResult(list).FilterAsync(async x => fTest(x));

				// Assert
				Assert.Empty(r0);
				Assert.Empty(r1);
				Assert.Empty(r2);
			}
		}

		public class Predicate_Returns_True
		{
			[Fact]
			public async Task Returns_Matching_Values()
			{
				// Arrange
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				IEnumerable<Result<int>> list = [R.Wrap(v0), R.Wrap(v1), R.Wrap(v2)];
				var fTest = Substitute.For<Func<int, bool>>();
				fTest.Invoke(Arg.Any<int>()).Returns(true);

				// Act
				var r0 = await list.FilterAsync(async x => fTest(x));
				var r1 = await Task.FromResult(list).FilterAsync(fTest);
				var r2 = await Task.FromResult(list).FilterAsync(async x => fTest(x));

				// Assert
				Assert.Collection(r0,
					x => x.AssertOk(v0),
					x => x.AssertOk(v1),
					x => x.AssertOk(v2)
				);
				Assert.Collection(r1,
					x => x.AssertOk(v0),
					x => x.AssertOk(v1),
					x => x.AssertOk(v2)
				);
				Assert.Collection(r2,
					x => x.AssertOk(v0),
					x => x.AssertOk(v1),
					x => x.AssertOk(v2)
				);
			}
		}
	}
}
