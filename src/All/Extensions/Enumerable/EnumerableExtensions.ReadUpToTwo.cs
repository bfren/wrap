// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Read at most two items from <paramref name="items"/>, to tell whether it holds none, one, or more than one.
	/// </summary>
	/// <remarks>
	/// Replaces <c>Take(2).ToArray()</c>, which allocates an iterator and an array on every call. A list is read by index,
	/// so it allocates nothing; any other sequence allocates only its enumerator, and an endless one is never walked.
	/// </remarks>
	/// <typeparam name="T">Item type.</typeparam>
	/// <param name="items">Sequence to read.</param>
	/// <returns>
	/// The number of items read (<c>0</c>, <c>1</c>, or <c>2</c> for more than one), and the first item,
	/// or <see langword="default"/> if there are none.
	/// </returns>
	internal static (int Count, T First) ReadUpToTwo<T>(IEnumerable<T> items)
	{
		if (items is IReadOnlyList<T> list)
		{
			return list.Count switch
			{
				0 =>
					(0, default!),

				var count =>
					(Math.Min(count, 2), list[0])
			};
		}

		using var enumerator = items.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return (0, default!);
		}

		var first = enumerator.Current;
		return (enumerator.MoveNext() ? 2 : 1, first);
	}
}
