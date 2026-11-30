// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class Partition_Tests
{
	[Fact]
	public void With_Empty_Returns_Two_Empty_Lists()
	{
		// Arrange
		IEnumerable<Result<int>> list = [];

		// Act
		var (values, failures) = list.Partition();

		// Assert
		Assert.Empty(values);
		Assert.Empty(failures);
	}

	[Fact]
	public void With_Mixed_Splits_Values_And_Failures_In_Order()
	{
		// Arrange
		var v0 = Rnd.Int;
		var v1 = Rnd.Int;
		var m0 = Rnd.Str;
		var m1 = Rnd.Str;
		IEnumerable<Result<int>> list = [R.Wrap(v0), R.Fail(m0), R.Wrap(v1), R.Fail(m1)];

		// Act
		var (values, failures) = list.Partition();

		// Assert
		Assert.Equal([v0, v1], values);
		Assert.Collection(failures,
			x => Assert.Equal(m0, x.Message),
			x => Assert.Equal(m1, x.Message)
		);
	}

	[Fact]
	public void Reads_Lazy_Source_Once()
	{
		// Arrange
		var f = Substitute.For<Func<int, Result<int>>>();
		f.Invoke(Arg.Any<int>()).Returns(x => R.Wrap(x.Arg<int>()));
		var list = Enumerable.Range(0, 3).Select(f);

		// Act
		var (values, failures) = list.Partition();
		_ = values.Count();
		_ = values.Count();
		_ = failures.Count();

		// Assert
		f.ReceivedWithAnyArgs(3).Invoke(default);
	}
}
