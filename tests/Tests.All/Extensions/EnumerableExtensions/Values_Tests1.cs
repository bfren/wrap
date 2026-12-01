// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public partial class Values_Tests
{
	public class With_Result
	{
		public class With_Failure
		{
			[Fact]
			public void Returns_Empty()
			{
				// Arrange
				IEnumerable<Result<int>> list = [R.Fail(Rnd.Str), R.Fail(Rnd.Str), R.Fail(Rnd.Str)];

				// Act
				var result = list.Values();

				// Assert
				Assert.Empty(result);
			}
		}

		public class With_Ok
		{
			[Fact]
			public void Returns_All_Values()
			{
				// Arrange
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				IEnumerable<Result<int>> list = [R.Wrap(v0), R.Wrap(v1), R.Wrap(v2)];

				// Act
				var result = list.Values();

				// Assert
				Assert.Equal([v0, v1, v2], result);
			}
		}

		public class With_Mixed
		{
			[Fact]
			public void Returns_Values_Of_Ok_Items_In_Order()
			{
				// Arrange
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				IEnumerable<Result<int>> list = [R.Fail(Rnd.Str), R.Wrap(v0), R.Fail(Rnd.Str), R.Wrap(v1)];

				// Act
				var result = list.Values();

				// Assert
				Assert.Equal([v0, v1], result);
			}
		}
	}
}
