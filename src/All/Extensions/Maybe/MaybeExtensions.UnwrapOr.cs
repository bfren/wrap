// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <inheritdoc cref="Maybe{T}.UnwrapOr(T)"/>
	public static async Task<T> UnwrapOrAsync<T>(this Task<Maybe<T>> @this, T valueIfNone) =>
		(await @this).UnwrapOr(valueIfNone);
}
