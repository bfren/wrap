// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Wrap.Mvc;

public static partial class HtmlHelperExtensions
{
	/// <summary>
	/// Output a hidden HTML input holding the value of a monad property.
	/// </summary>
	/// <remarks>
	/// The input value is the string of <see cref="IMonad.Value"/>, written using <see cref="F.DisplayCulture"/>, or empty
	/// when the view has no model or the monad is <see langword="null"/>. A form sent with POST binds it back with the
	/// same culture, as the model binders read form values with <see cref="F.DisplayCulture"/>. A form sent with GET puts
	/// it in the query string, which they read with the invariant culture, as ASP.NET Core does (#232).
	/// A date or time keeps only what its default format shows: a <see cref="TimeOnly"/> loses its seconds, and a
	/// <see cref="DateTime"/> its fractions of a second.
	/// A plain property expression (<c>x => x.Id</c>) is read by reflection. A longer path (<c>x => x.Items[0].Id</c>) is
	/// slower, and anything else, such as a method call, is slowest, as it is compiled on each call.
	/// </remarks>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <typeparam name="TMonad">Monad type.</typeparam>
	/// <param name="this">HTML helper.</param>
	/// <param name="expression">Expression that returns the monad property, also used to name the input.</param>
	/// <returns>The hidden input element.</returns>
	public static IHtmlContent HiddenForMonad<TModel, TMonad>(this IHtmlHelper<TModel> @this, Expression<Func<TModel, TMonad>> expression)
		where TMonad : IMonad
	{
		var name = GetName(@this, expression);

		var value = @this.ViewData.Model switch
		{
			TModel model =>
				Convert.ToString(GetMonad(expression, model)?.Value, F.DisplayCulture),

			_ =>
				null
		};

		return @this.Hidden(name, value ?? string.Empty);
	}

	// `NameFor` includes the template's prefix, as `Prefix.Name` or `Prefix[0].Name`, but `Hidden`, `TextBox` and `CheckBox`
	// add it themselves, so take it off
	// not ModelExpressionProvider.GetExpressionText, which has no prefix: it isn't trim-safe, so a native AOT publish warns (IL2072)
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

	// read plain `x => x.Property` lambdas by reflection, and interpret longer paths such as `x => x.Items[0].Id`: each is
	// used once, and compiling one on every render takes about ten times as long
	// a null property comes back as null, not through the interpreter
	private static TMonad GetMonad<TModel, TMonad>(Expression<Func<TModel, TMonad>> expression, TModel model) =>
		expression.Body switch
		{
			MemberExpression { Member: PropertyInfo property, Expression: ParameterExpression } =>
				(TMonad)property.GetValue(model)!,

			_ =>
				expression.Compile(preferInterpretation: IsPath(expression.Body)).Invoke(model)
		};

	// the interpreter can't run a method that takes a span, such as Contains on an array, so compile anything but a plain path
	private static bool IsPath(Expression? expression) =>
		expression switch
		{
			null or ParameterExpression or ConstantExpression =>
				true,

			MemberExpression x =>
				IsPath(x.Expression),

			BinaryExpression { NodeType: ExpressionType.ArrayIndex } x =>
				IsPath(x.Left) && IsPath(x.Right),

			MethodCallExpression { Method: { IsSpecialName: true, Name: "get_Item" } } x =>
				IsPath(x.Object) && x.Arguments.All(IsPath),

			_ =>
				false
		};
}
