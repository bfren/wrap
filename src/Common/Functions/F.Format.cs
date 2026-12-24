// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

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
	/// and <c>{{name}}</c> is literal text. Alignment (<c>{A,8}</c> or <c>{A,-8}</c>) pads the value with spaces, as in
	/// <see cref="string.Format(IFormatProvider, string, object?[])"/>. Mixed numbered and named placeholders are not
	/// supported.
	/// </para>
	/// <para>
	/// A name can hold only letters, digits and the characters <c>_ . [ ] @</c>. Anything else in braces, such as
	/// <c>{first-name}</c> or <c>{max=5}</c>, is text: it is kept as written and uses up no value from an array.
	/// </para>
	/// <para>
	/// This method never throws: unsupported or invalid input, or a property getter, list or <c>ToString()</c> that throws, returns <paramref name="formatString"/> unchanged.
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
			// EnumerateMatches allocates nothing, where Replace builds an object and its groups for every placeholder
			var text = new StringBuilder();
			var position = 0;
			foreach (var m in TemplateMatcherRegex().EnumerateMatches(formatString))
			{
				// Add the text between the last match and this one
				_ = text.Append(formatString, position, m.Index - position);
				position = m.Index + m.Length;

				var match = formatString.AsSpan(m.Index, m.Length);
				var withoutStart = match.TrimStart('{');
				var inner = withoutStart.TrimEnd('}');

				// A doubled brace outside a placeholder is an escaped brace, as in string.Format
				if (inner.IsEmpty)
				{
					_ = text.Append(match[0]);
					continue;
				}

				// Each pair of braces is one escaped brace, so '{{name}}' is text and '{{{name}}}' is a placeholder inside braces
				var (start, end) = (match.Length - withoutStart.Length, withoutStart.Length - inner.Length);
				if (start % 2 != end % 2)
				{
					throw new FormatException("Unbalanced braces.");
				}

				_ = text.Append('{', start / 2);
				if (start % 2 == 0)
				{
					_ = text.Append(inner);
				}
				else
				{
					// Split the value inside the braces, e.g. "A,8:0.00", into its name or number, alignment and format
					// Remove any @ symbols from the start - used by Serilog to denote an object format but breaks the following
					var colon = inner.IndexOf(':');
					var aligned = (colon < 0 ? inner : inner[..colon]).TrimStart('@');
					var comma = aligned.IndexOf(',');
					var template = (comma < 0 ? aligned : aligned[..comma]).TrimEnd(' ').ToString();
					var width = comma < 0
						? 0
						: int.Parse(aligned[(comma + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture);
					var format = colon < 0 ? null : inner[(colon + 1)..].ToString();
					_ = int.TryParse(template, NumberStyles.Integer, CultureInfo.InvariantCulture, out var templateNumber);

					// Apply any format the way string.Format would, or put the placeholder back
					_ = GetValue(source, template, templateNumber, numberedTemplates, ref replaceIndex) switch
					{
						IFormattable x =>
							text.Append(Align(x.ToString(format, DisplayCulture), width)),

						{ } x =>
							text.Append(Align(x.ToString(), width)),

						null =>
							text.Append('{').Append(aligned).Append('}')
					};
				}

				_ = text.Append('}', end / 2);
			}

			return text.Append(formatString, position, formatString.Length - position).ToString();
		}
		catch (Exception)
		{
			// Unsupported or invalid input, e.g. an unknown format specifier, or a property getter or list that throws:
			// formatting a message must never throw
			return formatString;
		}
	}

	/// <summary>
	/// Pad <paramref name="value"/> with spaces, as the alignment in <c>{0,8}</c> does.
	/// </summary>
	/// <param name="value">Text to pad.</param>
	/// <param name="width">Shortest length to return: negative pads on the right, and <c>0</c> does not pad.</param>
	/// <returns>
	/// The padded text, or <paramref name="value"/> unchanged if it is already long enough. A <see langword="null"/>
	/// <paramref name="value"/> counts as an empty string.
	/// </returns>
	private static string Align(string? value, int width) =>
		width < 0 ? (value ?? string.Empty).PadRight(-width) : (value ?? string.Empty).PadLeft(width);
}
