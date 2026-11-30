// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ObsoleteMaybeExtensions
{
	/// <inheritdoc cref="ObsoleteValueExtensions.Unwrap{T}(Maybe{T}, Func{T})"/>
	/// <seealso cref="MaybeExtensions.UnwrapOrElseAsync{T}(Maybe{T}, Func{Task{T}})"/>
	[Obsolete("Use UnwrapOrElseAsync()")]
	public static Task<T> UnwrapAsync<T>(this Maybe<T> @this, Func<Task<T>> fNone) =>
		@this.UnwrapOrElseAsync(fNone);

	/// <inheritdoc cref="UnwrapAsync{T}(Maybe{T}, Func{Task{T}})"/>
	[Obsolete("Use UnwrapOrElseAsync()")]
	public static Task<T> UnwrapAsync<T>(this Task<Maybe<T>> @this, Func<T> fNone) =>
		@this.UnwrapOrElseAsync(fNone);

	/// <inheritdoc cref="UnwrapAsync{T}(Maybe{T}, Func{Task{T}})"/>
	[Obsolete("Use UnwrapOrElseAsync()")]
	public static Task<T> UnwrapAsync<T>(this Task<Maybe<T>> @this, Func<Task<T>> fNone) =>
		@this.UnwrapOrElseAsync(fNone);
}
