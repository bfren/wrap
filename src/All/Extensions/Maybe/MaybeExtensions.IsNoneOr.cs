// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Check whether <paramref name="this"/> is <see cref="None"/> or its value passes <paramref name="fTest"/>.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>is_none_or</c>. <paramref name="fTest"/> runs only when <paramref name="this"/> is <see cref="Some{T}"/>,
	/// and an exception it throws is not caught.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="fTest">Test to run on the value.</param>
	/// <returns><see langword="true"/> if <paramref name="this"/> is <see cref="None"/>, or if it is <see cref="Some{T}"/> and <paramref name="fTest"/> returns <see langword="true"/>;
	/// <see langword="false"/> if <paramref name="this"/> is <see cref="Some{T}"/> and <paramref name="fTest"/> returns <see langword="false"/>.</returns>
	public static bool IsNoneOr<T>(this Maybe<T> @this, Func<T, bool> fTest) =>
		@this switch
		{
			Some<T>(var x) =>
				fTest(x),

			None =>
				true
		};

	/// <inheritdoc cref="IsNoneOr{T}(Maybe{T}, Func{T, bool})"/>
	public static Task<bool> IsNoneOrAsync<T>(this Maybe<T> @this, Func<T, Task<bool>> fTest) =>
		// not async: returning fTest's own task avoids allocating a state machine when it doesn't complete at once
		@this switch
		{
			Some<T>(var x) =>
				fTest(x),

			None =>
				Task.FromResult(true)
		};

	/// <inheritdoc cref="IsNoneOr{T}(Maybe{T}, Func{T, bool})"/>
	public static async Task<bool> IsNoneOrAsync<T>(this Task<Maybe<T>> @this, Func<T, bool> fTest) =>
		await @this switch
		{
			Some<T>(var x) =>
				fTest(x),

			None =>
				true
		};

	/// <inheritdoc cref="IsNoneOr{T}(Maybe{T}, Func{T, bool})"/>
	public static async Task<bool> IsNoneOrAsync<T>(this Task<Maybe<T>> @this, Func<T, Task<bool>> fTest) =>
		await @this switch
		{
			Some<T>(var x) =>
				await fTest(x),

			None =>
				true
		};
}
