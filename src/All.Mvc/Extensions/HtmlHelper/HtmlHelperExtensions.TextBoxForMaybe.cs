// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Wrap.Mvc;

public static partial class HtmlHelperExtensions
{
	/// <summary>
	/// Output a text input holding the value of a <see cref="Maybe{T}"/> property, or nothing when it is <see cref="None"/>.
	/// </summary>
	/// <remarks>
	/// The value (or for a monad such as an ID, its <see cref="IMonad.Value"/>) is written using
	/// <see cref="F.DisplayCulture"/>, the culture <see cref="MaybeModelBinder{T}"/> reads form values with, so a form
	/// sent with POST binds it back with the same culture. A form sent with GET puts it in the query string, which the
	/// binder reads with the invariant culture, as ASP.NET Core does (#232). A date or time keeps only what its default
	/// format shows: a <see cref="TimeOnly"/> loses its seconds, and a <see cref="DateTime"/> its fractions of a second.
	/// An input whose <c>type</c> is <c>date</c>, <c>datetime-local</c>, <c>time</c>, <c>number</c> or <c>range</c> is
	/// written in the format HTML requires instead, such as <c>2026-04-03</c> or <c>42.5</c>, as a browser shows any other
	/// as blank. A hidden <c>__Invariant</c> input after it tells the binder to read the value with the invariant culture,
	/// as MVC's own inputs do. A <see cref="DateTimeOffset"/> needs a text input, as those types can't hold its offset.
	/// A <see cref="Maybe{T}"/> of a nullable type, or of a monad other than a typed ID, is read as JSON, not with
	/// <see cref="F.DisplayCulture"/>, so a date, <see cref="bool"/> or decimal number may not bind back.
	/// The input is empty for <see cref="None"/> or when the view has no model, and an empty input binds back as
	/// <see cref="None"/>. As with any MVC text box, a value in ModelState (after a failed POST) is shown instead.
	/// </remarks>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">HTML helper.</param>
	/// <param name="expression">Expression that returns the <see cref="Maybe{T}"/> property, also used to name the input.</param>
	/// <param name="htmlAttributes">[Optional] HTML attributes for the input, for example <c>new { @class = "form-control" }</c> or <c>new { type = "date" }</c>.</param>
	/// <returns>The text input element, followed by the hidden <c>__Invariant</c> input for a date, time or number type.</returns>
	public static IHtmlContent TextBoxForMaybe<TModel, T>(
		this IHtmlHelper<TModel> @this,
		Expression<Func<TModel, Maybe<T>>> expression,
		object? htmlAttributes = null
	)
	{
		var name = GetName(@this, expression);

		// a monad prints as its record (Postcode { Value = … }), so write its inner value, which the binder reads back
		var value = @this.ViewData.Model switch
		{
			TModel model when GetMonad(expression, model) is Some<T>(var x) =>
				x is IMonad m ? m.Value : x,

			_ =>
				null
		};

		// read the type from the finished input: HtmlHelper.AnonymousObjectToHtmlAttributes isn't trim-safe, so a native AOT
		// publish fails (IL2026)
		var input = @this.TextBox(name, GetText(value, null), null, htmlAttributes);
		if (input is not TagBuilder { Attributes: var attributes } || !attributes.TryGetValue("type", out var type) || !HasHtmlFormat(type))
		{
			return input;
		}

		var marker = new TagBuilder("input") { TagRenderMode = TagRenderMode.SelfClosing };
		marker.Attributes["name"] = C.InvariantField;
		marker.Attributes["type"] = "hidden";
		marker.Attributes["value"] = @this.NameFor(expression);
		return new HtmlContentBuilder()
			.AppendHtml(@this.TextBox(name, GetText(value, type), null, htmlAttributes))
			.AppendHtml(marker);
	}

	// the input types that take one format whatever the culture: a browser shows anything else as blank
	private static bool HasHtmlFormat(string? type) =>
		type is "date" or "datetime-local" or "time" or "number" or "range";

	private static string GetText(object? value, string? type) =>
		(type, value) switch
		{
			("date", DateOnly x) =>
				x.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),

			("date", DateTime x) =>
				x.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),

			("datetime-local", DateTime x) =>
				x.ToString("yyyy-MM-ddTHH:mm:ss.FFF", CultureInfo.InvariantCulture),

			("time", TimeOnly x) =>
				x.ToString("HH:mm:ss.FFF", CultureInfo.InvariantCulture),

			_ =>
				Convert.ToString(value, HasHtmlFormat(type) ? CultureInfo.InvariantCulture : F.DisplayCulture) ?? string.Empty
		};
}
