// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Check the inputs, and try <see cref="string.Format(IFormatProvider, string, object?[])"/> first when it can do the job (much faster).
	/// </summary>
	/// <typeparam name="T">Source type.</typeparam>
	/// <param name="formatString">String to format.</param>
	/// <param name="source">Array of values, or object whose properties hold the values.</param>
	/// <param name="replaceIfNullOrEmpty">Value to return if <paramref name="formatString"/> is <see langword="null"/> or white space,
	/// or <paramref name="source"/> is <see langword="null"/> or an empty array.</param>
	/// <returns>
	/// The value to return early if the inputs are empty or <see cref="string.Format(IFormatProvider, string, object?[])"/> succeeds,
	/// or <see langword="null"/> if <see cref="Format{T}(string, T, string?)"/> should carry on.
	/// </returns>
	internal static string? Check<T>(string formatString, T source, string? replaceIfNullOrEmpty)
	{
		// Return if format string is null or empty
		if (string.IsNullOrWhiteSpace(formatString))
		{
			return replaceIfNullOrEmpty ?? string.Empty;
		}

		// Return if source is null or an empty array
		if (source is null)
		{
			return replaceIfNullOrEmpty ?? formatString;
		}
		else if (source is Array arr)
		{
			if (arr.Length == 0)
			{
				return replaceIfNullOrEmpty ?? formatString;
			}

			// Attempt to use string.Format - named templates always make it throw, so skip it for them
			if (HasOnlyNumberedTemplates(formatString))
			{
				try
				{
					return string.Format(DisplayCulture, formatString, [.. arr]);
				}
				catch (Exception)
				{
					// Do nothing - null return will cause Format function to continue
				}
			}
		}

		return null;
	}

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
		// Switch on the source type, using variety of methods to get this template's value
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

	private static bool HasOnlyNumberedTemplates(string formatString)
	{
		foreach (Match m in TemplateMatcherRegex().Matches(formatString))
		{
			// skip escaped braces, e.g. '{{name}}', which are text and not placeholders
			if (m.Groups["template"].Success && m.Groups["start"].Captures.Count % 2 == 1 && !int.TryParse(m.Groups["template"].Value.TrimStart('@'), NumberStyles.Integer, DisplayCulture, out _))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Match a placeholder with its surrounding braces, or failing that a doubled (escaped) brace.
	/// </summary>
	/// <remarks>
	/// Thanks James Newton-King!
	/// </remarks>
	/// <returns>The placeholder regex.</returns>
	[GeneratedRegex("(?<start>\\{)+(?<template>[\\w\\.\\[\\]@]+)(?<format>:[^}]+)?(?<end>\\})+|\\{\\{|\\}\\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex TemplateMatcherRegex();
}
