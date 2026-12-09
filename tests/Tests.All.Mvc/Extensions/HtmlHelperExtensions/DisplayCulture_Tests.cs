// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using PriceModel = Wrap.Mvc.HtmlHelperExtensions_Tests.HiddenForMonad_Tests.PriceModel;
using TestModel = Wrap.Mvc.HtmlHelperExtensions_Tests.TextBoxForMaybe_Tests.TestModel;

namespace Wrap.Mvc.HtmlHelperExtensions_Tests;

// form fields are posted back and read with the display culture, so they are written with it too, hidden fields
// included (#232)
[Collection(nameof(DisplayCultureCollection))]
public class DisplayCulture_Tests
{
	private static IHtmlHelper<TModel> Setup<TModel, TProperty>(TModel model, string name)
	{
		var metadata = Substitute.ForPartsOf<ModelMetadata>(ModelMetadataIdentity.ForType(typeof(TModel)));
		var provider = Substitute.For<IModelMetadataProvider>();
		provider.GetMetadataForType(typeof(TModel)).Returns(metadata);

		var viewData = new ViewDataDictionary<TModel>(provider, new ModelStateDictionary()) { Model = model };

		var htmlHelper = Substitute.For<IHtmlHelper<TModel>>();
		htmlHelper.ViewData.Returns(viewData);
		htmlHelper.NameFor(Arg.Any<Expression<Func<TModel, TProperty>>>()).Returns(name);

		return htmlHelper;
	}

	[Fact]
	public void HiddenForMonad__Uses_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var name = Rnd.Str;
		var htmlHelper = Setup<PriceModel, HiddenForMonad_Tests.Price>(new() { Price = new() }, name);

		// Act
		_ = htmlHelper.HiddenForMonad(x => x.Price);

		// Assert
		htmlHelper.Received().Hidden(name, "1,5", null);
	}

	[Fact]
	public void TextBoxForMaybe__Uses_DisplayCulture()
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var name = Rnd.Str;
		var htmlHelper = Setup<TestModel, Maybe<decimal>>(new() { Amount = 1.5m }, name);

		// Act
		_ = htmlHelper.TextBoxForMaybe(x => x.Amount);

		// Assert
		htmlHelper.Received().TextBox(name, "1,5", null, null);
	}
}
