// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class Parse_Tests
{
	public class TryParse_Is_True
	{
		[Fact]
		public void Returns_Value()
		{
			// Arrange
			var valueInt = Rnd.Int;
			var valueSpan = Rnd.Str.AsSpan();
			var valueString = Rnd.Str;

			var tryParseSpan = new M.TryParseSpan<int>((_, out result) =>
			{
				result = valueInt;
				return true;
			});
			var tryParseString = new M.TryParseString<int>((_, out result) =>
			{
				result = valueInt;
				return true;
			});

			// Act
			var r0 = M.Parse(valueSpan, tryParseSpan);
			var r1 = M.Parse(valueString, tryParseString);

			// Assert
			r0.AssertSome(valueInt);
			r1.AssertSome(valueInt);
		}
	}

	public class TryParse_Is_False
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var valueSpan = Rnd.Str.AsSpan();
			var valueString = Rnd.Str;

			var tryParseSpan = new M.TryParseSpan<int>((_, out result) =>
			{
				result = Rnd.Int;
				return false;
			});
			var tryParseString = new M.TryParseString<int>((_, out result) =>
			{
				result = Rnd.Int;
				return false;
			});

			// Act
			var r0 = M.Parse(valueSpan, tryParseSpan);
			var r1 = M.Parse(valueString, tryParseString);

			// Assert
			r0.AssertNone();
			r1.AssertNone();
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
