// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the largest item, without throwing if the list is empty.
	/// </summary>
	/// <remarks>
	/// Items are compared with <see cref="Comparer{T}.Default"/>, which treats <see langword="null"/> as the smallest value.
	/// The list is read once, and if several items are the largest the first is returned.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the largest item, or <see cref="None"/> if the list is empty
	/// or every item is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> MaxOrNone<T>(this IEnumerable<T> @this) =>
		@this.AggregateOrNone(
			(a, b) => Comparer<T>.Default.Compare(b, a) > 0 ? b : a
		);
}
