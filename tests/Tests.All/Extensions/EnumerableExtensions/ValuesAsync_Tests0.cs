// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public partial class ValuesAsync_Tests
{
	public class With_Maybe
	{
		[Fact]
		public async Task With_None_Returns_Empty()
		{
			// Arrange
			IEnumerable<Maybe<int>> list = [M.None, M.None, M.None];

			// Act
			var result = await Task.FromResult(list).ValuesAsync();

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public async Task With_Mixed_Returns_Values_Of_Some_Items_In_Order()
		{
			// Arrange
			var v0 = Rnd.Int;
			var v1 = Rnd.Int;
			IEnumerable<Maybe<int>> list = [M.None, v0, M.None, v1];

			// Act
			var result = await Task.FromResult(list).ValuesAsync();

			// Assert
			Assert.Equal([v0, v1], result);
		}
	}
}
