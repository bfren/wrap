// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Get the <see cref="Failure"/> items in a list, dropping the <see cref="Ok{T}"/> items.
	/// </summary>
	/// <remarks>
	/// The result is lazy.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">List of Result objects.</param>
	/// <returns>The <see cref="Failure"/> items of <paramref name="this"/>, in order.</returns>
	public static IEnumerable<Failure> Failures<T>(this IEnumerable<Result<T>> @this)
	{
		foreach (var item in @this)
		{
			if (item is Failure f)
			{
				yield return f;
			}
		}
	}

	/// <inheritdoc cref="Failures{T}(IEnumerable{Result{T}})"/>
	public static async Task<IEnumerable<Failure>> FailuresAsync<T>(this Task<IEnumerable<Result<T>>> @this) =>
		[.. Failures(await @this)];
}
