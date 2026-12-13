// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Change the failure of <paramref name="this"/> with <paramref name="fFail"/>, keeping an <see cref="Ok{T}"/> as it is.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>map_err</c>. Use <c>OrElse</c> instead to recover from the failure with a value.
	/// An exception thrown by <paramref name="fFail"/> is not caught.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fFail">Returns the failure to use if <paramref name="this"/> is a <see cref="Failure"/>.</param>
	/// <returns><paramref name="this"/> if it is <see cref="Ok{T}"/>, otherwise the <see cref="Failure"/> returned by <paramref name="fFail"/>.</returns>
	public static Result<T> MapFailure<T>(this Result<T> @this, Func<Failure, Failure> fFail) =>
		@this switch
		{
			Ok<T> =>
				@this,

			// _, not `Failure f`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
			_ =>
				fFail(@this.GetFailure())
		};

	/// <inheritdoc cref="MapFailure{T}(Result{T}, Func{Failure, Failure})"/>
	public static async Task<Result<T>> MapFailureAsync<T>(this Result<T> @this, Func<Failure, Task<Failure>> fFail) =>
		@this switch
		{
			Ok<T> =>
				@this,

			Failure f =>
				await fFail(f)
		};

	/// <inheritdoc cref="MapFailure{T}(Result{T}, Func{Failure, Failure})"/>
	public static async Task<Result<T>> MapFailureAsync<T>(this Task<Result<T>> @this, Func<Failure, Failure> fFail) =>
		(await @this).MapFailure(fFail);

	/// <inheritdoc cref="MapFailure{T}(Result{T}, Func{Failure, Failure})"/>
	public static async Task<Result<T>> MapFailureAsync<T>(this Task<Result<T>> @this, Func<Failure, Task<Failure>> fFail) =>
		await (await @this).MapFailureAsync(fFail);
}
