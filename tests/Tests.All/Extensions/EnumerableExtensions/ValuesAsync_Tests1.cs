// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public partial class ValuesAsync_Tests
{
	public class With_Result
	{
		[Fact]
		public async Task With_Failure_Returns_Empty()
		{
			// Arrange
			IEnumerable<Result<int>> list = [R.Fail(Rnd.Str), R.Fail(Rnd.Str), R.Fail(Rnd.Str)];

			// Act
			var result = await Task.FromResult(list).ValuesAsync();

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public async Task With_Mixed_Returns_Values_Of_Ok_Items_In_Order()
		{
			// Arrange
			var v0 = Rnd.Int;
			var v1 = Rnd.Int;
			IEnumerable<Result<int>> list = [R.Fail(Rnd.Str), R.Wrap(v0), R.Fail(Rnd.Str), R.Wrap(v1)];

			// Act
			var result = await Task.FromResult(list).ValuesAsync();

			// Assert
			Assert.Equal([v0, v1], result);
		}
	}
}
