// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class MaxOrNone_Tests
{
	public class With_Empty_List
	{
		[Fact]
		public void Of_Value_Type__Returns_None()
		{
			// Arrange
			var list = Array.Empty<int>();

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Of_Reference_Type__Returns_None()
		{
			// Arrange
			var list = Array.Empty<string>();

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertNone();
		}
	}

	public class With_Values
	{
		[Fact]
		public void Returns_Largest_Value()
		{
			// Arrange
			var list = new[] { 3, 9, 2, 7 };

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertSome(9);
		}

		[Fact]
		public void Returns_First_Of_Equal_Largest_Values()
		{
			// Arrange
			var first = new Item(9, Rnd.Str);
			var list = new[] { new Item(3, Rnd.Str), first, new Item(9, Rnd.Str), new Item(2, Rnd.Str) };

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertSome(first);
		}

		[Fact]
		public void Reads_List_Once()
		{
			// Arrange
			var list = Substitute.For<IEnumerable<int>>();
			list.GetEnumerator().Returns(_ => ((IEnumerable<int>)[3, 9, 2]).GetEnumerator());

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertSome(9);
			list.Received(1).GetEnumerator();
		}
	}

	public class With_Null_Values
	{
		[Theory]
		[InlineData(new[] { null, "b", null, "a" }, "b")]
		[InlineData(new[] { "b", null }, "b")]
		[InlineData(new[] { "a", null, "c", null }, "c")]
		public void Ignores_Null_Values(string?[] list, string expected)
		{
			// Arrange

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertSome(expected);
		}

		[Fact]
		public void All_Null__Returns_None()
		{
			// Arrange
			var list = new string?[] { null, null };

			// Act
			var result = list.MaxOrNone();

			// Assert
			result.AssertNone();
		}
	}

	private sealed record class Item(int Key, string Name) : IComparable<Item>
	{
		public int CompareTo(Item? other) =>
			other is null ? 1 : Key.CompareTo(other.Key);
	}
}
