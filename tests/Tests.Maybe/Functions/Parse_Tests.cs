// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class Parse_Tests
{
	public class Named_Argument
	{
		// callers can name the argument, so renaming it is a breaking change - #353
		[Fact]
		public void Is_Called_Input()
		{
			// Arrange
			var value = Rnd.Int;
			var text = value.ToString(F.DisplayCulture);

			// Act
			var r0 = M.Parse<int>(input: text.AsSpan());
			var r1 = M.Parse<int>(input: text);
			var r2 = M.Parse<int>(input: text.AsSpan(), culture: F.DisplayCulture);
			var r3 = M.Parse<int>(input: text, culture: F.DisplayCulture);

			// Assert
			r0.AssertSome(value);
			r1.AssertSome(value);
			r2.AssertSome(value);
			r3.AssertSome(value);
		}
	}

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
