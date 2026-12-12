// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Combine the items from first to last with <paramref name="f"/>, without throwing if the list is empty.
	/// </summary>
	/// <remarks>
	/// LINQ's <c>Aggregate</c> without a seed, which throws on an empty list, and Rust's <c>reduce</c>.
	/// There is no form with a seed, because <c>Aggregate</c> with a seed returns the seed for an empty list.
	/// The list is read once. As in LINQ, every item after the first is passed to <paramref name="f"/> with the value so far,
	/// even if either is <see langword="null"/>, so a <see langword="null"/> part way through is not skipped.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <param name="f">Combines the value so far with the next item.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the combined value (the item itself if there is only one), or <see cref="None"/>
	/// if the list is empty or the final value is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> AggregateOrNone<T>(this IEnumerable<T> @this, Func<T, T, T> f) =>
		@this.Aggregate(
			(HasValue: false, Value: default(T)!),
			(acc, x) =>
			(
				true,
				acc.HasValue
					? f(acc.Value, x)
					: x
			),
			acc => acc.HasValue
				? M.Wrap(acc.Value)
				: M.None
		);
}
