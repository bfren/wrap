// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Get the value for one placeholder from <paramref name="source"/>.
	/// </summary>
	/// <typeparam name="T">Source type.</typeparam>
	/// <param name="source">Array of values, or object whose properties hold the values.</param>
	/// <param name="template">Placeholder name or number, without braces.</param>
	/// <param name="templateNumber">Placeholder number, or 0 if <paramref name="template"/> is not a number.</param>
	/// <param name="numberedTemplates">Whether every placeholder in the format string is numbered.</param>
	/// <param name="replaceIndex">Index of the next array item for a named placeholder, moved on when one is used.</param>
	/// <returns>The value, or <see langword="null"/> if <paramref name="source"/> has none for this placeholder.</returns>
	private static object? GetValue<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(
		T source, string template, int templateNumber, bool numberedTemplates, ref int replaceIndex
	) =>
		source switch
		{
			// Source array - get specific item in array for numbered template
			Array arr when numberedTemplates && templateNumber < arr.Length && arr.GetValue(templateNumber) is object val =>
				val,

			// Source array - get next item in array for named template
			Array arr when !numberedTemplates && replaceIndex < arr.Length && arr.GetValue(replaceIndex++) is object val =>
				val,

			// Source array with no value for this template - stop here, or the arms below would read the array itself,
			// e.g. print its Length for '{Length}'
			Array =>
				null,

			// Source value - use it for the first template only, i.e. {0}, formatted below like any other value
			{ } obj when numberedTemplates && templateNumber == 0 =>
				obj,

			// Source object - get matching property value for named template
			{ } obj when !numberedTemplates && PropertyCache<T>.GetProperty(template)?.GetValue(obj) is object val =>
				val,

			// Nothing matches
			_ =>
				null
		};
}
