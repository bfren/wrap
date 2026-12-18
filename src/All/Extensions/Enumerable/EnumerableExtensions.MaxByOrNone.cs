// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the item with the largest key, without throwing if the list is empty.
	/// </summary>
	/// <remarks>
	/// Keys are compared with <see cref="Comparer{T}.Default"/>, which treats a <see langword="null"/> key as the smallest.
	/// The list is read once, and if several items share the largest key the first is returned.
	/// <see langword="null"/> items are skipped, and <paramref name="f"/> is called once for each of the others.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <typeparam name="TKey">Key type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <param name="f">Returns the key to compare an item by.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the item with the largest key, or <see cref="None"/> if the list is empty
	/// or every item is <see langword="null"/>.
	/// </returns>
	/// <exception cref="ArgumentNullException"><paramref name="this"/> is <see langword="null"/>.</exception>
	public static Maybe<T> MaxByOrNone<T, TKey>(this IEnumerable<T> @this, Func<T, TKey> f)
	{
		ArgumentNullException.ThrowIfNull(@this);

		// a loop, not AggregateOrNone, so each key is worked out once
		Maybe<T> best = M.None;
		TKey? bestKey = default;
		foreach (var x in @this)
		{
			if (x is null)
			{
				continue;
			}

			var key = f(x);
			if (best is None || Comparer<TKey>.Default.Compare(key, bestKey) > 0)
			{
				best = x;
				bestKey = key;
			}
		}

		return best;
	}
}
