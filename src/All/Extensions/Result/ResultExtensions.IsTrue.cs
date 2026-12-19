// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Check whether <paramref name="this"/> is <see cref="Ok{T}"/> holding <see langword="true"/>.
	/// </summary>
	/// <param name="this">Result object.</param>
	/// <returns><see langword="true"/> if <paramref name="this"/> holds <see langword="true"/>; <see langword="false"/> if it holds <see langword="false"/> or is a <see cref="Failure"/>.</returns>
	// kept, with IsFalse, because it reads better than IsOkAnd(x => x) (#274)
	public static bool IsTrue(this Result<bool> @this) =>
		@this is Ok<bool>(true);

	/// <inheritdoc cref="IsTrue(Result{bool})"/>
	public static async Task<bool> IsTrueAsync(this Task<Result<bool>> @this) =>
		(await @this).IsTrue();
}
