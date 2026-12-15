// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Wrap.Ids;

namespace Wrap.Mvc.HtmlHelperExtensions_Tests;

// renders with MVC's own HTML helper, as it is what adds the template's prefix to the field name (#301)
public class Rendering_Tests
{
	private static readonly TestModel Model =
		new()
		{
			Id = new() { Value = 42 },
			Inner = new() { Id = new() { Value = 1 } }
		};

	private static string Render<TModel>(TModel model, string prefix, Func<IHtmlHelper<TModel>, IHtmlContent> render)
	{
		var services = new ServiceCollection();
		_ = services.AddLogging().AddMvcCore().AddViews();
		using var provider = services.BuildServiceProvider();

		var metadata = provider.GetRequiredService<IModelMetadataProvider>();
		var viewData = new ViewDataDictionary<TModel>(metadata, new ModelStateDictionary()) { Model = model };
		viewData.TemplateInfo.HtmlFieldPrefix = prefix;

		using var writer = new StringWriter();
		var http = new DefaultHttpContext { RequestServices = provider };
		var html = provider.GetRequiredService<IHtmlHelper<TModel>>();
		((IViewContextAware)html).Contextualize(new ViewContext(
			new ActionContext(http, new RouteData(), new ActionDescriptor()),
			Substitute.For<IView>(),
			viewData,
			Substitute.For<ITempDataDictionary>(),
			writer,
			new HtmlHelperOptions { ClientValidationEnabled = false }
		));

		render(html).WriteTo(writer, HtmlEncoder.Default);
		return writer.ToString();
	}

	[Theory]
	[InlineData("", "Id", "Id")]
	[InlineData("Address", "Address_Id", "Address.Id")]
	public void HiddenForMonad__Adds_Prefix_Once(string prefix, string id, string name) =>
		Assert.Equal(
			$"""<input id="{id}" name="{name}" type="hidden" value="42" />""",
			Render(Model, prefix, html => html.HiddenForMonad(x => x.Id))
		);

	[Theory]
	[InlineData("", "Inner_Id", "Inner.Id")]
	[InlineData("Address", "Address_Inner_Id", "Address.Inner.Id")]
	public void Nested_Property__Keeps_Its_Path(string prefix, string id, string name) =>
		Assert.Equal(
			$"""<input id="{id}" name="{name}" type="hidden" value="1" />""",
			Render(Model, prefix, html => html.HiddenForMonad(x => x.Inner!.Id))
		);

	[Fact]
	public void List_Item__Adds_Prefix_Without_A_Dot() =>
		Assert.Equal(
			"""<input id="People_0__Id" name="People[0].Id" type="hidden" value="42" />""",
			Render(new[] { Model }, "People", html => html.HiddenForMonad(x => x[0].Id))
		);

	[Fact]
	public void Whole_Model__Is_Named_By_The_Prefix() =>
		Assert.Equal(
			"""<input id="Id" name="Id" type="hidden" value="42" />""",
			Render(Model.Id, "Id", html => html.HiddenForMonad(x => x))
		);

	public sealed record class TestModel
	{
		public required TestId Id { get; init; }

		public TestModel? Inner { get; init; }
	}

	public sealed record class TestId : IntId<TestId>;
}
