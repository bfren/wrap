// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Run <paramref name="f"/> on each item in <paramref name="this"/>, keeping the values of the <see cref="Some{T}"/> results.
	/// </summary>
	/// <remarks>
	/// The same as <c>Select(f).Values()</c>, and Rust's <c>filter_map</c>.
	/// The result is lazy; the async overloads build the whole list.
	/// </remarks>
	/// <typeparam name="T">List item type.</typeparam>
	/// <typeparam name="TReturn">Return value type.</typeparam>
	/// <param name="this">List of items.</param>
	/// <param name="f">Function that converts each item to a <see cref="Maybe{T}"/>.</param>
	/// <returns>The unwrapped values of the <see cref="Some{T}"/> items returned by <paramref name="f"/>, in order; every <see cref="None"/> is dropped.</returns>
	public static IEnumerable<TReturn> FilterMap<T, TReturn>(this IEnumerable<T> @this, Func<T, Maybe<TReturn>> f) =>
		@this.Select(f).Values();

	/// <inheritdoc cref="FilterMap{T, TReturn}(IEnumerable{T}, Func{T, Maybe{TReturn}})"/>
	public static async Task<IEnumerable<TReturn>> FilterMapAsync<T, TReturn>(this IEnumerable<T> @this, Func<T, Task<Maybe<TReturn>>> f)
	{
		var list = new List<TReturn>();

		foreach (var item in @this)
		{
			if (await f(item) is Some<TReturn>(var x))
			{
				list.Add(x);
			}
		}

		return list;
	}

	/// <inheritdoc cref="FilterMap{T, TReturn}(IEnumerable{T}, Func{T, Maybe{TReturn}})"/>
	public static async Task<IEnumerable<TReturn>> FilterMapAsync<T, TReturn>(this Task<IEnumerable<T>> @this, Func<T, Maybe<TReturn>> f) =>
		[.. FilterMap(await @this, f)];

	/// <inheritdoc cref="FilterMap{T, TReturn}(IEnumerable{T}, Func{T, Maybe{TReturn}})"/>
	public static async Task<IEnumerable<TReturn>> FilterMapAsync<T, TReturn>(this Task<IEnumerable<T>> @this, Func<T, Task<Maybe<TReturn>>> f) =>
		await FilterMapAsync(await @this, f);
}
