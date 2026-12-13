// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Return <paramref name="this"/> if it is <see cref="Ok{T}"/>, otherwise the Result returned by <paramref name="fFail"/> for the failure.
	/// </summary>
	/// <remarks>
	/// Use this to recover from a <see cref="Failure"/> or try another source. Unlike
	/// <see cref="Result{T}.UnwrapOrElse(Func{Failure, T})"/>, the fallback can itself be a <see cref="Failure"/>.
	/// A <typeparamref name="T"/> converts to <see cref="Result{T}"/>, so on a <c>Result&lt;string&gt;</c>,
	/// <c>f => f.Message</c> gives <c>Ok(message)</c>.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fFail">Returns the Result to use if <paramref name="this"/> is <see cref="Failure"/>.</param>
	/// <returns><paramref name="this"/> if it is <see cref="Ok{T}"/>, otherwise the Result returned by <paramref name="fFail"/>.</returns>
	public static Result<T> OrElse<T>(this Result<T> @this, Func<Failure, Result<T>> fFail) =>
		@this switch
		{
			Ok<T> =>
				@this,

			// _, not `Failure f`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
			_ =>
				fFail(@this.GetFailure())
		};

	/// <inheritdoc cref="OrElse{T}(Result{T}, Func{Failure, Result{T}})"/>
	public static Task<Result<T>> OrElseAsync<T>(this Result<T> @this, Func<Failure, Task<Result<T>>> fFail) =>
		@this switch
		{
			Ok<T> =>
				@this.AsTask(),

			// _, not `Failure f`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
			_ =>
				fFail(@this.GetFailure())
		};

	/// <inheritdoc cref="OrElse{T}(Result{T}, Func{Failure, Result{T}})"/>
	public static async Task<Result<T>> OrElseAsync<T>(this Task<Result<T>> @this, Func<Failure, Result<T>> fFail) =>
		(await @this).OrElse(fFail);

	/// <inheritdoc cref="OrElse{T}(Result{T}, Func{Failure, Result{T}})"/>
	public static async Task<Result<T>> OrElseAsync<T>(this Task<Result<T>> @this, Func<Failure, Task<Result<T>>> fFail) =>
		await (await @this).OrElseAsync(fFail);
}
