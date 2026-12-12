// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the only item, without throwing if there are none or more than one.
	/// </summary>
	/// <remarks>
	/// At most two items are read.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the only item, or <see cref="None"/> if the list is empty, has more than one item,
	/// or its only item is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> SingleOrNone<T>(this IEnumerable<T> @this) =>
		// can't use SingleOrDefault() because it throws an exception if there is more than one element
		ReadUpToTwo(@this) switch
		{
			(1, var x) =>
				M.Wrap(x),

			_ =>
				M.None
		};

	/// <summary>
	/// Get the only item that passes <paramref name="fTest"/>, without throwing if none does or more than one does.
	/// </summary>
	/// <remarks>
	/// The list is read only as far as the second item that passes.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <param name="this">List of values.</param>
	/// <param name="fTest">Returns <see langword="true"/> for the item to return.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the only item that passes <paramref name="fTest"/>, or <see cref="None"/> if no item
	/// passes, more than one does, or the only one that does is <see langword="null"/>.
	/// </returns>
	public static Maybe<T> SingleOrNone<T>(this IEnumerable<T> @this, Func<T, bool> fTest) =>
		@this.Where(fTest).SingleOrNone();
}
