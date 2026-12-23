// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ObjectExtensions_Tests;

public class Wrap_Tests
{
	public class Single_Value
	{
		[Fact]
		public void Wraps_Value()
		{
			// Arrange
			var value = Rnd.Int;

			// Act
			var result = value.Wrap();

			// Assert
			Assert.Equal(value, result.Value);
		}
	}

	public class Enumerable_Value
	{
		// a form for IEnumerable<T> that wraps each item would make the result depend on the variable's declared type,
		// and would drop null items with no sign (#352)
		[Fact]
		public void Wraps_Whole_List()
		{
			// Arrange
			IEnumerable<string?> list = [Rnd.Str, null, Rnd.Str];

			// Act
			var result = list.Wrap();

			// Assert
			Assert.Same(list, result.Value);
		}
	}
}
