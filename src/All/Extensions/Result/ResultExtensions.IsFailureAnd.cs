// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Check whether <paramref name="this"/> is <see cref="Failure"/> and the failure passes <paramref name="fTest"/>.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>is_err_and</c>. <paramref name="fTest"/> runs only when <paramref name="this"/> is <see cref="Failure"/>,
	/// and an exception it throws is not caught.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fTest">Test to run on the failure.</param>
	/// <returns><see langword="true"/> if <paramref name="this"/> is <see cref="Failure"/> and <paramref name="fTest"/> returns <see langword="true"/>;
	/// <see langword="false"/> if <paramref name="fTest"/> returns <see langword="false"/> or <paramref name="this"/> is <see cref="Ok{T}"/>.</returns>
	public static bool IsFailureAnd<T>(this Result<T> @this, Func<Failure, bool> fTest) =>
		// `is not Ok<T>`, not `is Failure x`: a Failure pattern makes the JIT set up a 40-byte Failure local on every call (see R.Match)
		@this is not Ok<T> && fTest(@this.GetFailure());

	/// <inheritdoc cref="IsFailureAnd{T}(Result{T}, Func{Failure, bool})"/>
	public static Task<bool> IsFailureAndAsync<T>(this Result<T> @this, Func<Failure, Task<bool>> fTest) =>
		// not async: returning fTest's own task avoids allocating a state machine when it doesn't complete at once
		@this is not Ok<T> ? fTest(@this.GetFailure()) : Task.FromResult(false);

	/// <inheritdoc cref="IsFailureAnd{T}(Result{T}, Func{Failure, bool})"/>
	public static async Task<bool> IsFailureAndAsync<T>(this Task<Result<T>> @this, Func<Failure, bool> fTest) =>
		(await @this) is Failure x && fTest(x);

	/// <inheritdoc cref="IsFailureAnd{T}(Result{T}, Func{Failure, bool})"/>
	public static async Task<bool> IsFailureAndAsync<T>(this Task<Result<T>> @this, Func<Failure, Task<bool>> fTest) =>
		(await @this) is Failure x && await fTest(x);
}
