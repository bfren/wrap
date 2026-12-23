// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ObjectExtensions_Tests;

public class WrapAsync_Tests
{
	public class Single_Value
	{
		[Fact]
		public async Task Wraps_Value()
		{
			// Arrange
			var value = Rnd.Int;

			// Act
			var r0 = await value.WrapAsync();
			var r1 = await Task.FromResult(value).WrapAsync();

			// Assert
			Assert.Equal(value, r0.Value);
			Assert.Equal(value, r1.Value);
		}
	}

	public class Enumerable_Value
	{
		// see Wrap_Tests (#352)
		[Fact]
		public async Task Wraps_Whole_List()
		{
			// Arrange
			IEnumerable<string?> list = [Rnd.Str, null, Rnd.Str];

			// Act
			var r0 = await list.WrapAsync();
			var r1 = await Task.FromResult(list).WrapAsync();

			// Assert
			Assert.Same(list, r0.Value);
			Assert.Same(list, r1.Value);
		}
	}
}
