// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Wrap;

/// <summary>
/// Reads message templates: the one place that decides what is a placeholder, for <c>F.Format</c>, logging and
/// <c>[Failure]</c>.
/// </summary>
// Also compiled into Generators.csproj, which can't reference Common, so this has to build for netstandard2.0 too
internal static partial class TemplateReader
{
	// A doubled (escaped) brace, or failing that a placeholder with its braces. Spaces, format and alignment (a width
	// below 1,000,000) are what string.Format accepts. A name with any other character, as in '{max=5}', is text (#365)
	private const string Pattern =
		@"\{\{|\}\}|\{[\w\.\[\]@]+ *(?:, *-?[0-9]{1,6} *)?(?::[^{}]*)?\}";

#if NET
	[GeneratedRegex(Pattern)]
	private static partial Regex Matcher();
#else
	private static readonly Regex Matcher =
		new(Pattern);
#endif

	/// <summary>
	/// Split a template into text and placeholders, in order.
	/// </summary>
	/// <remarks>
	/// A template is either numbered or named: if any placeholder has a name, a number in braces is text, so a regex
	/// such as <c>[0-9]{4}</c> takes no value.
	/// </remarks>
	/// <param name="template">Message template.</param>
	/// <returns>
	/// The parts, with escaped braces already halved. A brace that is not escaped or part of a placeholder is text.
	/// </returns>
	internal static List<TemplatePart> Read(string template)
	{
		// Room for three placeholders with text around them, so most messages allocate the list once
		var parts = new List<TemplatePart>(8);
		var (position, names, hasNumbers) = (0, 0, false);

#if NET
		// EnumerateMatches allocates nothing, where Matches builds an object and its groups for every match
		foreach (var m in Matcher().EnumerateMatches(template))
#else
		foreach (Match m in Matcher.Matches(template))
#endif
		{
			AddText(position, m.Index - position);
			position = m.Index + m.Length;

			// Read from left to right, as string.Format does, so '{{{name}}}' is a placeholder between escaped braces
			if (template[m.Index + 1] is '{' or '}')
			{
				AddText(m.Index, 1);
			}
			else if (TryParseNumber(template.AsSpan(m.Index + 1), out var number))
			{
				parts.Add(new(TemplatePartKind.Numbered, m.Index, m.Length, number));
				hasNumbers = true;
			}
			else
			{
				parts.Add(new(TemplatePartKind.Named, m.Index, m.Length, names++));
			}
		}

		AddText(position, template.Length - position);

		return names > 0 && hasNumbers
			? parts.ConvertAll(p => p.Kind is TemplatePartKind.Numbered ? p.AsText() : p)
			: parts;

		void AddText(int start, int length)
		{
			if (length > 0)
			{
				parts.Add(new(TemplatePartKind.Text, start, length));
			}
		}
	}

	// Any '@' marks an object format in Serilog, and is not part of the number. The number is read with the invariant
	// culture, not DisplayCulture, because {0} is part of the template, not text people read (#277)
	private static bool TryParseNumber(ReadOnlySpan<char> contents, out int number)
	{
		number = 0;
		var text = contents.TrimStart('@');
		var name = text.Slice(0, text.IndexOfAny(',', ':', '}')).TrimEnd(' ');
		if (name.IsEmpty || !name.TrimStart("0123456789".AsSpan()).IsEmpty)
		{
			return false;
		}

		// Too big for an int is still a number, but no array is long enough to have a value for it
		if (!int.TryParse(name.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out number))
		{
			number = int.MaxValue;
		}

		return true;
	}
}
