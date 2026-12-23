// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class Parse_Tests
{
	public class Valid_Input
	{
		[Fact]
		public void Returns_Ok_With_Parsed_Value()
		{
			// Arrange
			var value = Rnd.Int;
			var input = value.ToString(F.DisplayCulture);

			// Act
			var r0 = R.Parse<int>(input.AsSpan());
			var r1 = R.Parse<int>(input);

			// Assert
			r0.AssertOk(value);
			r1.AssertOk(value);
		}
	}

	public class Invalid_Input
	{
		[Theory]
		[InlineData("")]
		[InlineData("Invalid")]
		[InlineData("1.01")]
		public void Returns_Failure(string input)
		{
			// Arrange

			// Act
			var r0 = R.Parse<int>(input.AsSpan());
			var r1 = R.Parse<int>(input);

			// Assert
			_ = r0.AssertFailure("'{Value}' is not a valid {Type}.", input, typeof(int).Name);
			_ = r1.AssertFailure("'{Value}' is not a valid {Type}.", input, typeof(int).Name);
		}
	}

	public class Null_Input
	{
		[Fact]
		public void Returns_Failure()
		{
			// Arrange
			string? input = null;

			// Act
			var r0 = R.Parse<Guid>(input.AsSpan());
			var r1 = R.Parse<Guid>(input);

			// Assert
			_ = r0.AssertFailure("'{Value}' is not a valid {Type}.", string.Empty, typeof(Guid).Name);
			_ = r1.AssertFailure("'{Value}' is not a valid {Type}.", null, typeof(Guid).Name);
		}
	}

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
			var r0 = R.Parse<int>(input: text.AsSpan());
			var r1 = R.Parse<int>(input: text);
			var r2 = R.Parse<int>(input: text.AsSpan(), culture: F.DisplayCulture);
			var r3 = R.Parse<int>(input: text, culture: F.DisplayCulture);

			// Assert
			r0.AssertOk(value);
			r1.AssertOk(value);
			r2.AssertOk(value);
			r3.AssertOk(value);
		}
	}

	public class With_Culture
	{
		[Fact]
		public void Valid_Input__Returns_Ok()
		{
			// Arrange
			var culture = DisplayCultureScope.Unusual;

			// Act
			var r0 = R.Parse<decimal>("~1.000,5".AsSpan(), culture);
			var r1 = R.Parse<decimal>("~1.000,5", culture);

			// Assert
			r0.AssertOk(-1000.5m);
			r1.AssertOk(-1000.5m);
		}

		[Fact]
		public void Invalid_Input__Returns_Failure()
		{
			// Arrange
			var culture = DisplayCultureScope.Unusual;

			// Act
			var r0 = R.Parse<int>("-7".AsSpan(), culture);
			var r1 = R.Parse<int>("-7", culture);

			// Assert
			_ = r0.AssertFailure("'{Value}' is not a valid {Type}.", "-7", typeof(int).Name);
			_ = r1.AssertFailure("'{Value}' is not a valid {Type}.", "-7", typeof(int).Name);
		}
	}
}
