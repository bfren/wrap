// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class FilterMapAsync_Tests
{
	private static IEnumerable<int> List =>
		[1, 2, 3, 4];

	private static Maybe<int> F(int x) =>
		x % 2 == 0 ? M.Wrap(x * 10) : M.None;

	[Fact]
	public async Task With_Empty_List_Returns_Empty()
	{
		// Arrange
		IEnumerable<int> list = [];
		var listAsync = Task.FromResult(list);

		// Act
		var r0 = await list.FilterMapAsync(x => Task.FromResult(F(x)));
		var r1 = await listAsync.FilterMapAsync(F);
		var r2 = await listAsync.FilterMapAsync(x => Task.FromResult(F(x)));

		// Assert
		Assert.Empty(r0);
		Assert.Empty(r1);
		Assert.Empty(r2);
	}

	[Fact]
	public async Task Calls_Function_With_Each_Item()
	{
		// Arrange
		var v0 = Rnd.Int;
		var v1 = Rnd.Int;
		IEnumerable<int> list = [v0, v1];
		var listAsync = Task.FromResult(list);
		var f = Substitute.For<Func<int, Maybe<string>>>();
		f.Invoke(Arg.Any<int>()).Returns(M.None);
		var fAsync = Substitute.For<Func<int, Task<Maybe<string>>>>();
		fAsync.Invoke(Arg.Any<int>()).Returns(Task.FromResult<Maybe<string>>(M.None));

		// Act
		_ = await list.FilterMapAsync(fAsync);
		_ = await listAsync.FilterMapAsync(f);
		_ = await listAsync.FilterMapAsync(fAsync);

		// Assert
		f.Received(1).Invoke(v0);
		f.Received(1).Invoke(v1);
		await fAsync.Received(2).Invoke(v0);
		await fAsync.Received(2).Invoke(v1);
	}

	[Fact]
	public async Task Returns_Values_Of_Some_Results_In_Order()
	{
		// Arrange
		var listAsync = Task.FromResult(List);

		// Act
		var r0 = await List.FilterMapAsync(x => Task.FromResult(F(x)));
		var r1 = await listAsync.FilterMapAsync(F);
		var r2 = await listAsync.FilterMapAsync(x => Task.FromResult(F(x)));

		// Assert
		Assert.Equal([20, 40], r0);
		Assert.Equal([20, 40], r1);
		Assert.Equal([20, 40], r2);
	}
}
