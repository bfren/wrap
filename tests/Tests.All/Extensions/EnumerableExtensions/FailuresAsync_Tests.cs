// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class FailuresAsync_Tests
{
	[Fact]
	public async Task With_Ok_Returns_Empty()
	{
		// Arrange
		IEnumerable<Result<int>> list = [R.Wrap(Rnd.Int), R.Wrap(Rnd.Int), R.Wrap(Rnd.Int)];

		// Act
		var result = await Task.FromResult(list).FailuresAsync();

		// Assert
		Assert.Empty(result);
	}

	[Fact]
	public async Task With_Mixed_Returns_Failure_Items_In_Order()
	{
		// Arrange
		var m0 = Rnd.Str;
		var m1 = Rnd.Str;
		IEnumerable<Result<int>> list = [R.Wrap(Rnd.Int), R.Fail(m0), R.Wrap(Rnd.Int), R.Fail(m1)];

		// Act
		var result = await Task.FromResult(list).FailuresAsync();

		// Assert
		Assert.Collection(result,
			x => Assert.Equal(m0, x.Message),
			x => Assert.Equal(m1, x.Message)
		);
	}
}
