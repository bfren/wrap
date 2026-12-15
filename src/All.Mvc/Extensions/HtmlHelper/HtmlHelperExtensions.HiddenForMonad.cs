// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Wrap.Mvc;

public static partial class HtmlHelperExtensions
{
	/// <summary>
	/// Output a hidden HTML input for a Monad value.
	/// </summary>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <typeparam name="TMonad">Monad type.</typeparam>
	/// <param name="this">HtmlHelper.</param>
	/// <param name="expression">Expression to return Monad property.</param>
	public static IHtmlContent HiddenForMonad<TModel, TMonad>(this IHtmlHelper<TModel> @this, Expression<Func<TModel, TMonad>> expression)
		where TMonad : IMonad
	{
		// Use helper to generate input name
		var name = GetName(@this, expression);

		// Get nullable value
		var value = @this.ViewData.Model switch
		{
			TModel model =>
				GetMonad(expression, model)?.Value.ToString(),

			_ =>
				null
		};

		// Return hidden input
		return @this.Hidden(name, value ?? string.Empty);
	}

	// `NameFor` includes the template's prefix, as `Prefix.Name` or `Prefix[0].Name`, but `Hidden` adds it itself, so take it off
	private static string GetName<TModel, TProperty>(IHtmlHelper<TModel> html, Expression<Func<TModel, TProperty>> expression) =>
		(html.NameFor(expression), html.ViewData.TemplateInfo.HtmlFieldPrefix) switch
		{
			(var name, null or "") =>
				name,

			(var name, var prefix) when name.Length > prefix.Length && name[prefix.Length] == '.' =>
				name[(prefix.Length + 1)..],

			(var name, var prefix) =>
				name[prefix.Length..]
		};

	// read plain `x => x.Property` lambdas by reflection: compiling the expression on every render is slow
	// a null property comes back as null, not through the compile path
	private static TMonad GetMonad<TModel, TMonad>(Expression<Func<TModel, TMonad>> expression, TModel model) =>
		expression.Body switch
		{
			MemberExpression { Member: PropertyInfo property, Expression: ParameterExpression } =>
				(TMonad)property.GetValue(model)!,

			_ =>
				expression.Compile().Invoke(model)
		};
}
