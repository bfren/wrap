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

// renders with MVC's own HTML helper, as it is what adds the template's prefix to the field name (#298)
public class Rendering_Tests
{
	private static readonly TestModel Model =
		new()
		{
			Id = TestId.Wrap(42),
			Name = "Ben",
			Agree = true,
			Inner = new() { Id = TestId.Wrap(1), Name = "Fred" }
		};

	private static string Render(string prefix, Func<IHtmlHelper<TestModel>, IHtmlContent> render) =>
		Render(Model, prefix, render);

	internal static string Render<TModel>(TModel model, string prefix, Func<IHtmlHelper<TModel>, IHtmlContent> render)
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
			Render(prefix, html => html.HiddenForMonad(x => x.Id))
		);

	[Theory]
	[InlineData("", "Name", "Name")]
	[InlineData("Address", "Address_Name", "Address.Name")]
	public void TextBoxForMaybe__Adds_Prefix_Once(string prefix, string id, string name) =>
		Assert.Equal(
			$"""<input id="{id}" name="{name}" type="text" value="Ben" />""",
			Render(prefix, html => html.TextBoxForMaybe(x => x.Name))
		);

	[Theory]
	[InlineData("", "Inner_Name", "Inner.Name")]
	[InlineData("Address", "Address_Inner_Name", "Address.Inner.Name")]
	public void Nested_Property__Keeps_Its_Path(string prefix, string id, string name) =>
		Assert.Equal(
			$"""<input id="{id}" name="{name}" type="text" value="Fred" />""",
			Render(prefix, html => html.TextBoxForMaybe(x => x.Inner!.Name))
		);

	[Fact]
	public void Nested_Property__Reads_Its_Value()
	{
		// Arrange
		var model = new[] { Model };
		var i = 0;

		// Act
		var r0 = Render("", html => html.HiddenForMonad(x => x.Inner!.Id));
		var r1 = Render("", html => html.CheckBoxForMaybe(x => x.Inner!.Agree));
		var r2 = Render(model, "", html => html.HiddenForMonad(x => x[i].Inner!.Id));

		// Assert
		Assert.Equal("""<input id="Inner_Id" name="Inner.Id" type="hidden" value="1" />""", r0);
		Assert.StartsWith("""<input id="Inner_Agree" name="Inner.Agree" type="checkbox" value="true" />""", r1);
		Assert.Equal("""<input id="z0__Inner_Id" name="[0].Inner.Id" type="hidden" value="1" />""", r2);
	}

	// Contains on an array takes a ReadOnlySpan, which the expression interpreter can't run
	[Fact]
	public void Expression_Calls_Method_With_Span__Reads_Its_Value()
	{
		// Arrange
		var model = new[] { Model };
		int[] ids = [41, 42];

		// Act
		var r0 = Render(model, "", html => html.HiddenForMonad(x => x.First(y => ids.Contains(y.Id.Value)).Id));
		var r1 = Render(model, "", html => html.TextBoxForMaybe(x => x.First(y => ids.Contains(y.Id.Value)).Name));
		var r2 = Render(model, "", html => html.CheckBoxForMaybe(x => x.First(y => ids.Contains(y.Id.Value)).Agree));

		// Assert
		Assert.Equal("""<input id="Id" name="Id" type="hidden" value="42" />""", r0);
		Assert.Equal("""<input id="Name" name="Name" type="text" value="Ben" />""", r1);
		Assert.StartsWith("""<input checked="checked" id="Agree" name="Agree" type="checkbox" value="true" />""", r2);
	}

	// the helpers don't hide a missing parent: the view has to check for it
	[Fact]
	public void Nested_Property__Parent_Is_Null__Throws_NullReferenceException()
	{
		// Arrange

		// Act
		var result = Record.Exception(() => Render("", html => html.HiddenForMonad(x => x.Inner!.Inner!.Id)));

		// Assert
		Assert.IsType<NullReferenceException>(result);
	}

	[Fact]
	public void List_Item__Adds_Prefix_Without_A_Dot() =>
		Assert.Equal(
			"""<input id="People_0__Name" name="People[0].Name" type="text" value="Ben" />""",
			Render(new[] { Model }, "People", html => html.TextBoxForMaybe(x => x[0].Name))
		);

	[Fact]
	public void Whole_Model__Is_Named_By_The_Prefix() =>
		Assert.Equal(
			"""<input id="Name" name="Name" type="text" value="Ben" />""",
			Render(Model.Name, "Name", html => html.TextBoxForMaybe(x => x))
		);

	[Theory]
	[InlineData("", "Agree", "Agree")]
	[InlineData("Address", "Address_Agree", "Address.Agree")]
	public void CheckBoxForMaybe__Adds_Prefix_Once(string prefix, string id, string name) =>
		Assert.Equal(
			$"""<input checked="checked" id="{id}" name="{name}" type="checkbox" value="true" /><input name="{name}" type="hidden" value="false" />""",
			Render(prefix, html => html.CheckBoxForMaybe(x => x.Agree))
		);

	public sealed record class TestModel
	{
		public required TestId Id { get; init; }

		public Maybe<string> Name { get; init; }

		public Maybe<bool> Agree { get; init; }

		public TestModel? Inner { get; init; }
	}

	public sealed record class TestId : IntId<TestId>;
}
