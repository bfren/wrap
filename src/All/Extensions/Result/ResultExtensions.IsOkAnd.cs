// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Check whether <paramref name="this"/> is <see cref="Ok{T}"/> and its value passes <paramref name="fTest"/>.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>is_ok_and</c>. <paramref name="fTest"/> runs only when <paramref name="this"/> is <see cref="Ok{T}"/>,
	/// and an exception it throws is not caught.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fTest">Test to run on the value.</param>
	/// <returns><see langword="true"/> if <paramref name="this"/> is <see cref="Ok{T}"/> and <paramref name="fTest"/> returns <see langword="true"/>;
	/// <see langword="false"/> if <paramref name="fTest"/> returns <see langword="false"/> or <paramref name="this"/> is a <see cref="Failure"/>.</returns>
	public static bool IsOkAnd<T>(this Result<T> @this, Func<T, bool> fTest) =>
		@this is Ok<T>(var x) && fTest(x);

	/// <inheritdoc cref="IsOkAnd{T}(Result{T}, Func{T, bool})"/>
	public static Task<bool> IsOkAndAsync<T>(this Result<T> @this, Func<T, Task<bool>> fTest) =>
		// not async: returning fTest's own task avoids allocating a state machine when it doesn't complete at once
		@this is Ok<T>(var x) ? fTest(x) : Task.FromResult(false);

	/// <inheritdoc cref="IsOkAnd{T}(Result{T}, Func{T, bool})"/>
	public static async Task<bool> IsOkAndAsync<T>(this Task<Result<T>> @this, Func<T, bool> fTest) =>
		(await @this) is Ok<T>(var x) && fTest(x);

	/// <inheritdoc cref="IsOkAnd{T}(Result{T}, Func{T, bool})"/>
	public static async Task<bool> IsOkAndAsync<T>(this Task<Result<T>> @this, Func<T, Task<bool>> fTest) =>
		(await @this) is Ok<T>(var x) && await fTest(x);
}
