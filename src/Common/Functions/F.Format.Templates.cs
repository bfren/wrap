// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Wrap;

public static partial class F
{
	private static bool HasOnlyNumberedTemplates(string formatString) =>
		TemplateMatcherRegex().Matches(formatString).All(m => !IsPlaceholder(m) || IsNumbered(m));

	// Each pair of opening braces is one escaped brace, so an odd number leaves one to open a placeholder:
	// '{name}' and '{{{name}}}' are placeholders, and '{{name}}' is text
	private static bool IsPlaceholder(Match m) =>
		m.Groups["template"].Success && m.Groups["start"].Captures.Count % 2 == 1;

	// '@' marks an object format in Serilog, and is not part of the number
	private static bool IsNumbered(Match m) =>
		int.TryParse(m.Groups["template"].Value.TrimStart('@'), NumberStyles.Integer, CultureInfo.InvariantCulture, out _);

	/// <summary>
	/// Match a placeholder with its surrounding braces, or failing that a doubled (escaped) brace.
	/// </summary>
	/// <remarks>
	/// Thanks to James Newton-King, whose FormatWith inspired <see cref="Format{T}(string, T, string?)"/>.
	/// </remarks>
	/// <returns>The placeholder regex.</returns>
	[GeneratedRegex("(?<start>\\{)+(?<template>[\\w\\.\\[\\]@]+)(?<format>:[^}]+)?(?<end>\\})+|\\{\\{|\\}\\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex TemplateMatcherRegex();
}
