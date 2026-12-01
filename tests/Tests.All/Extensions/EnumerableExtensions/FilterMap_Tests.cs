// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class FilterMap_Tests
{
	[Fact]
	public void With_Empty_List_Returns_Empty()
	{
		// Arrange
		IEnumerable<int> list = [];

		// Act
		var result = list.FilterMap(x => M.Wrap(x));

		// Assert
		Assert.Empty(result);
	}

	[Fact]
	public void Calls_Function_With_Each_Item()
	{
		// Arrange
		var v0 = Rnd.Int;
		var v1 = Rnd.Int;
		var f = Substitute.For<Func<int, Maybe<string>>>();
		f.Invoke(Arg.Any<int>()).Returns(M.None);

		// Act
		_ = new[] { v0, v1 }.FilterMap(f).ToList();

		// Assert
		f.Received(2).Invoke(Arg.Any<int>());
		f.Received(1).Invoke(v0);
		f.Received(1).Invoke(v1);
	}

	[Fact]
	public void Returns_Values_Of_Some_Results_In_Order()
	{
		// Arrange
		IEnumerable<int> list = [1, 2, 3, 4];

		// Act
		var result = list.FilterMap(x => x % 2 == 0 ? M.Wrap(x * 10) : M.None);

		// Assert
		Assert.Equal([20, 40], result);
	}

	[Fact]
	public void Is_Lazy()
	{
		// Arrange
		var f = Substitute.For<Func<int, Maybe<int>>>();

		// Act
		_ = new[] { Rnd.Int }.FilterMap(f);

		// Assert
		f.DidNotReceiveWithAnyArgs().Invoke(default);
	}
}
