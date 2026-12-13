// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class Parse_Tests
{
	public class With_Culture
	{
		[Fact]
		public void Valid_Input__Returns_Some()
		{
			// Arrange
			var culture = DisplayCultureScope.Unusual;

			// Act
			var r0 = M.Parse<decimal>("~1.000,5".AsSpan(), culture);
			var r1 = M.Parse<decimal>("~1.000,5", culture);

			// Assert
			r0.AssertSome(-1000.5m);
			r1.AssertSome(-1000.5m);
		}

		[Fact]
		public void Invalid_Input__Returns_None()
		{
			// Arrange
			var culture = DisplayCultureScope.Unusual;

			// Act
			var r0 = M.Parse<int>("-7".AsSpan(), culture);
			var r1 = M.Parse<int>("-7", culture);

			// Assert
			r0.AssertNone();
			r1.AssertNone();
		}
	}
}
