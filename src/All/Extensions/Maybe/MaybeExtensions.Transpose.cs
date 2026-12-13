// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Turn a Maybe holding a Result into a Result holding a Maybe.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>transpose</c>. Use it for a value that is optional but must be valid when it is there:
	/// <c>email.Map(Email.Parse).Transpose()</c> fails only if <c>email</c> is <see cref="Some{T}"/> and does not parse.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Maybe object holding a Result.</param>
	/// <returns><see cref="Ok{T}"/> holding <see cref="Wrap.None"/> if <paramref name="this"/> is <see cref="Wrap.None"/>;
	/// <see cref="Ok{T}"/> holding <see cref="Some{T}"/> if it holds an <see cref="Ok{T}"/>;
	/// otherwise the <see cref="Failure"/> it holds.</returns>
	public static Result<Maybe<T>> Transpose<T>(this Maybe<Result<T>> @this) =>
		@this switch
		{
			Some<Result<T>>(var x) =>
				x switch
				{
					Ok<T>(var y) =>
						M.Wrap(y),

					// _, not `Failure f`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
					_ =>
						x.GetFailure()
				},

			None =>
				default(Maybe<T>)
		};

	/// <inheritdoc cref="Transpose{T}(Maybe{Result{T}})"/>
	public static async Task<Result<Maybe<T>>> TransposeAsync<T>(this Task<Maybe<Result<T>>> @this) =>
		Transpose(await @this);
}
