// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class UnwrapOrElseAsync_Tests
{
	public class With_IfFailed
	{
		public class With_Failure
		{
			[Fact]
			public async Task Calls_ifFailed()
			{
				// Arrange
				var defaultValue = Rnd.Int;
				var input = R.Fail<int>(Rnd.Str);

				// Act
				var r0 = await input.UnwrapOrElseAsync(async _ => defaultValue);
				var r1 = await input.AsTask().UnwrapOrElseAsync(_ => defaultValue);
				var r2 = await input.AsTask().UnwrapOrElseAsync(async _ => defaultValue);

				// Assert
				Assert.Equal(defaultValue, r0);
				Assert.Equal(defaultValue, r1);
				Assert.Equal(defaultValue, r2);
			}
		}

		public class With_Ok
		{
			[Fact]
			public async Task Returns_Value()
			{
				// Arrange
				var value = Rnd.Int;
				var input = R.Wrap(value);

				// Act
				var r0 = await input.UnwrapOrElseAsync(async _ => Rnd.Int);
				var r1 = await input.AsTask().UnwrapOrElseAsync(_ => Rnd.Int);
				var r2 = await input.AsTask().UnwrapOrElseAsync(async _ => Rnd.Int);

				// Assert
				Assert.Equal(value, r0);
				Assert.Equal(value, r1);
				Assert.Equal(value, r2);
			}
		}
	}
}
