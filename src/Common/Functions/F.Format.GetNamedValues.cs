// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Pair each placeholder in <paramref name="formatString"/> with the value <see cref="Format{T}(string, T)"/> gives it.
	/// </summary>
	/// <param name="formatString">String holding the placeholders.</param>
	/// <param name="args">Values for the placeholders.</param>
	/// <returns>
	/// The name or number of each placeholder, including any <c>@</c>, with its value. A placeholder with no value is left out.
	/// </returns>
	internal static IEnumerable<KeyValuePair<string, object?>> GetNamedValues(string formatString, object?[] args)
	{
		var numbered = HasOnlyNumberedTemplates(formatString);
		return TemplateMatcherRegex()
			.Matches(formatString)
			.Where(m => IsPlaceholder(m.ValueSpan))
			.Select((m, i) => (Name: m.Groups["template"].Value, Index: numbered ? GetNumber(m) : i))
			.Where(x => x.Index < args.Length)
			.Select(x => KeyValuePair.Create(x.Name, args[x.Index]));
	}

	private static int GetNumber(Match m) =>
		int.Parse(m.Groups["template"].Value.TrimStart('@'), NumberStyles.Integer, CultureInfo.InvariantCulture);
}
