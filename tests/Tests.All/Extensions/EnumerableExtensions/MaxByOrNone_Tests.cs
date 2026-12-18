// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class MaxByOrNone_Tests
{
	public class With_Empty_List
	{
		[Fact]
		public void Of_Value_Type__Returns_None()
		{
			// Arrange
			var list = Array.Empty<int>();

			// Act
			var result = list.MaxByOrNone(x => x);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Of_Reference_Type__Returns_None()
		{
			// Arrange
			var list = Array.Empty<string>();

			// Act
			var result = list.MaxByOrNone(x => x.Length);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Null_List
	{
		[Fact]
		public void Throws_ArgumentNullException()
		{
			// Arrange
			IEnumerable<int> list = null!;

			// Act
			var result = Record.Exception(() => list.MaxByOrNone(x => x));

			// Assert
			Assert.IsType<ArgumentNullException>(result);
		}
	}

	public class With_Values
	{
		[Fact]
		public void Calls_F_Once_For_Each_Value()
		{
			// Arrange
			var list = new[] { "pear", null, "fig", "banana", "kiwi" };
			var calls = new List<string?>();

			// Act
			_ = list.MaxByOrNone(x =>
			{
				calls.Add(x);
				return x!.Length;
			});

			// Assert
			Assert.Equal(["pear", "fig", "banana", "kiwi"], calls);
		}

		[Fact]
		public void Returns_Value_With_Largest_Key()
		{
			// Arrange
			var list = new[] { "pear", "fig", "banana", "kiwi" };

			// Act
			var result = list.MaxByOrNone(x => x.Length);

			// Assert
			result.AssertSome("banana");
		}

		[Fact]
		public void Returns_First_Of_Values_With_Equal_Largest_Key()
		{
			// Arrange
			var list = new[] { "fig", "pear", "kiwi", "plum" };

			// Act
			var result = list.MaxByOrNone(x => x.Length);

			// Assert
			result.AssertSome("pear");
		}

		[Fact]
		public void Reads_List_Once()
		{
			// Arrange
			var list = Substitute.For<IEnumerable<int>>();
			list.GetEnumerator().Returns(_ => ((IEnumerable<int>)[3, 9, 2]).GetEnumerator());

			// Act
			var result = list.MaxByOrNone(x => -x);

			// Assert
			result.AssertSome(2);
			list.Received(1).GetEnumerator();
		}
	}

	public class With_Null_Keys
	{
		[Fact]
		public void Treats_Null_Key_As_Smallest()
		{
			// Arrange
			var list = new (string Name, string? Key)[] { ("a", "x"), ("b", null), ("c", "y") };

			// Act
			var result = list.MaxByOrNone(x => x.Key);

			// Assert
			result.AssertSome(("c", "y"));
		}

		[Fact]
		public void All_Null__Returns_First_Value()
		{
			// Arrange
			var list = new (string Name, string? Key)[] { ("a", null), ("b", null) };

			// Act
			var result = list.MaxByOrNone(x => x.Key);

			// Assert
			result.AssertSome(("a", null));
		}
	}

	public class With_Null_Values
	{
		[Fact]
		public void Skips_Null_Values__Does_Not_Pass_Null_To_F()
		{
			// Arrange
			var list = new[] { "zz", null, "a" };

			// Act
			var result = list.MaxByOrNone(x => x!.Length);

			// Assert
			result.AssertSome("zz");
		}

		[Fact]
		public void Skips_Null_Value_With_Largest_Key()
		{
			// Arrange
			var list = new[] { "zz", null, "a" };

			// Act
			var result = list.MaxByOrNone(x => x?.Length ?? 99);

			// Assert
			result.AssertSome("zz");
		}

		[Fact]
		public void All_Null__Returns_None()
		{
			// Arrange
			var list = new string?[] { null, null };

			// Act
			var result = list.MaxByOrNone(x => x!.Length);

			// Assert
			result.AssertNone();
		}
	}
}
