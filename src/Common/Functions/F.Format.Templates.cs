// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Wrap;

public static partial class F
{
	private static bool HasOnlyNumberedTemplates(string formatString)
	{
		// EnumerateMatches allocates nothing, where Matches builds an object and its groups for every placeholder
		foreach (var m in TemplateMatcherRegex().EnumerateMatches(formatString))
		{
			var match = formatString.AsSpan(m.Index, m.Length);
			if (IsPlaceholder(match) && !IsNumbered(match))
			{
				return false;
			}
		}

		return true;
	}

	// Each pair of opening braces is one escaped brace, so an odd number leaves one to open a placeholder:
	// '{name}' and '{{{name}}}' are placeholders, and '{{name}}' is text
	private static bool IsPlaceholder(ReadOnlySpan<char> match) =>
		(match.Length - match.TrimStart('{').Length) % 2 == 1;

	// '@' marks an object format in Serilog, and is not part of the number. The number is read with the invariant
	// culture, not DisplayCulture, because {0} is part of the template, not text people read (#277)
	private static bool IsNumbered(ReadOnlySpan<char> match)
	{
		var template = match.TrimStart('{').TrimStart('@');
		var number = template[..template.IndexOfAny(',', ':', '}')];
		return int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
	}

	/// <summary>
	/// Match a placeholder with its surrounding braces, or failing that a doubled (escaped) brace.
	/// </summary>
	/// <remarks>
	/// Thanks to James Newton-King, whose FormatWith inspired <see cref="Format{T}(string, T, string?)"/>.
	/// </remarks>
	/// <returns>The placeholder regex.</returns>
	[GeneratedRegex(TemplatePattern.Value, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex TemplateMatcherRegex();
}
