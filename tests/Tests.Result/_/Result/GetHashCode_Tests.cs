// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Result_Tests;

public class GetHashCode_Tests
{
	public class Ok
	{
		public class Same_Type
		{
			public class Same_Value
			{
				[Fact]
				public void Returns_Same_HashCode()
				{
					// Arrange
					var value = Rnd.Int;
					var v0 = R.Wrap(value);
					var v1 = R.Wrap(value);

					// Act
					var r0 = v0.GetHashCode();
					var r1 = v1.GetHashCode();

					// Assert
					Assert.Equal(r0, r1);
				}
			}

			public class Different_Value
			{
				[Fact]
				public void Returns_Different_HashCode()
				{
					// Arrange
					var v0 = R.Wrap(Rnd.Int);
					var v1 = R.Wrap(Rnd.Int);

					// Act
					var r0 = v0.GetHashCode();
					var r1 = v1.GetHashCode();

					// Assert
					Assert.NotEqual(r0, r1);
				}
			}
		}
	}

	public class Failure
	{
		public class Same_Value
		{
			[Fact]
			public void Returns_Same_HashCode()
			{
				// Arrange
				var value = R.Fail(Rnd.Str);
				var v0 = R.Fail<string>(value);
				var v1 = R.Fail<string>(value);

				// Act
				var r0 = v0.GetHashCode();
				var r1 = v1.GetHashCode();

				// Assert
				Assert.Equal(r0, r1);
			}
		}

		public class Different_Value
		{
			[Fact]
			public void Returns_Different_HashCode()
			{
				// Arrange
				var v0 = R.Fail<string>(Rnd.Str);
				var v1 = R.Fail<string>(Rnd.Str);

				// Act
				var r0 = v0.GetHashCode();
				var r1 = v1.GetHashCode();

				// Assert
				Assert.NotEqual(r0, r1);
			}
		}
	}
}
