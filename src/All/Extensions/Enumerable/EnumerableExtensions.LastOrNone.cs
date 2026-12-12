// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the last item, without throwing if the list is empty.
	/// </summary>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <returns><see cref="Some{T}"/> holding the last item, or <see cref="None"/> if the list is empty or the last item is <see langword="null"/>.</returns>
	public static Maybe<T> LastOrNone<T>(this IEnumerable<T> @this) =>
		@this.Select(M.Wrap).LastOrDefault();

	/// <summary>
	/// Get the last item that passes <paramref name="fTest"/>, without throwing if none does.
	/// </summary>
	/// <remarks>
	/// The list is read once, from first to last, so <paramref name="fTest"/> is called for every item.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <param name="fTest">Returns <see langword="true"/> for the item to return.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the last item that passes <paramref name="fTest"/>, or <see cref="None"/> if no item
	/// passes or the last that does is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> LastOrNone<T>(this IEnumerable<T> @this, Func<T, bool> fTest) =>
		@this.Where(fTest).LastOrNone();
}
