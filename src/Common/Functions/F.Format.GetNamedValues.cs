// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Linq;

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
	internal static IEnumerable<KeyValuePair<string, object?>> GetNamedValues(string formatString, object?[] args) =>
		TemplateReader.Read(formatString)
			.Where(p => p.Kind is not TemplatePartKind.Text && p.Index < args.Length)
			.Select(p => KeyValuePair.Create(p.GetName(formatString).ToString(), args[p.Index]));
}
