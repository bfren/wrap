// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Return the value if <paramref name="this"/> is <see cref="Ok{T}"/>, otherwise the value returned by <paramref name="fFail"/>.
	/// </summary>
	/// <seealso cref="Result{T}.UnwrapOrElse(Func{Failure, T})"/>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fFail">Returns the value to use, given the <see cref="Failure"/>.</param>
	/// <returns>The <see cref="Ok{T}"/> value, or the value returned by <paramref name="fFail"/>.</returns>
	public static Task<T> UnwrapOrElseAsync<T>(this Result<T> @this, Func<Failure, Task<T>> fFail) =>
		@this switch
		{
			Ok<T>(var x) =>
				Task.FromResult(x),

			// _, not `Failure f`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
			_ =>
				fFail(@this.GetFailure())
		};

	/// <inheritdoc cref="UnwrapOrElseAsync{T}(Result{T}, Func{Failure, Task{T}})"/>
	public static async Task<T> UnwrapOrElseAsync<T>(this Task<Result<T>> @this, Func<Failure, T> fFail) =>
		(await @this).UnwrapOrElse(fFail);

	/// <inheritdoc cref="UnwrapOrElseAsync{T}(Result{T}, Func{Failure, Task{T}})"/>
	public static async Task<T> UnwrapOrElseAsync<T>(this Task<Result<T>> @this, Func<Failure, Task<T>> fFail) =>
		await (await @this).UnwrapOrElseAsync(fFail);
}
