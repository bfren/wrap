// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class Collect_Tests
{
	public class With_Maybe
	{
		[Fact]
		public void With_Empty_List_Returns_Some_Empty()
		{
			// Arrange
			IEnumerable<Maybe<int>> list = [];

			// Act
			var result = list.Collect();

			// Assert
			Assert.Empty(result.AssertSome());
		}

		[Fact]
		public void With_All_Some_Returns_Some_With_Values_In_Order()
		{
			// Arrange
			var v0 = Rnd.Int;
			var v1 = Rnd.Int;
			var v2 = Rnd.Int;
			IEnumerable<Maybe<int>> list = [v0, v1, v2];

			// Act
			var result = list.Collect();

			// Assert
			Assert.Equal([v0, v1, v2], result.AssertSome());
		}

		[Fact]
		public void With_None_Returns_None_And_Stops_Reading()
		{
			// Arrange
			var read = 0;
			IEnumerable<Maybe<int>> list = [Rnd.Int, M.None, Rnd.Int];

			// Act
			var result = list.Select(x => { read++; return x; }).Collect();

			// Assert
			result.AssertNone();
			Assert.Equal(2, read);
		}
	}

	public class With_Result
	{
		[Fact]
		public void With_Empty_List_Returns_Ok_Empty()
		{
			// Arrange
			IEnumerable<Result<int>> list = [];

			// Act
			var result = list.Collect();

			// Assert
			Assert.Empty(result.AssertOk());
		}

		[Fact]
		public void With_All_Ok_Returns_Ok_With_Values_In_Order()
		{
			// Arrange
			var v0 = Rnd.Int;
			var v1 = Rnd.Int;
			var v2 = Rnd.Int;
			IEnumerable<Result<int>> list = [v0, v1, v2];

			// Act
			var result = list.Collect();

			// Assert
			Assert.Equal([v0, v1, v2], result.AssertOk());
		}

		[Fact]
		public void With_Failure_Returns_First_Failure_And_Stops_Reading()
		{
			// Arrange
			var read = 0;
			var m0 = Rnd.Str;
			var m1 = Rnd.Str;
			IEnumerable<Result<int>> list = [Rnd.Int, R.Fail<int>(m0), R.Fail<int>(m1), Rnd.Int];

			// Act
			var result = list.Select(x => { read++; return x; }).Collect();

			// Assert
			result.AssertFailure(m0);
			Assert.Equal(2, read);
		}
	}
}
