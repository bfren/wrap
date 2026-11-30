// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class PartitionAsync_Tests
{
	[Fact]
	public async Task With_Mixed_Splits_Values_And_Failures_In_Order()
	{
		// Arrange
		var v0 = Rnd.Int;
		var v1 = Rnd.Int;
		var m0 = Rnd.Str;
		var m1 = Rnd.Str;
		IEnumerable<Result<int>> list = [R.Wrap(v0), R.Fail(m0), R.Wrap(v1), R.Fail(m1)];

		// Act
		var (values, failures) = await Task.FromResult(list).PartitionAsync();

		// Assert
		Assert.Equal([v0, v1], values);
		Assert.Collection(failures,
			x => Assert.Equal(m0, x.Message),
			x => Assert.Equal(m1, x.Message)
		);
	}

	[Fact]
	public async Task Reads_Lazy_Source_Once()
	{
		// Arrange
		var f = Substitute.For<Func<int, Result<int>>>();
		f.Invoke(Arg.Any<int>()).Returns(x => R.Wrap(x.Arg<int>()));
		var list = Enumerable.Range(0, 3).Select(f);

		// Act
		var (values, failures) = await Task.FromResult(list).PartitionAsync();
		_ = values.Count();
		_ = failures.Count();

		// Assert
		f.ReceivedWithAnyArgs(3).Invoke(default);
	}
}
