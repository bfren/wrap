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
	// A placeholder with its braces, or failing that a doubled (escaped) brace. Spaces, format and alignment (a width
	// below 1,000,000) are what string.Format accepts. A name with any other character, such as '{max=5}', is text (#365)
	private const string Pattern =
		@"\{+[\w\.\[\]@]+ *(?:, *-?[0-9]{1,6} *)?(?::[^}]*)?\}+|\{\{|\}\}";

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
	/// A template is either numbered or named: if any placeholder has a name, a number in braces is text, so a regex such
	/// as <c>[0-9]{4}</c> takes no value.
	/// </remarks>
	/// <param name="template">Message template.</param>
	/// <returns>
	/// The parts, with escaped braces already halved, or the whole template as one text part if a placeholder's braces
	/// don't balance.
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

			var match = template.AsSpan(m.Index, m.Length);
			var open = match.Length - match.TrimStart('{').Length;
			var close = match.Length - match.TrimEnd('}').Length;
			if (open == match.Length || close == match.Length)
			{
				AddText(m.Index, 1);
				continue;
			}

			if (open % 2 != close % 2)
			{
				return [new(TemplatePartKind.Text, 0, template.Length)];
			}

			// Each pair of braces is one escaped brace: '{{name}}' is text, and '{{{name}}}' is a placeholder inside braces
			if (open % 2 == 0)
			{
				AddText(m.Index + (open / 2), m.Length - (open / 2) - (close / 2));
				continue;
			}

			AddText(m.Index, open / 2);
			var (start, length) = (m.Index + open - 1, m.Length - open - close + 2);
			if (TryParseNumber(match.Slice(open), out var number))
			{
				parts.Add(new(TemplatePartKind.Numbered, start, length, number));
				hasNumbers = true;
			}
			else
			{
				parts.Add(new(TemplatePartKind.Named, start, length, names++));
			}

			AddText(position - (close / 2), close / 2);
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
		var name = contents.TrimStart('@');

		// Check the first character, so a name isn't copied to a string only to find that it isn't a number
		return name[0] is >= '0' and <= '9' && int.TryParse(
			name.Slice(0, name.IndexOfAny(',', ':', '}')).TrimEnd(' ').ToString(),
			NumberStyles.None,
			CultureInfo.InvariantCulture,
			out number
		);
	}
}
