// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class Failures_Tests
{
	public class With_Ok
	{
		[Fact]
		public void Returns_Empty()
		{
			// Arrange
			IEnumerable<Result<int>> list = [R.Wrap(Rnd.Int), R.Wrap(Rnd.Int), R.Wrap(Rnd.Int)];

			// Act
			var result = list.Failures();

			// Assert
			Assert.Empty(result);
		}
	}

	public class With_Failure
	{
		[Fact]
		public void Returns_All_Failures()
		{
			// Arrange
			var m0 = Rnd.Str;
			var m1 = Rnd.Str;
			IEnumerable<Result<int>> list = [R.Fail(m0), R.Fail(m1)];

			// Act
			var result = list.Failures();

			// Assert
			Assert.Collection(result,
				x => Assert.Equal(m0, x.Message),
				x => Assert.Equal(m1, x.Message)
			);
		}
	}

	public class With_Mixed
	{
		[Fact]
		public void Returns_Failure_Items_In_Order()
		{
			// Arrange
			var m0 = Rnd.Str;
			var m1 = Rnd.Str;
			IEnumerable<Result<int>> list = [R.Wrap(Rnd.Int), R.Fail(m0), R.Wrap(Rnd.Int), R.Fail(m1)];

			// Act
			var result = list.Failures();

			// Assert
			Assert.Collection(result,
				x => Assert.Equal(m0, x.Message),
				x => Assert.Equal(m1, x.Message)
			);
		}
	}
}
