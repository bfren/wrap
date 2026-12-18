// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Wrap.Extensions;

public static partial class LoggerExtensions
{
	/// <summary>
	/// Put the arguments of <paramref name="failure"/> in the order its numbered placeholders use them, because
	/// <c>Microsoft.Extensions.Logging</c> fills placeholders by position and ignores their numbers.
	/// </summary>
	/// <param name="failure">Failure to log.</param>
	/// <returns>
	/// One argument for each placeholder; or <see cref="Failure.Args"/> unchanged if there are no placeholders, or any of them
	/// is not a number that has an argument; or an empty array for <c>default(Failure)</c>.
	/// </returns>
	private static object?[] OrderArgs(Failure failure)
	{
		if (failure is not { Message: string message, Args: { Length: > 0 } args })
		{
			return failure.Args ?? []; // null for default(Failure)
		}

		var ordered = new List<object?>(args.Length);
		foreach (Match m in LogPlaceholderRegex().Matches(message))
		{
			var name = m.Groups["name"];
			if (!name.Success)
			{
				continue; // an escaped brace
			}

			// '@' marks an object format in Serilog, and is not part of the number
			if (!int.TryParse(name.ValueSpan.TrimStart('@'), NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number >= args.Length)
			{
				return args;
			}

			ordered.Add(args[number]);
		}

		return ordered.Count == 0 ? args : [.. ordered];
	}

	/// <summary>
	/// Match an escaped brace, or a placeholder as the logger reads it.
	/// </summary>
	/// <remarks>
	/// Not the same pattern as <c>F.Format</c>, which leaves out alignment (<c>{0,5}</c>): the logger needs an argument for
	/// every placeholder it finds, or it throws.
	/// </remarks>
	/// <returns>The placeholder regex.</returns>
	[GeneratedRegex(@"\{\{|\}\}|\{(?<name>[^{},:]*)([,:][^{}]*)?\}", RegexOptions.CultureInvariant)]
	private static partial Regex LogPlaceholderRegex();
}
