// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.F_Tests;

public class DefaultCulture_Tests
{
	public class GetDefaultCulture
	{
		[Fact]
		public void Returns_En_GB_When_Available()
		{
			// Arrange

			// Act
			var result = F.GetDefaultCulture();

			// Assert
			Assert.Equal("en-GB", result.Name);
		}
	}

	public class CreateDefaultCulture
	{
		[Fact]
		public void Is_Read_Only()
		{
			// Arrange

			// Act
			var result = F.CreateDefaultCulture();

			// Assert
			Assert.True(result.IsReadOnly);
		}

		[Theory]
		[InlineData("d", "03/04/2026")]
		[InlineData("D", "Friday 3 April 2026")]
		[InlineData("C", "£1.50")]
		public void Formats_As_En_GB(string format, string expected)
		{
			// Arrange
			var culture = F.CreateDefaultCulture();
			object value = format == "C" ? 1.5m : new DateTime(2026, 4, 3);

			// Act
			var result = string.Format(culture, $"{{0:{format}}}", value);

			// Assert
			Assert.Equal(expected, result);
		}
	}
}
