// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Get the value for one placeholder from <paramref name="source"/>.
	/// </summary>
	/// <typeparam name="T">Source type.</typeparam>
	/// <param name="source">Array of values, or object whose properties hold the values.</param>
	/// <param name="formatString">String holding the placeholder.</param>
	/// <param name="placeholder">Placeholder read from <paramref name="formatString"/>.</param>
	/// <returns>
	/// The value from <see cref="GetDisplayValue"/>, or <see langword="null"/> if it is <see langword="null"/> or
	/// <paramref name="source"/> has none for this placeholder.
	/// </returns>
	private static object? GetValue<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(
		T source, string formatString, TemplatePart placeholder
	) =>
		source switch
		{
			Array arr when placeholder.Index < arr.Length =>
				GetDisplayValue(GetItem(arr, placeholder.Index)),

			// No value for this placeholder - stop here, or the arms below would read the array itself,
			// e.g. print its Length for '{Length}'
			Array =>
				null,

			// Source value - use it for {0} only
			{ } obj when placeholder.Kind is TemplatePartKind.Numbered =>
				placeholder.Index == 0 ? GetDisplayValue(obj) : null,

			// Source object - get matching property value for named placeholder
			{ } obj when PropertyCache<T>.GetProperty(GetPropertyName(formatString, placeholder)) is { } property =>
				GetDisplayValue(property.GetValue(obj)),

			// Nothing matches
			_ =>
				null
		};

	// Array.GetValue(int) throws for an array with more than one dimension, so read that one row by row (#319)
	private static object? GetItem(Array arr, int index) =>
		arr.Rank == 1 ? arr.GetValue(index) : arr.Cast<object?>().ElementAt(index);

	// '@' marks an object format in Serilog, and is not part of the name
	private static string GetPropertyName(string formatString, TemplatePart placeholder) =>
		placeholder.GetName(formatString).TrimStart('@').ToString();
}
