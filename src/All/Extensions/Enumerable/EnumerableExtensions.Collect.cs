// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class EnumerableExtensions
{
	#region Maybe

	/// <summary>
	/// Turn a list of Maybe objects into a Maybe holding the values of the list, or <see cref="None"/> if any item is <see cref="None"/>.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>collect</c> and F#'s <c>sequence</c>. Reading the list stops at the first <see cref="None"/>,
	/// so later items are never read. The values are copied into a new list.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">List of Maybe objects.</param>
	/// <returns><see cref="Some{T}"/> holding the unwrapped values of <paramref name="this"/> in order, which is empty when <paramref name="this"/> is empty;
	/// or <see cref="None"/> if any item is <see cref="None"/>.</returns>
	public static Maybe<IEnumerable<T>> Collect<T>(this IEnumerable<Maybe<T>> @this)
	{
		var list = new List<T>();

		foreach (var item in @this)
		{
			if (item is Some<T>(var x))
			{
				list.Add(x);
			}
			else if (item is None)
			{
				return M.None;
			}
		}

		return list;
	}

	/// <inheritdoc cref="Collect{T}(IEnumerable{Maybe{T}})"/>
	/// <remarks>
	/// Awaits each task in turn and stops at the first <see cref="None"/>, which covers F#'s <c>traverse</c>: <c>ids.Select(FindAsync).CollectAsync()</c>.
	/// A lazy list starts each task only when the one before it is <see cref="Some{T}"/>. Tasks in a list that has already been built
	/// (by <c>ToList()</c>, for example) are already running, and keep running after a <see cref="None"/>.
	/// </remarks>
	/// <param name="this">List of tasks that return Maybe objects.</param>
	public static async Task<Maybe<IEnumerable<T>>> CollectAsync<T>(this IEnumerable<Task<Maybe<T>>> @this)
	{
		var list = new List<T>();

		foreach (var item in @this)
		{
			var maybe = await item;

			if (maybe is Some<T>(var x))
			{
				list.Add(x);
			}
			else if (maybe is None)
			{
				return M.None;
			}
		}

		return list;
	}

	/// <inheritdoc cref="Collect{T}(IEnumerable{Maybe{T}})"/>
	public static async Task<Maybe<IEnumerable<T>>> CollectAsync<T>(this Task<IEnumerable<Maybe<T>>> @this) =>
		Collect(await @this);

	#endregion

	#region Result

	/// <summary>
	/// Turn a list of Result objects into a Result holding the values of the list, or the first <see cref="Failure"/>.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>collect</c> and F#'s <c>sequence</c>. Reading the list stops at the first <see cref="Failure"/>,
	/// so later items are never read. The values are copied into a new list. Use <c>Partition()</c> to keep every failure.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">List of Result objects.</param>
	/// <returns><see cref="Ok{T}"/> holding the unwrapped values of <paramref name="this"/> in order, which is empty when <paramref name="this"/> is empty;
	/// or the first <see cref="Failure"/> in <paramref name="this"/>.</returns>
	public static Result<IEnumerable<T>> Collect<T>(this IEnumerable<Result<T>> @this)
	{
		var list = new List<T>();

		foreach (var item in @this)
		{
			if (item is Ok<T>(var x))
			{
				list.Add(x);
			}
			else
			{
				// else, not `else if (item is Failure f)`: a Failure pattern makes the JIT set up a 40-byte Failure local on every call (see R.Match)
				return item.GetFailure();
			}
		}

		return list;
	}

	/// <inheritdoc cref="Collect{T}(IEnumerable{Result{T}})"/>
	/// <remarks>
	/// Awaits each task in turn and stops at the first <see cref="Failure"/>, which covers F#'s <c>traverse</c>: <c>ids.Select(LoadAsync).CollectAsync()</c>.
	/// A lazy list starts each task only when the one before it is <see cref="Ok{T}"/>. Tasks in a list that has already been built
	/// (by <c>ToList()</c>, for example) are already running, and keep running after a <see cref="Failure"/>.
	/// </remarks>
	/// <param name="this">List of tasks that return Result objects.</param>
	public static async Task<Result<IEnumerable<T>>> CollectAsync<T>(this IEnumerable<Task<Result<T>>> @this)
	{
		var list = new List<T>();

		foreach (var item in @this)
		{
			var result = await item;

			if (result is Ok<T>(var x))
			{
				list.Add(x);
			}
			else if (result is Failure f)
			{
				return f;
			}
		}

		return list;
	}

	/// <inheritdoc cref="Collect{T}(IEnumerable{Result{T}})"/>
	public static async Task<Result<IEnumerable<T>>> CollectAsync<T>(this Task<IEnumerable<Result<T>>> @this) =>
		Collect(await @this);

	#endregion
}
