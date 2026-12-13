// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Turn a Result holding a Maybe into a Maybe holding a Result.
	/// </summary>
	/// <remarks>
	/// The same as Rust's <c>transpose</c>, and the reverse of
	/// <see cref="MaybeExtensions.Transpose{T}(Maybe{Result{T}})"/>.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Result object holding a Maybe.</param>
	/// <returns><see cref="Wrap.None"/> if <paramref name="this"/> holds <see cref="Wrap.None"/>;
	/// <see cref="Some{T}"/> holding <see cref="Ok{T}"/> if it holds a <see cref="Some{T}"/>;
	/// otherwise <see cref="Some{T}"/> holding the <see cref="Failure"/>.</returns>
	public static Maybe<Result<T>> Transpose<T>(this Result<Maybe<T>> @this) =>
		@this switch
		{
			Ok<Maybe<T>>(var x) =>
				x switch
				{
					Some<T>(var y) =>
						R.Wrap(y),

					None =>
						M.None
				},

			// _, not `Failure f`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
			_ =>
				M.Wrap<Result<T>>(@this.GetFailure())
		};

	/// <inheritdoc cref="Transpose{T}(Result{Maybe{T}})"/>
	public static async Task<Maybe<Result<T>>> TransposeAsync<T>(this Task<Result<Maybe<T>>> @this) =>
		Transpose(await @this);
}
