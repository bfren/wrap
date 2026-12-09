// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Wrap.Mvc.MonadModelBinder_Tests;

// ASP.NET Core gives route and query values the invariant culture, and form values the current culture: the binder
// reads the first with the invariant culture and the second with F.DefaultCulture (#232)
public class GetValue_Culture_Tests
{
	[Collection(nameof(DisplayCultureCollection))]
	public class From_Route_Or_Query : MonadModelBinder_Tests<decimal>
	{
		[Fact]
		public void Reads_With_InvariantCulture()
		{
			// Arrange
			using var culture = new DisplayCultureScope();
			var (binder, v) = Setup(default);
			v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult("42.5", CultureInfo.InvariantCulture));

			// Act
			var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

			// Assert
			Assert.Equal(42.5m, Assert.IsType<TestMonad>(bindingResult.Model, false).Value);
		}
	}

	[Collection(nameof(DisplayCultureCollection))]
	public class From_Form : MonadModelBinder_Tests<decimal>
	{
		[Fact]
		public void Reads_With_DefaultCulture()
		{
			// Arrange
			using var culture = new DisplayCultureScope();
			var (binder, v) = Setup(default);
			v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult("42,5", CultureInfo.GetCultureInfo("en-US")));

			// Act
			var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

			// Assert
			Assert.Equal(42.5m, Assert.IsType<TestMonad>(bindingResult.Model, false).Value);
		}
	}
}
