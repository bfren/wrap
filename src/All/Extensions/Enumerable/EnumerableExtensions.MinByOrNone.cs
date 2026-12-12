// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the item with the smallest key, without throwing if the list is empty.
	/// </summary>
	/// <remarks>
	/// <see langword="null"/> items are skipped, so <paramref name="f"/> is never given one, and so are items whose key is
	/// <see langword="null"/>, as LINQ's <c>MinBy</c> skips them. Keys are compared with
	/// <see cref="Comparer{T}.Default"/>. The list is read once, and if several items share the smallest key the first is returned.
	/// <paramref name="f"/> is called more than once for most items, so it should be cheap and have no side effects.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <typeparam name="TKey">Key type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <param name="f">Returns the key to compare an item by.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the item with the smallest key, or <see cref="None"/> if the list is empty
	/// or every item or its key is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> MinByOrNone<T, TKey>(this IEnumerable<T> @this, Func<T, TKey> f) =>
		@this
			.Where(x => x is not null && f(x) is not null)
			.AggregateOrNone(
				(a, b) => Comparer<TKey>.Default.Compare(f(b), f(a)) < 0 ? b : a
			);
}
