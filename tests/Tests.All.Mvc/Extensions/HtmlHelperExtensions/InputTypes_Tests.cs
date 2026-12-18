// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;

namespace Wrap.Mvc.HtmlHelperExtensions_Tests;

/// <summary>
/// A browser shows a date, time or number input as blank unless its value has the one format HTML allows, whatever the
/// culture, so saving the form would lose the value.
/// </summary>
[Collection(nameof(DisplayCultureCollection))]
public partial class InputTypes_Tests
{
	// th-TH has its own calendar, in which 2026 is 2569
	public static TheoryData<string> Cultures =>
		["", "th-TH", "en-US"];

	private static readonly TestModel Model =
		new()
		{
			Date = new DateOnly(2026, 4, 3),
			When = new DateTime(2026, 4, 3, 14, 30, 15, 250),
			Time = new TimeOnly(14, 30, 15),
			Price = 1234.5m
		};

	private static DisplayCultureScope SetCulture(string name) =>
		new(name.Length == 0 ? DisplayCultureScope.Unusual : CultureInfo.GetCultureInfo(name));

	private static string Input(string name, string type, string value) =>
		$"""<input id="{name}" name="{name}" type="{type}" value="{value}" /><input name="__Invariant" type="hidden" value="{name}" />""";

	// post the rendered inputs back as a browser does
	private static object? Bind<T>(string html, string name)
	{
		var fields = InputPattern().Matches(html)
			.GroupBy(x => x.Groups["name"].Value, x => x.Groups["value"].Value)
			.ToDictionary(x => x.Key, x => new StringValues([.. x]));
		var provider = new FormValueProvider(BindingSource.Form, new FormCollection(fields), F.DisplayCulture);
		return new MaybeModelBinder<T>().GetValue(provider, name).bindingResult.Model;
	}

	[Theory]
	[MemberData(nameof(Cultures))]
	public void Writes_The_Format_Html_Requires(string culture)
	{
		// Arrange
		using var scope = SetCulture(culture);

		// Act
		var r0 = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Date, new { type = "date" }));
		var r1 = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.When, new { type = "date" }));
		var r2 = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.When, new { type = "datetime-local" }));
		var r3 = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Time, new { type = "time" }));
		var r4 = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Price, new { type = "number" }));
		var r5 = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Price, new Dictionary<string, object> { ["type"] = "range" }));

		// Assert
		Assert.Equal(Input("Date", "date", "2026-04-03"), r0);
		Assert.Equal(Input("When", "date", "2026-04-03"), r1);
		Assert.Equal(Input("When", "datetime-local", "2026-04-03T14:30:15.25"), r2);
		Assert.Equal(Input("Time", "time", "14:30:15"), r3);
		Assert.Equal(Input("Price", "number", "1234.5"), r4);
		Assert.Equal(Input("Price", "range", "1234.5"), r5);
	}

	[Theory]
	[MemberData(nameof(Cultures))]
	public void Binds_Back_To_The_Same_Value(string culture)
	{
		// Arrange
		using var scope = SetCulture(culture);

		// Act
		var r0 = Bind<DateOnly>(Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Date, new { type = "date" })), "Date");
		var r1 = Bind<DateTime>(Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.When, new { type = "datetime-local" })), "When");
		var r2 = Bind<TimeOnly>(Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Time, new { type = "time" })), "Time");
		var r3 = Bind<decimal>(Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Price, new { type = "number" })), "Price");

		// Assert
		Assert.Equal(Model.Date, r0);
		Assert.Equal(Model.When, r1);
		Assert.Equal(Model.Time, r2);
		Assert.Equal(Model.Price, r3);
	}

	[Fact]
	public void Marks_The_Name_With_Its_Prefix()
	{
		// Arrange

		// Act
		var result = Rendering_Tests.Render(Model, "Address", html => html.TextBoxForMaybe(x => x.Price, new { type = "number" }));

		// Assert
		Assert.EndsWith("""<input name="__Invariant" type="hidden" value="Address.Price" />""", result, StringComparison.Ordinal);
	}

	[Fact]
	public void None_Is_Empty()
	{
		// Arrange

		// Act
		var result = Rendering_Tests.Render(new TestModel(), "", html => html.TextBoxForMaybe(x => x.Date, new { type = "date" }));

		// Assert
		Assert.Equal(Input("Date", "date", ""), result);
	}

	[Theory]
	[InlineData("text")]
	[InlineData("hidden")]
	public void Other_Types_Use_DisplayCulture(string type)
	{
		// Arrange
		using var scope = new DisplayCultureScope();

		// Act
		var result = Rendering_Tests.Render(Model, "", html => html.TextBoxForMaybe(x => x.Price, new { type }));

		// Assert
		Assert.Equal($"""<input id="Price" name="Price" type="{type}" value="1234,5" />""", result);
	}

	[GeneratedRegex("name=\"(?<name>[^\"]*)\" type=\"[^\"]*\" value=\"(?<value>[^\"]*)\"")]
	private static partial Regex InputPattern();

	public sealed record class TestModel
	{
		public Maybe<DateOnly> Date { get; init; }

		public Maybe<DateTime> When { get; init; }

		public Maybe<TimeOnly> Time { get; init; }

		public Maybe<decimal> Price { get; init; }
	}
}
