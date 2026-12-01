// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class ReadUpToTwo_Tests
{
	private static IEnumerable<int> Sequence(params int[] values)
	{
		foreach (var value in values)
		{
			yield return value;
		}
	}

	public static TheoryData<IEnumerable<int>> NoItems =>
		new() { Array.Empty<int>(), new List<int>(), Sequence() };

	public static TheoryData<IEnumerable<int>> OneItem =>
		new() { Sequence(42).ToArray(), new List<int> { 42 }, Sequence(42) };

	public static TheoryData<IEnumerable<int>> ManyItems =>
		new() { Sequence(42, 1, 2).ToArray(), new List<int> { 42, 1, 2 }, Sequence(42, 1, 2) };

	[Theory]
	[MemberData(nameof(NoItems))]
	public void With_Empty_List__Returns_Zero_And_Default(IEnumerable<int> items)
	{
		// Arrange

		// Act
		var result = EnumerableExtensions.ReadUpToTwo(items);

		// Assert
		Assert.Equal((0, 0), result);
	}

	[Theory]
	[MemberData(nameof(OneItem))]
	public void With_Single_Value__Returns_One_And_Value(IEnumerable<int> items)
	{
		// Arrange

		// Act
		var result = EnumerableExtensions.ReadUpToTwo(items);

		// Assert
		Assert.Equal((1, 42), result);
	}

	[Theory]
	[MemberData(nameof(ManyItems))]
	public void With_Multiple_Values__Returns_Two_And_First_Value(IEnumerable<int> items)
	{
		// Arrange

		// Act
		var result = EnumerableExtensions.ReadUpToTwo(items);

		// Assert
		Assert.Equal((2, 42), result);
	}

	[Fact]
	public void Reads_At_Most_Two_Items()
	{
		// Arrange
		var read = new List<int>();
		IEnumerable<int> sequence()
		{
			foreach (var i in Enumerable.Range(0, 10))
			{
				read.Add(i);
				yield return i;
			}
		}

		// Act
		_ = EnumerableExtensions.ReadUpToTwo(sequence());

		// Assert
		Assert.Equal([0, 1], read);
	}
}
