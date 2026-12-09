// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;

namespace Wrap.Mvc.MaybeModelBinder_Tests;

// with ASP.NET Core's own value providers, the binder follows the culture each one gives its values (#232)
[Collection(nameof(DisplayCultureCollection))]
public class GetValue_Source_Tests
{
	private const string Name = "value";

	private static CompositeValueProvider Form(string value, CultureInfo culture) =>
		[new FormValueProvider(BindingSource.Form, new FormCollection(new() { [Name] = new StringValues(value) }), culture)];

	private static CompositeValueProvider Query(string value) =>
		[new QueryStringValueProvider(BindingSource.Query, new QueryCollection(new Dictionary<string, StringValues> { [Name] = value }), CultureInfo.InvariantCulture)];

	private static CompositeValueProvider Route(string value) =>
		[new RouteValueProvider(BindingSource.Path, new RouteValueDictionary { [Name] = value }, CultureInfo.InvariantCulture)];

	[Fact]
	public void Form_Value__Reads_With_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var binder = new MaybeModelBinder<decimal>();
		var provider = Form("42,5", CultureInfo.GetCultureInfo("en-US"));

		// Act
		var (_, bindingResult) = binder.GetValue(provider, Name);

		// Assert
		Assert.IsType<Maybe<decimal>>(bindingResult.Model, false).AssertSome(42.5m);
	}

	[Fact]
	public void Query_Value__Reads_With_InvariantCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var binder = new MaybeModelBinder<decimal>();

		// Act
		var (_, bindingResult) = binder.GetValue(Query("42.5"), Name);

		// Assert
		Assert.IsType<Maybe<decimal>>(bindingResult.Model, false).AssertSome(42.5m);
	}

	[Fact]
	public void Route_Value__Reads_With_InvariantCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var binder = new MaybeModelBinder<int>();

		// Act
		var (_, bindingResult) = binder.GetValue(Route("-7"), Name);

		// Assert
		Assert.IsType<Maybe<int>>(bindingResult.Model, false).AssertSome(-7);
	}
}
