// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	/// <summary>
	/// Split a list into the values of its <see cref="Ok{T}"/> items and its <see cref="Failure"/> items.
	/// </summary>
	/// <remarks>
	/// <paramref name="this"/> is read once, into a list, so a lazy source runs only once.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">List of Result objects.</param>
	/// <returns>
	/// A tuple of the unwrapped <see cref="Ok{T}"/> values (<c>Values</c>) and the <see cref="Failure"/> items (<c>Failures</c>),
	/// each in the order of <paramref name="this"/>.
	/// </returns>
	public static (IEnumerable<T> Values, IEnumerable<Failure> Failures) Partition<T>(this IEnumerable<Result<T>> @this)
	{
		var list = @this.ToList();
		return (list.Values(), list.Failures());
	}

	/// <inheritdoc cref="Partition{T}(IEnumerable{Result{T}})"/>
	public static async Task<(IEnumerable<T> Values, IEnumerable<Failure> Failures)> PartitionAsync<T>(this Task<IEnumerable<Result<T>>> @this) =>
		Partition(await @this);
}
