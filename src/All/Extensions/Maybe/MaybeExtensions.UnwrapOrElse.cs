// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Return the value if <paramref name="this"/> is <see cref="Some{T}"/>, otherwise the value returned by <paramref name="fNone"/>.
	/// </summary>
	/// <seealso cref="Maybe{T}.UnwrapOrElse(Func{T})"/>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="fNone">Returns the value to use if <paramref name="this"/> is <see cref="None"/>.</param>
	/// <returns>The <see cref="Some{T}"/> value, or the value returned by <paramref name="fNone"/>.</returns>
	public static Task<T> UnwrapOrElseAsync<T>(this Maybe<T> @this, Func<Task<T>> fNone) =>
		@this switch
		{
			Some<T>(var x) =>
				Task.FromResult(x),

			None =>
				fNone()
		};

	/// <inheritdoc cref="UnwrapOrElseAsync{T}(Maybe{T}, Func{Task{T}})"/>
	public static async Task<T> UnwrapOrElseAsync<T>(this Task<Maybe<T>> @this, Func<T> fNone) =>
		(await @this).UnwrapOrElse(fNone);

	/// <inheritdoc cref="UnwrapOrElseAsync{T}(Maybe{T}, Func{Task{T}})"/>
	public static async Task<T> UnwrapOrElseAsync<T>(this Task<Maybe<T>> @this, Func<Task<T>> fNone) =>
		await (await @this).UnwrapOrElseAsync(fNone);
}
