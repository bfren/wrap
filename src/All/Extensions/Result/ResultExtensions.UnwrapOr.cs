// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <inheritdoc cref="Result{T}.UnwrapOr(T)"/>
	public static async Task<T> UnwrapOrAsync<T>(this Task<Result<T>> @this, T valueIfFailure) =>
		(await @this).UnwrapOr(valueIfFailure);
}
