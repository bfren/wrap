// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class CollectAsync_Tests
{
	public class With_Maybe
	{
		[Fact]
		public async Task With_Empty_List_Returns_Some_Empty()
		{
			// Arrange
			IEnumerable<Maybe<int>> list = [];

			// Act
			var r0 = await list.Select(Task.FromResult).CollectAsync();
			var r1 = await Task.FromResult(list).CollectAsync();

			// Assert
			Assert.Empty(r0.AssertSome());
			Assert.Empty(r1.AssertSome());
		}

		[Fact]
		public async Task With_All_Some_Returns_Some_With_Values_In_Order()
		{
			// Arrange
			var v0 = Rnd.Int;
			var v1 = Rnd.Int;
			IEnumerable<Maybe<int>> list = [v0, v1];

			// Act
			var r0 = await list.Select(Task.FromResult).CollectAsync();
			var r1 = await Task.FromResult(list).CollectAsync();

			// Assert
			Assert.Equal([v0, v1], r0.AssertSome());
			Assert.Equal([v0, v1], r1.AssertSome());
		}

		[Fact]
		public async Task With_None_Returns_None_And_Starts_No_Later_Task()
		{
			// Arrange
			var started = 0;
			IEnumerable<Maybe<int>> list = [Rnd.Int, M.None, Rnd.Int];

			// Act
			var r0 = await list.Select(x => { started++; return Task.FromResult(x); }).CollectAsync();
			var r1 = await Task.FromResult(list).CollectAsync();

			// Assert
			r0.AssertNone();
			r1.AssertNone();
			Assert.Equal(2, started);
		}
	}

	public class With_Result
	{
		[Fact]
		public async Task With_Empty_List_Returns_Ok_Empty()
		{
			// Arrange
			IEnumerable<Result<int>> list = [];

			// Act
			var r0 = await list.Select(Task.FromResult).CollectAsync();
			var r1 = await Task.FromResult(list).CollectAsync();

			// Assert
			Assert.Empty(r0.AssertOk());
			Assert.Empty(r1.AssertOk());
		}

		[Fact]
		public async Task With_All_Ok_Returns_Ok_With_Values_In_Order()
		{
			// Arrange
			var v0 = Rnd.Int;
			var v1 = Rnd.Int;
			IEnumerable<Result<int>> list = [v0, v1];

			// Act
			var r0 = await list.Select(Task.FromResult).CollectAsync();
			var r1 = await Task.FromResult(list).CollectAsync();

			// Assert
			Assert.Equal([v0, v1], r0.AssertOk());
			Assert.Equal([v0, v1], r1.AssertOk());
		}

		[Fact]
		public async Task With_Failure_Returns_First_Failure_And_Starts_No_Later_Task()
		{
			// Arrange
			var started = 0;
			var m0 = Rnd.Str;
			var m1 = Rnd.Str;
			IEnumerable<Result<int>> list = [Rnd.Int, R.Fail<int>(m0), R.Fail<int>(m1), Rnd.Int];

			// Act
			var r0 = await list.Select(x => { started++; return Task.FromResult(x); }).CollectAsync();
			var r1 = await Task.FromResult(list).CollectAsync();

			// Assert
			r0.AssertFailure(m0);
			r1.AssertFailure(m0);
			Assert.Equal(2, started);
		}
	}
}
