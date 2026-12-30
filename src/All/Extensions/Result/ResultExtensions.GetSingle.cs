// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	// joined at compile time, so a failure doesn't join the strings on every call (WithContext does)
	private const string GetSingleContext =
		nameof(ResultExtensions) + "." + nameof(GetSingle) + "()";

	/// <summary>
	/// Get the only item in the list held by <paramref name="this"/>.
	/// </summary>
	/// <remarks>
	/// At most two items are read, so a long or infinite sequence is not enumerated in full.
	/// </remarks>
	/// <typeparam name="T">Ok value type - limited to <see cref="IEnumerable"/>.</typeparam>
	/// <typeparam name="TSingle">List item type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="onError">[Optional] Creates the <see cref="Failure"/> to return when there is not exactly one item,
	/// instead of the default failure.</param>
	/// <returns>
	/// <see cref="Ok{T}"/> holding the only item; the <see cref="Failure"/> held by <paramref name="this"/>; or a
	/// <see cref="Failure"/> if the list is empty, has more than one item or does not hold <typeparamref name="TSingle"/>
	/// items, or if the only item is <see langword="null"/>.
	/// </returns>
	// internal, as the public form is 'result.GetSingle(x => x.Value<int>())': it infers T, and checks at compile time
	// that the list holds TSingle (#147)
	internal static Result<TSingle> GetSingle<T, TSingle>(this Result<T> @this, R.ErrorHandler? onError)
		where T : IEnumerable =>
		@this switch
		{
			Ok<T>(var x) =>
				x switch
				{
					IEnumerable<TSingle> y => EnumerableExtensions.ReadUpToTwo(y) switch
					{
						(1, var single) =>
							R.Wrap(single),

						(0, _) =>
							onError?.Invoke(C.GetSingle.EmptyList) ?? R.Fail(C.GetSingle.EmptyList)
							with
							{
								Context = GetSingleContext
							},

						_ =>
							onError?.Invoke(C.GetSingle.MultipleValues) ?? R.Fail(C.GetSingle.MultipleValues)
							with
							{
								Context = GetSingleContext
							}
					},

					// T is always an IEnumerable, so anything that isn't a list of TSingle holds the wrong item type
					_ =>
						onError?.Invoke(C.GetSingle.IncorrectType, typeof(TSingle).Name, typeof(T).Name)
							?? R.Fail(C.GetSingle.IncorrectType, typeof(TSingle).Name, typeof(T).Name)
							with
							{
								Context = GetSingleContext,
								Kind = FailureKind.Unexpected
							}
				},

			{ } x =>
				x.PassFailure<TSingle>()
		};

	/// <inheritdoc cref="GetSingle{T, TSingle}(Result{T}, Func{FluentGetSingle{T}, Result{TSingle}}, R.ErrorHandler?)"/>
	public static Result<TSingle> GetSingle<T, TSingle>(this Result<T> @this, Func<FluentGetSingle<T>, Result<TSingle>> unwrap)
		where T : IEnumerable<TSingle> =>
		GetSingle(@this, unwrap, null);

	/// <summary>
	/// Get the only item in the list held by <paramref name="this"/>, using a fluent call so <typeparamref name="TSingle"/>
	/// can be inferred: <c>result.GetSingle(x => x.Value&lt;int&gt;())</c>.
	/// </summary>
	/// <typeparam name="T">Ok value type - a list of <typeparamref name="TSingle"/>.</typeparam>
	/// <typeparam name="TSingle">List item type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="unwrap">Function that calls <see cref="FluentGetSingle{T}.Value{TSingle}"/>.</param>
	/// <param name="onError">[Optional] Creates the <see cref="Failure"/> to return when there is not exactly one item,
	/// instead of the default failure.</param>
	/// <remarks>
	/// At most two items are read, so a long or infinite sequence is not enumerated in full.
	/// </remarks>
	/// <returns>
	/// <see cref="Ok{T}"/> holding the only item; the <see cref="Failure"/> held by <paramref name="this"/>; or a
	/// <see cref="Failure"/> (from <paramref name="onError"/> if given) if the list is empty or has more than one item,
	/// or if the only item is <see langword="null"/>.
	/// </returns>
	public static Result<TSingle> GetSingle<T, TSingle>(this Result<T> @this, Func<FluentGetSingle<T>,
		Result<TSingle>> unwrap, R.ErrorHandler? onError
	)
		where T : IEnumerable<TSingle> =>
		unwrap(new FluentGetSingle<T>(@this, onError));

	/// <inheritdoc cref="GetSingle{T, TSingle}(Result{T}, Func{FluentGetSingle{T}, Result{TSingle}}, R.ErrorHandler?)"/>
	public static Task<Result<TSingle>> GetSingleAsync<T, TSingle>(this Task<Result<T>> @this,
		Func<FluentGetSingle<T>, Result<TSingle>> unwrap)
		where T : IEnumerable<TSingle> =>
		GetSingleAsync(@this, unwrap, null);

	/// <inheritdoc cref="GetSingle{T, TSingle}(Result{T}, Func{FluentGetSingle{T}, Result{TSingle}}, R.ErrorHandler?)"/>
	public static async Task<Result<TSingle>> GetSingleAsync<T, TSingle>(this Task<Result<T>> @this,
		Func<FluentGetSingle<T>, Result<TSingle>> unwrap, R.ErrorHandler? onError)
		where T : IEnumerable<TSingle> =>
		(await @this).GetSingle(unwrap, onError);

	/// <summary>
	/// Fluent helper used by <see cref="GetSingle{T, TSingle}(Result{T}, Func{FluentGetSingle{T}, Result{TSingle}}, R.ErrorHandler?)"/>.
	/// </summary>
	/// <remarks>
	/// You only get one from <c>GetSingle</c>: its constructor is internal.
	/// </remarks>
	/// <typeparam name="T">Ok value type - limited to <see cref="IEnumerable"/>.</typeparam>
	public sealed class FluentGetSingle<T>
		where T : IEnumerable
	{
		private readonly Result<T> result;

		private readonly R.ErrorHandler? onError;

		/// <summary>
		/// Create the helper for a result and an optional error handler.
		/// </summary>
		/// <param name="result">Result holding the list.</param>
		/// <param name="onError">[Optional] Creates the <see cref="Failure"/> to return when there is not exactly one item.</param>
		internal FluentGetSingle(Result<T> result, R.ErrorHandler? onError) =>
			(this.result, this.onError) = (result, onError);

		/// <summary>
		/// Get the only item in the list.
		/// </summary>
		/// <typeparam name="TSingle">List item type.</typeparam>
		/// <returns><see cref="Ok{T}"/> holding the only item, or a <see cref="Failure"/>.</returns>
		public Result<TSingle> Value<TSingle>() =>
			GetSingle<T, TSingle>(result, onError);
	}
}

