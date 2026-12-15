// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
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
	/// A <see cref="Maybe{T}"/> of a nullable type, or of a monad other than a typed ID, is read as JSON, not with
	/// <see cref="F.DisplayCulture"/>, so a date, <see cref="bool"/> or decimal number may not bind back.
	/// The input is empty for <see cref="None"/> or when the view has no model, and an empty input binds back as
	/// <see cref="None"/>. As with any MVC text box, a value in ModelState (after a failed POST) is shown instead.
	/// </remarks>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">HTML helper.</param>
	/// <param name="expression">Expression that returns the <see cref="Maybe{T}"/> property, also used to name the input.</param>
	/// <param name="htmlAttributes">[Optional] HTML attributes for the input, for example <c>new { @class = "form-control" }</c>.</param>
	/// <returns>The text input element.</returns>
	public static IHtmlContent TextBoxForMaybe<TModel, T>(
		this IHtmlHelper<TModel> @this,
		Expression<Func<TModel, Maybe<T>>> expression,
		object? htmlAttributes = null
	)
	{
		var name = GetName(@this, expression);

		// Get the value, or an empty string for None
		var value = @this.ViewData.Model switch
		{
			// a monad prints as its record (Postcode { Value = … }), so write its inner value, which the binder reads back
			TModel model when GetMonad(expression, model) is Some<T>(var x) =>
				Convert.ToString(x is IMonad m ? m.Value : x, F.DisplayCulture) ?? string.Empty,

			_ =>
				string.Empty
		};

		return @this.TextBox(name, value, null, htmlAttributes);
	}
}
