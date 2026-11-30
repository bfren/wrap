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
		R.MatchAsync(@this,
			fFail: fFail,
			fOk: x => x
		);

	/// <inheritdoc cref="UnwrapOrElseAsync{T}(Result{T}, Func{Failure, Task{T}})"/>
	public static Task<T> UnwrapOrElseAsync<T>(this Task<Result<T>> @this, Func<Failure, T> fFail) =>
		R.MatchAsync(@this,
			fFail: fFail,
			fOk: x => x
		);

	/// <inheritdoc cref="UnwrapOrElseAsync{T}(Result{T}, Func{Failure, Task{T}})"/>
	public static Task<T> UnwrapOrElseAsync<T>(this Task<Result<T>> @this, Func<Failure, Task<T>> fFail) =>
		R.MatchAsync(@this,
			fFail: fFail,
			fOk: x => x
		);
}
