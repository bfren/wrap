// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Wrap.Mvc.MaybeModelBinder_Tests;

// ASP.NET Core gives route and query values the invariant culture, and form values the current culture: the binder
// reads the first with the invariant culture and the second with F.DisplayCulture (#232)
public class GetValue_Culture_Tests
{
	[Collection(nameof(DisplayCultureCollection))]
	public class From_Route_Or_Query : MaybeModelBinder_Tests<decimal>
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
			Assert.IsType<Maybe<decimal>>(bindingResult.Model, false).AssertSome(42.5m);
		}
	}

	[Collection(nameof(DisplayCultureCollection))]
	public class From_Form : MaybeModelBinder_Tests<decimal>
	{
		[Fact]
		public void Reads_With_DisplayCulture()
		{
			// Arrange
			using var culture = new DisplayCultureScope();
			var (binder, v) = Setup(default);
			v.Provider.GetValue(v.ModelName).Returns(new ValueProviderResult("42,5", CultureInfo.GetCultureInfo("en-US")));

			// Act
			var (_, bindingResult) = binder.GetValue(v.Provider, v.ModelName);

			// Assert
			Assert.IsType<Maybe<decimal>>(bindingResult.Model, false).AssertSome(42.5m);
		}
	}
}
