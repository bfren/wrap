// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	#region Maybe

	/// <summary>
	/// Get the values of the <see cref="Some{T}"/> items in a list, dropping the <see cref="None"/> items.
	/// </summary>
	/// <remarks>
	/// The result is lazy.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">List of Maybe objects.</param>
	/// <returns>The unwrapped values of the <see cref="Some{T}"/> items of <paramref name="this"/>, in order.</returns>
	public static IEnumerable<T> Values<T>(this IEnumerable<Maybe<T>> @this)
	{
		foreach (var item in @this)
		{
			if (item is Some<T>(var x))
			{
				yield return x;
			}
		}
	}

	/// <inheritdoc cref="Values{T}(IEnumerable{Maybe{T}})"/>
	public static async Task<IEnumerable<T>> ValuesAsync<T>(this Task<IEnumerable<Maybe<T>>> @this) =>
		[.. Values(await @this)];

	#endregion

	#region Result

	/// <summary>
	/// Get the values of the <see cref="Ok{T}"/> items in a list, dropping the <see cref="Failure"/> items.
	/// </summary>
	/// <remarks>
	/// The result is lazy.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">List of Result objects.</param>
	/// <returns>The unwrapped values of the <see cref="Ok{T}"/> items of <paramref name="this"/>, in order.</returns>
	public static IEnumerable<T> Values<T>(this IEnumerable<Result<T>> @this)
	{
		foreach (var item in @this)
		{
			if (item is Ok<T>(var x))
			{
				yield return x;
			}
		}
	}

	/// <inheritdoc cref="Values{T}(IEnumerable{Result{T}})"/>
	public static async Task<IEnumerable<T>> ValuesAsync<T>(this Task<IEnumerable<Result<T>>> @this) =>
		[.. Values(await @this)];

	#endregion
}
