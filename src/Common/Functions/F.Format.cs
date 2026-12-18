// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

namespace Wrap;

public static partial class F
{
	/// <inheritdoc cref="Format{T}(string, T, string?)"/>
	public static string Format<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string formatString, T source) =>
		Format(formatString, source, null);

	/// <summary>
	/// Format a string like <see cref="string.Format(IFormatProvider, string, object?[])"/>, with named as well as numbered placeholders.
	/// </summary>
	/// <remarks>
	/// <para>
	/// When <paramref name="source"/> is an array and the placeholders are named, the values are inserted in order,
	/// whatever the names. When it is any other object, each named placeholder takes the value of the public property
	/// with that name (an exact match first, otherwise ignoring case), looked up on <typeparamref name="T"/> rather than the runtime type. A placeholder with no matching value is left in place.
	/// </para>
	/// <para>
	/// A value that is <see langword="null"/> leaves its placeholder in place, and a list is written as its items, such as <c>[1, 2]</c>, ignoring any
	/// format specifier. Items that are <see langword="null"/> are left out.
	/// </para>
	/// <para>
	/// Format specifiers (<c>{A:0.00}</c>) use <see cref="DisplayCulture"/>. Braces outside placeholders are kept as written,
	/// and <c>{{name}}</c> is literal text. Alignment (<c>{A,3}</c>) and mixed numbered and named placeholders are not supported.
	/// This method never throws: unsupported or invalid input, or a property getter that throws, returns <paramref name="formatString"/> unchanged.
	/// </para>
	/// <para>
	/// Inspired by James Newton-King's <see href="https://james.newtonking.com/archive/2008/03/28/formatwith-2-0-string-formatting-with-named-variables/">FormatWith 2.0</see>,
	/// (significantly) altered to work without requiring DataBinder.
	/// </para>
	/// </remarks>
	/// <typeparam name="T">Source type.</typeparam>
	/// <param name="formatString">String to format.</param>
	/// <param name="source">Array of values, or object whose properties hold the values.</param>
	/// <param name="replaceIfNullOrWhiteSpace">Value to return if <paramref name="formatString"/> is <see langword="null"/> or white space,
	/// or <paramref name="source"/> is <see langword="null"/> or an empty array.</param>
	/// <returns>
	/// The formatted string; <paramref name="replaceIfNullOrWhiteSpace"/> if the inputs are empty (or, when it is <see langword="null"/>,
	/// <see cref="string.Empty"/> for an empty <paramref name="formatString"/> and <paramref name="formatString"/> for an empty
	/// <paramref name="source"/>); or <paramref name="formatString"/> unchanged if it cannot be formatted.
	/// </returns>
	public static string Format<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(string formatString, T source, string? replaceIfNullOrWhiteSpace)
	{
		if (ShortCircuit(formatString, source, replaceIfNullOrWhiteSpace) is string result)
		{
			return result;
		}

		var replaceIndex = 0; // keeps track of replace loop so we can match named template values with an array source
		var numberedTemplates = HasOnlyNumberedTemplates(formatString);

		// Write the final text directly: passing the template on to string.Format would make it read any
		// brace this regex does not recognise, e.g. '{max=5}', and throw or use the wrong value
		try
		{
			return TemplateMatcherRegex().Replace(formatString, m =>
			{
				// A doubled brace outside a placeholder is an escaped brace, as in string.Format
				if (!m.Groups["template"].Success)
				{
					return m.Value[..1];
				}

				// Each pair of braces is one escaped brace, so '{{name}}' is text and '{{{name}}}' is a placeholder inside braces
				var (start, end) = (m.Groups["start"].Captures.Count, m.Groups["end"].Captures.Count);
				var (before, after) = (new string('{', start / 2), new string('}', end / 2));
				if (start % 2 != end % 2)
				{
					throw new FormatException("Unbalanced braces.");
				}

				if (start % 2 == 0)
				{
					return before + m.Groups["template"].Value + m.Groups["format"].Value + after;
				}

				// This is the value inside the braces, e.g. "0" in "{0}" or "A" in "{A}"
				// Remove any @ symbols from the start - used by Serilog to denote an object format but breaks the following
				var template = m.Groups["template"].Value.TrimStart('@');
				_ = int.TryParse(template, NumberStyles.Integer, CultureInfo.InvariantCulture, out var templateNumber);

				var value = GetValue(source, template, templateNumber, numberedTemplates, ref replaceIndex);

				// Apply any format (the text after ':') the way string.Format would, or put the placeholder back
				var format = m.Groups["format"].Success ? m.Groups["format"].Value[1..] : null;
				return before + value switch
				{
					IFormattable x =>
						x.ToString(format, DisplayCulture),

					{ } x =>
						x.ToString(),

					null =>
						$"{{{template}}}"
				} + after;
			});
		}
		catch (Exception e) when (e is FormatException or TargetInvocationException)
		{
			// Unsupported or invalid input, e.g. an unknown format specifier, or a property getter that throws:
			// formatting a message must never throw
			return formatString;
		}
	}
}
