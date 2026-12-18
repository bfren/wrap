// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections;
using System.Linq;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Replace a list with its items as text, such as <c>[1, 2]</c>.
	/// </summary>
	/// <param name="value">Value for a placeholder.</param>
	/// <returns>
	/// The text from <see cref="JoinItems"/> in square brackets for a list, or any other <paramref name="value"/> unchanged,
	/// including <see langword="null"/>.
	/// </returns>
	private static object? GetDisplayValue(object? value) =>
		value switch
		{
			string or IFormattable =>
				value,

			IEnumerable list =>
				string.Concat("[", JoinItems(list), "]"),

			_ =>
				value
		};

	/// <summary>
	/// Filter <see langword="null"/> items from the list and join the remaining items with a comma and a space.
	/// </summary>
	/// <param name="list">List to join.</param>
	/// <returns>The items written with <see cref="DisplayCulture"/>, or an empty string if there are none.</returns>
	private static string JoinItems(IEnumerable list) =>
		string.Join(", ", list.OfType<object>().Select(x => Convert.ToString(x, DisplayCulture)));
}
