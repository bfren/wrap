// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class SingleOrNone_Tests
{
	public class With_Empty_List
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var list = Array.Empty<Guid>();

			// Act
			var result = list.SingleOrNone();

			// Assert
			result.AssertNone();
		}
	}

	public class With_Multiple_Values
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var list = new[] { Rnd.Guid, Rnd.Guid, Rnd.Guid };

			// Act
			var result = list.SingleOrNone();

			// Assert
			result.AssertNone();
		}
	}

	public class With_Single_Value
	{
		[Fact]
		public void Returns_First_Value()
		{
			// Arrange
			var value = Rnd.Guid;
			var list = new[] { value };

			// Act
			var result = list.SingleOrNone();

			// Assert
			result.AssertSome(value);
		}
	}

	public class With_Endless_Sequence
	{
		[Fact]
		public void Stops_After_Second_Value__Returns_None()
		{
			// Arrange
			static IEnumerable<int> endless()
			{
				var i = 0;
				while (true)
				{
					yield return i++;
				}
			}

			// Act
			var result = endless().SingleOrNone();

			// Assert
			result.AssertNone();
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
			var result = list.SingleOrNone(x => x % 2 == 0);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void One_Match__Returns_Match()
		{
			// Arrange
			var list = new[] { 1, 2, 3 };

			// Act
			var result = list.SingleOrNone(x => x % 2 == 0);

			// Assert
			result.AssertSome(2);
		}

		[Fact]
		public void Two_Matches__Returns_None()
		{
			// Arrange
			var list = new[] { 1, 2, 3, 4 };

			// Act
			var result = list.SingleOrNone(x => x % 2 == 0);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Only_Match_Is_Null__Returns_None()
		{
			// Arrange
			var list = new[] { "a", null };

			// Act
			var result = list.SingleOrNone(x => x != "a");

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Endless_Sequence__Stops_After_Second_Match__Returns_None()
		{
			// Arrange
			static IEnumerable<int> endless()
			{
				var i = 0;
				while (true)
				{
					yield return i++;
				}
			}

			// Act
			var result = endless().SingleOrNone(x => x > 5);

			// Assert
			result.AssertNone();
		}
	}
}
