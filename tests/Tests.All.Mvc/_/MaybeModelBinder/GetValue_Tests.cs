// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;

namespace Wrap.Mvc.MaybeModelBinder_Tests;

public class GetValue_Tests
{
	public class With_None : MaybeModelBinder_Tests<string>
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var (binder, v) = Setup(null!);

			// Act
			var (valueResult, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

			// Assert
			Assert.Equal(string.Empty, valueResult.FirstValue);
			Assert.True(bindingResult.IsModelSet);
			Assert.IsType<Maybe<string>>(bindingResult.Model, false).AssertNone();
		}
	}

	public class With_Null : MaybeModelBinder_Tests<string>
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var (binder, v) = Setup(null!);
			var nullResult = new ValueProviderResult(new StringValues(value: null));
			v.Provider.GetValue(v.ModelName).Returns(nullResult);

			// Act
			var (valueResult, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

			// Assert
			Assert.Equal(string.Empty, valueResult.FirstValue);
			Assert.True(bindingResult.IsModelSet);
			Assert.IsType<Maybe<string>>(bindingResult.Model, false).AssertNone();
		}
	}

	public class With_Empty : MaybeModelBinder_Tests<string>
	{
		[Theory]
		[InlineData("")]
		[InlineData(" ")]
		public void Returns_None(string input)
		{
			// Arrange
			var (binder, v) = Setup(input);

			// Act
			var (valueResult, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

			// Assert
			Assert.Equal(string.Empty, valueResult.FirstValue);
			Assert.True(bindingResult.IsModelSet);
			Assert.IsType<Maybe<string>>(bindingResult.Model, false).AssertNone();
		}
	}

	public class With_Value
	{
		public class Incorrect_Type : MaybeModelBinder_Tests<Guid>
		{
			[Fact]
			public void Returns_Raw_Value_And_Fails()
			{
				// Arrange
				var (binder, v) = Setup(Rnd.Guid);
				var incorrectValue = new ValueProviderResult(Rnd.Str);
				v.Provider.GetValue(v.ModelName).Returns(incorrectValue);

				// Act
				var (valueResult, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.Equal(incorrectValue, valueResult);
				Assert.Equal(ModelBindingResult.Failed(), bindingResult);
			}
		}

		public class Correct_Type : MaybeModelBinder_Tests<long>
		{
			[Fact]
			public void Returns_Model_Value()
			{
				// Arrange
				var (binder, v) = Setup(Rnd.Lng);

				// Act
				var (valueResult, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.Equal(v.Value.ToString(), valueResult.FirstValue);
				Assert.True(bindingResult.IsModelSet);
				Assert.IsType<Maybe<long>>(bindingResult.Model, false).AssertSome(v.Value);
			}
		}

		public class Enum_Type : MaybeModelBinder_Tests<DayOfWeek>
		{
			[Theory]
			[InlineData("Monday")]
			[InlineData("monday")]
			[InlineData("1")]
			public void Returns_Model_Value(string input)
			{
				// Arrange
				var (binder, v) = Setup(DayOfWeek.Monday);
				v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult(input));

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.IsType<Maybe<DayOfWeek>>(bindingResult.Model, false).AssertSome(DayOfWeek.Monday);
			}

			[Theory]
			[InlineData("Funday")]
			[InlineData("99")]
			[InlineData("-1")]
			[InlineData("Monday, Tuesday")]
			[InlineData("Monday,Friday")]
			public void Not_A_Member__Fails(string input)
			{
				// Arrange
				var (binder, v) = Setup(DayOfWeek.Monday);
				v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult(input));

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.Equal(ModelBindingResult.Failed(), bindingResult);
			}
		}

		// numbers are read as M.Parse<T> reads them, so decimal allows a trailing sign but no exponent
		public class Decimal_Type : MaybeModelBinder_Tests<decimal>
		{
			[Theory]
			[InlineData("42.5", 42.5)]
			[InlineData("1,000", 1000)]
			[InlineData("1-", -1)]
			public void Returns_Model_Value(string input, double expected)
			{
				// Arrange
				var (binder, v) = Setup(default);
				v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult(input));

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.IsType<Maybe<decimal>>(bindingResult.Model, false).AssertSome((decimal)expected);
			}

			[Theory]
			[InlineData("1e10")]
			[InlineData("Invalid")]
			public void Cannot_Be_Parsed__Fails(string input)
			{
				// Arrange
				var (binder, v) = Setup(default);
				v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult(input));

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.Equal(ModelBindingResult.Failed(), bindingResult);
			}
		}

		public class Nullable_Enum_Type : MaybeModelBinder_Tests<DayOfWeek?>
		{
			[Fact]
			public void Returns_Model_Value()
			{
				// Arrange
				var (binder, v) = Setup(DayOfWeek.Monday);
				v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult("monday"));

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.IsType<Maybe<DayOfWeek?>>(bindingResult.Model, false).AssertSome(DayOfWeek.Monday);
			}

			[Theory]
			[InlineData("99")]
			[InlineData("Monday, Tuesday")]
			public void Not_A_Member__Fails(string input)
			{
				// Arrange
				var (binder, v) = Setup(DayOfWeek.Monday);
				v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult(input));

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.Equal(ModelBindingResult.Failed(), bindingResult);
			}
		}

		public class String_With_Json_Characters : MaybeModelBinder_Tests<string>
		{
			[Theory]
			[InlineData(@"C:\new\table")]
			[InlineData("5\" screen")]
			public void Returns_Exact_Value(string input)
			{
				// Arrange
				var (binder, v) = Setup(input);

				// Act
				var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

				// Assert
				Assert.IsType<Maybe<string>>(bindingResult.Model, false).AssertSome(input);
			}
		}
	}
}
