// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class FirstOrNone_Tests
{
	public class With_Empty_List
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var list = Array.Empty<Guid>();

			// Act
			var result = list.FirstOrNone();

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
			var list = new[] { value, Rnd.Guid, Rnd.Guid, Rnd.Guid };

			// Act
			var result = list.FirstOrNone();

			// Assert
			result.AssertSome(value);
		}
	}

	public class With_Endless_Sequence
	{
		[Fact]
		public void Stops_At_First_Value()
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
			var result = endless().FirstOrNone();

			// Assert
			result.AssertSome(0);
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
			var result = list.FirstOrNone(x => x % 2 == 0);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Matches__Returns_First_Match()
		{
			// Arrange
			var list = new[] { 1, 2, 3, 4 };

			// Act
			var result = list.FirstOrNone(x => x % 2 == 0);

			// Assert
			result.AssertSome(2);
		}

		[Fact]
		public void First_Match_Is_Null__Returns_None()
		{
			// Arrange
			var list = new[] { "a", null, "b" };

			// Act
			var result = list.FirstOrNone(x => x != "a");

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Endless_Sequence__Stops_At_First_Match()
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
			var result = endless().FirstOrNone(x => x > 5);

			// Assert
			result.AssertSome(6);
		}
	}
}
