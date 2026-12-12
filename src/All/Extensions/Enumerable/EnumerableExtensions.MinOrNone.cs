// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Linq;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the smallest item, without throwing if the list is empty.
	/// </summary>
	/// <remarks>
	/// <see langword="null"/> items are skipped, as LINQ's <c>Min</c> skips them. Items are compared with
	/// <see cref="Comparer{T}.Default"/>. The list is read once, and if several items are the smallest the first is returned.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the smallest item, or <see cref="None"/> if the list is empty
	/// or every item is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> MinOrNone<T>(this IEnumerable<T> @this) =>
		@this
			.Where(x => x is not null)
			.AggregateOrNone(
				(a, b) => Comparer<T>.Default.Compare(b, a) < 0 ? b : a
			);
}
