// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public partial class Values_Tests
{
	public class With_Maybe
	{
		public class With_None
		{
			[Fact]
			public void Returns_Empty()
			{
				// Arrange
				IEnumerable<Maybe<int>> list = [M.None, M.None, M.None];

				// Act
				var result = list.Values();

				// Assert
				Assert.Empty(result);
			}
		}

		public class With_Some
		{
			[Fact]
			public void Returns_All_Values()
			{
				// Arrange
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				IEnumerable<Maybe<int>> list = [v0, v1, v2];

				// Act
				var result = list.Values();

				// Assert
				Assert.Equal([v0, v1, v2], result);
			}
		}

		public class With_Mixed
		{
			[Fact]
			public void Returns_Values_Of_Some_Items_In_Order()
			{
				// Arrange
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				IEnumerable<Maybe<int>> list = [M.None, v0, M.None, v1];

				// Act
				var result = list.Values();

				// Assert
				Assert.Equal([v0, v1], result);
			}
		}
	}
}
