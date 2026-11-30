// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Return <paramref name="this"/> if it is <see cref="Some{T}"/>, otherwise the Maybe returned by <paramref name="fNone"/>.
	/// </summary>
	/// <remarks>
	/// Use this to try another source when the first gives <see cref="None"/>. Unlike
	/// <see cref="Maybe{T}.UnwrapOrElse(Func{T})"/>, the fallback can itself be <see cref="None"/>.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="fNone">Returns the Maybe to use if <paramref name="this"/> is <see cref="None"/>.</param>
	/// <returns><paramref name="this"/> if it is <see cref="Some{T}"/>, otherwise the Maybe returned by <paramref name="fNone"/>.</returns>
	public static Maybe<T> OrElse<T>(this Maybe<T> @this, Func<Maybe<T>> fNone) =>
		@this switch
		{
			Some<T> =>
				@this,

			None =>
				fNone()
		};

	/// <inheritdoc cref="OrElse{T}(Maybe{T}, Func{Maybe{T}})"/>
	public static Task<Maybe<T>> OrElseAsync<T>(this Maybe<T> @this, Func<Task<Maybe<T>>> fNone) =>
		@this switch
		{
			Some<T> =>
				Task.FromResult(@this),

			None =>
				fNone()
		};

	/// <inheritdoc cref="OrElse{T}(Maybe{T}, Func{Maybe{T}})"/>
	public static async Task<Maybe<T>> OrElseAsync<T>(this Task<Maybe<T>> @this, Func<Maybe<T>> fNone) =>
		(await @this).OrElse(fNone);

	/// <inheritdoc cref="OrElse{T}(Maybe{T}, Func{Maybe{T}})"/>
	public static async Task<Maybe<T>> OrElseAsync<T>(this Task<Maybe<T>> @this, Func<Task<Maybe<T>>> fNone) =>
		await (await @this).OrElseAsync(fNone);
}
