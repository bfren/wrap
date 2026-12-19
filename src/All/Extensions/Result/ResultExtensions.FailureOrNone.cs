// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Convert a <see cref="Result{T}"/> to a <see cref="Maybe{T}"/> holding its <see cref="Failure"/>, discarding any
	/// <see cref="Ok{T}"/> value.
	/// </summary>
	/// <remarks>
	/// This is Rust's <c>err()</c>, the counterpart of <see cref="ToMaybe{T}(Result{T})"/>, which is Rust's <c>ok()</c>.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <returns><see cref="Some{T}"/> holding the <see cref="Failure"/>, or <see cref="None"/> if <paramref name="this"/>
	/// is an <see cref="Ok{T}"/>. A <c>default</c> <see cref="Result{T}"/> gives <see cref="Some{T}"/> holding the failure
	/// with the message <c>Uninitialised Failure</c>.</returns>
	// not Failure(), which would read as the type (#250)
	public static Maybe<Failure> FailureOrNone<T>(this Result<T> @this) =>
		@this switch
		{
			Ok<T> =>
				M.None,

			_ =>
				@this.GetFailure()
		};

	/// <inheritdoc cref="FailureOrNone{T}(Result{T})"/>
	public static async Task<Maybe<Failure>> FailureOrNoneAsync<T>(this Task<Result<T>> @this) =>
		FailureOrNone(await @this);
}
