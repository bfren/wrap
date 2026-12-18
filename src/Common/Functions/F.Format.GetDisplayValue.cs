// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections;

namespace Wrap;

public static partial class F
{
	private const string NullText =
		"(null)";

	/// <summary>
	/// Replace <see langword="null"/> and lists with text, as <c>Microsoft.Extensions.Logging</c> does.
	/// </summary>
	/// <param name="value">Value for a placeholder.</param>
	/// <returns>
	/// <c>(null)</c> for <see langword="null"/>; the items of a list written with <see cref="DisplayCulture"/> and separated by
	/// commas; or any other <paramref name="value"/> unchanged.
	/// </returns>
	private static object GetDisplayValue(object? value) =>
		value switch
		{
			null =>
				NullText,

			string or IFormattable =>
				value,

			IEnumerable list =>
				string.Join(", ", Array.ConvertAll([.. list], ConvertToString)),

			_ =>
				value
		};

	private static string? ConvertToString(object? obj) =>
		obj is null
			? NullText
			: Convert.ToString(obj, DisplayCulture);
}
