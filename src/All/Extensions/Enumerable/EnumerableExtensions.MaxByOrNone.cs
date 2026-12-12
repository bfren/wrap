// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the item with the largest key, without throwing if the list is empty.
	/// </summary>
	/// <remarks>
	/// Keys are compared with <see cref="Comparer{T}.Default"/>, which treats a <see langword="null"/> key as the smallest.
	/// The list is read once, and if several items share the largest key the first is returned.
	/// <paramref name="f"/> is called more than once for most items, so it should be cheap and have no side effects.
	/// <see langword="null"/> items are skipped, so <paramref name="f"/> is never given one.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <typeparam name="TKey">Key type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <param name="f">Returns the key to compare an item by.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the item with the largest key, or <see cref="None"/> if the list is empty
	/// or every item is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> MaxByOrNone<T, TKey>(this IEnumerable<T> @this, Func<T, TKey> f) =>
		@this
			.Where(x => x is not null)
			.AggregateOrNone(
				(a, b) => Comparer<TKey>.Default.Compare(f(b), f(a)) > 0 ? b : a
			);
}
