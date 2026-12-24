// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

/// <summary>
/// What a <see cref="TemplatePart"/> is.
/// </summary>
internal enum TemplatePartKind
{
	/// <summary>Text to write as it is.</summary>
	Text,

	/// <summary>A placeholder with a name, filled by position from an array or by property name from an object.</summary>
	Named,

	/// <summary>A placeholder with a number, filled by that index.</summary>
	Numbered
}

/// <summary>
/// Part of a message template, from <c>TemplateReader.Read</c>.
/// </summary>
/// <remarks>
/// It holds only its place in the template, so reading a template copies no text. Pass each method the same template.
/// </remarks>
/// <param name="kind">What the part is.</param>
/// <param name="start">Where it starts in the template, including the opening brace of a placeholder.</param>
/// <param name="length">Its length, including the braces of a placeholder.</param>
/// <param name="index">Index of the value for a placeholder, not used for text.</param>
// A struct, so all the parts of a template are one allocation: the list that holds them (#365)
internal readonly struct TemplatePart(TemplatePartKind kind, int start, int length, int index = -1)
{
	/// <summary>
	/// Gets what the part is.
	/// </summary>
	internal TemplatePartKind Kind =>
		kind;

	/// <summary>
	/// Gets the index in an array of the value for a placeholder: its number, or its position if it has a name. It is <c>-1</c> for text.
	/// </summary>
	internal int Index =>
		index;

	/// <summary>
	/// Keep a placeholder in the text, with its braces.
	/// </summary>
	/// <returns>The same part of the template as text.</returns>
	internal TemplatePart AsText() =>
		new(TemplatePartKind.Text, start, length);

	/// <summary>
	/// Get the part as it is in the template.
	/// </summary>
	/// <param name="template">Message template.</param>
	/// <returns>The text, including the braces of a placeholder.</returns>
	internal ReadOnlySpan<char> GetText(string template) =>
		template.AsSpan(start, length);

	/// <summary>
	/// Get the name or number of a placeholder.
	/// </summary>
	/// <param name="template">Message template.</param>
	/// <returns>The name or number, including any <c>@</c>.</returns>
	internal ReadOnlySpan<char> GetName(string template) =>
		Before(GetNameAndAlignment(template), ',').TrimEnd(' ');

	/// <summary>
	/// Get a placeholder without its braces and format.
	/// </summary>
	/// <param name="template">Message template.</param>
	/// <returns>The name or number, including any <c>@</c>, and the alignment if it has one, such as <c>Total,8</c>.</returns>
	internal ReadOnlySpan<char> GetNameAndAlignment(string template) =>
		Before(template.AsSpan(start + 1, length - 2), ':');

	/// <summary>
	/// Get the alignment of a placeholder.
	/// </summary>
	/// <param name="template">Message template.</param>
	/// <returns>
	/// The shortest length to write: negative to pad on the right, or <c>0</c> if the placeholder has no alignment.
	/// </returns>
	internal int GetAlignment(string template)
	{
		var text = GetNameAndAlignment(template);
		return text.IndexOf(',') switch
		{
			-1 =>
				0,

			var comma =>
				int.Parse(text.Slice(comma + 1).ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture)
		};
	}

	/// <summary>
	/// Get the format of a placeholder.
	/// </summary>
	/// <param name="template">Message template.</param>
	/// <returns>The text after the colon, such as <c>0.00</c>, or <see langword="null"/> if there is no colon.</returns>
	internal string? GetFormat(string template)
	{
		var text = template.AsSpan(start + 1, length - 2);
		return text.IndexOf(':') switch
		{
			-1 =>
				null,

			var colon =>
				text.Slice(colon + 1).ToString()
		};
	}

	private static ReadOnlySpan<char> Before(ReadOnlySpan<char> text, char separator) =>
		text.IndexOf(separator) switch
		{
			-1 =>
				text,

			var x =>
				text.Slice(0, x)
		};
}
