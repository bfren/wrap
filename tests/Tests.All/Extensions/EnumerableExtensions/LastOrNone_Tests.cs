// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class LastOrNone_Tests
{
	public class With_Empty_List
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var list = Array.Empty<Guid>();

			// Act
			var result = list.LastOrNone();

			// Assert
			result.AssertNone();
		}
	}

	public class With_Values
	{
		[Fact]
		public void Returns_First_Value()
		{
			// Arrange
			var value = Rnd.Guid;
			var list = new[] { Rnd.Guid, Rnd.Guid, Rnd.Guid, value };

			// Act
			var result = list.LastOrNone();

			// Assert
			result.AssertSome(value);
		}
	}

	public class With_Large_Array
	{
		[Fact]
		public void Reads_Only_Last_Value()
		{
			// Arrange
			var f = Substitute.For<Func<int, int>>();
			f.Invoke(Arg.Any<int>()).Returns(x => x.ArgAt<int>(0));
			var list = Enumerable.Range(0, 1_000_000).ToArray().Select(f);

			// Act
			var result = list.LastOrNone();

			// Assert
			result.AssertSome(999_999);
			f.Received(1).Invoke(Arg.Any<int>());
		}
	}

	public class With_Predicate
	{
		[Fact]
		public void No_Match__Returns_None()
		{
			// Arrange
			var list = new[] { 1, 3, 5 };

			// Act
			var result = list.LastOrNone(x => x % 2 == 0);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Matches__Returns_Last_Match()
		{
			// Arrange
			var list = new[] { 1, 2, 3, 4, 5 };

			// Act
			var result = list.LastOrNone(x => x % 2 == 0);

			// Assert
			result.AssertSome(4);
		}

		[Fact]
		public void Last_Match_Is_Null__Returns_None()
		{
			// Arrange
			var list = new[] { "a", "b", null };

			// Act
			var result = list.LastOrNone(x => x != "a");

			// Assert
			result.AssertNone();
		}
	}
}
