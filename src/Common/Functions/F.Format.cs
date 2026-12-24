// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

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
	/// and <c>{{name}}</c> is literal text. As in <c>string.Format</c>, <c>}}</c> is always written as one
	/// brace, so double any that should be kept. Alignment (<c>{A,8}</c> or <c>{A,-8}</c>) pads the value with spaces, as
	/// in <see cref="string.Format(IFormatProvider, string, object?[])"/>.
	/// </para>
	/// <para>
	/// A name can hold only letters, digits and the characters <c>_ . [ ] @</c>. Anything else in braces, such as
	/// <c>{first-name}</c> or <c>{max=5}</c>, is text: it is kept as written and uses up no value from an array.
	/// So is a number when any placeholder has a name, such as the <c>{4}</c> in <c>{Code} must match [0-9]{4}</c>.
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
		if (string.IsNullOrWhiteSpace(formatString))
		{
			return replaceIfNullOrWhiteSpace ?? string.Empty;
		}

		if (source is null or Array { Length: 0 })
		{
			return replaceIfNullOrWhiteSpace ?? formatString;
		}

		try
		{
			// Written with a pooled buffer, which applies the alignment and format as string.Format does
			var text = new DefaultInterpolatedStringHandler(formatString.Length, 0, DisplayCulture);
			foreach (var part in TemplateReader.Read(formatString))
			{
				if (part.Kind is TemplatePartKind.Text)
				{
					text.AppendFormatted(part.GetText(formatString));
				}
				else if (GetValue(source, formatString, part) is { } value)
				{
					text.AppendFormatted(value, part.GetAlignment(formatString), part.GetFormat(formatString));
				}
				else
				{
					// No value, so put the placeholder back
					text.AppendLiteral("{");
					text.AppendFormatted(part.GetNameAndAlignment(formatString).TrimStart('@'));
					text.AppendLiteral("}");
				}
			}

			return text.ToStringAndClear();
		}
		catch (Exception)
		{
			// Unsupported or invalid input, e.g. an unknown format specifier, or a property getter or list that throws:
			// formatting a message must never throw
			return formatString;
		}
	}
}
