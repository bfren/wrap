// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Check whether <paramref name="this"/> is <see cref="Some{T}"/> and its value passes <paramref name="fTest"/>.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>is_some_and</c>. <paramref name="fTest"/> runs only when <paramref name="this"/> is <see cref="Some{T}"/>,
	/// and an exception it throws is not caught.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="fTest">Test to run on the value.</param>
	/// <returns><see langword="true"/> if <paramref name="this"/> is <see cref="Some{T}"/> and <paramref name="fTest"/> returns <see langword="true"/>;
	/// <see langword="false"/> if <paramref name="fTest"/> returns <see langword="false"/> or <paramref name="this"/> is <see cref="None"/>.</returns>
	public static bool IsSomeAnd<T>(this Maybe<T> @this, Func<T, bool> fTest) =>
		@this is Some<T>(var x) && fTest(x);

	/// <inheritdoc cref="IsSomeAnd{T}(Maybe{T}, Func{T, bool})"/>
	public static Task<bool> IsSomeAndAsync<T>(this Maybe<T> @this, Func<T, Task<bool>> fTest) =>
		// not async: returning fTest's own task avoids allocating a state machine when it doesn't complete at once
		@this is Some<T>(var x) ? fTest(x) : Task.FromResult(false);

	/// <inheritdoc cref="IsSomeAnd{T}(Maybe{T}, Func{T, bool})"/>
	public static async Task<bool> IsSomeAndAsync<T>(this Task<Maybe<T>> @this, Func<T, bool> fTest) =>
		(await @this) is Some<T>(var x) && fTest(x);

	/// <inheritdoc cref="IsSomeAnd{T}(Maybe{T}, Func{T, bool})"/>
	public static async Task<bool> IsSomeAndAsync<T>(this Task<Maybe<T>> @this, Func<T, Task<bool>> fTest) =>
		(await @this) is Some<T>(var x) && await fTest(x);
}
