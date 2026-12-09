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
	/// Output a hidden HTML input holding the value of a monad property.
	/// </summary>
	/// <remarks>
	/// The input value is the string of <see cref="IMonad.Value"/>, written using <see cref="F.DisplayCulture"/>, or empty
	/// when the view has no model or the monad is <see langword="null"/>. A form sent with POST binds it back to the same
	/// value, as the model binders read form values with <see cref="F.DisplayCulture"/>. A form sent with GET puts it in
	/// the query string, which they read with the invariant culture, as ASP.NET Core does (#232).
	/// A plain property expression (<c>x => x.Id</c>) is read by reflection; anything else is compiled on each call.
	/// </remarks>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <typeparam name="TMonad">Monad type.</typeparam>
	/// <param name="this">HTML helper.</param>
	/// <param name="expression">Expression that returns the monad property, also used to name the input.</param>
	/// <returns>The hidden input element.</returns>
	public static IHtmlContent HiddenForMonad<TModel, TMonad>(this IHtmlHelper<TModel> @this, Expression<Func<TModel, TMonad>> expression)
		where TMonad : IMonad
	{
		// Use helper to generate input name
		var name = @this.NameFor(expression);

		// Get nullable value
		var value = @this.ViewData.Model switch
		{
			TModel model =>
				Convert.ToString(GetMonad(expression, model)?.Value, F.DisplayCulture),

			_ =>
				null
		};

		// Return hidden input
		return @this.Hidden(name, value ?? string.Empty);
	}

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
