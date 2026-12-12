// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	// joined at compile time, so a failed test doesn't join the strings on every call (WithContext does)
	private const string FilterContext =
		nameof(ResultExtensions) + "." + nameof(Filter) + "()";

	private const string FilterAsyncContext =
		nameof(ResultExtensions) + "." + nameof(FilterAsync) + "()";

	/// <summary>
	/// Keep the value of <paramref name="this"/> only if <paramref name="fTest"/> returns <see langword="true"/>.
	/// </summary>
	/// <seealso cref="Linq.ResultToResultExtensions.Where{T}(Result{T}, Func{T, bool})"/>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fTest">Test to run on the value.</param>
	/// <returns>
	/// <paramref name="this"/> if it is a <see cref="Failure"/> or <paramref name="fTest"/> returns <see langword="true"/>,
	/// otherwise a <see cref="Failure"/> with the message <c>Test returned false.</c>.
	/// </returns>
	public static Result<T> Filter<T>(this Result<T> @this, Func<T, bool> fTest) =>
		@this switch
		{
			Ok<T>(var x) when fTest(x) =>
				@this,

			Ok<T> =>
				R.Fail(C.TestFalseMessage) with { Context = FilterContext },

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Result<T> @this, Func<T, Task<bool>> fTest) =>
		@this switch
		{
			Ok<T>(var x) when await fTest(x) =>
				@this,

			Ok<T> =>
				R.Fail(C.TestFalseMessage) with { Context = FilterAsyncContext },

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Task<Result<T>> @this, Func<T, bool> fTest) =>
		await @this switch
		{
			Ok<T>(var x) when fTest(x) =>
				x,

			Ok<T> =>
				R.Fail(C.TestFalseMessage) with { Context = FilterAsyncContext },

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Task<Result<T>> @this, Func<T, Task<bool>> fTest) =>
		await @this switch
		{
			Ok<T>(var x) when await fTest(x) =>
				x,

			Ok<T> =>
				R.Fail(C.TestFalseMessage) with { Context = FilterAsyncContext },

			{ } x =>
				x
		};

	/// <summary>
	/// Keep the value of <paramref name="this"/> only if <paramref name="fTest"/> returns <see langword="true"/>,
	/// otherwise return the <see cref="Failure"/> made by <paramref name="fFail"/>.
	/// </summary>
	/// <remarks>
	/// <paramref name="fFail"/> is given the value, so the failure can include it, and runs only when <paramref name="fTest"/>
	/// returns <see langword="false"/>. An exception thrown by <paramref name="fTest"/> or <paramref name="fFail"/> is not caught.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fTest">Test to run on the value.</param>
	/// <param name="fFail">Returns the failure to use if <paramref name="fTest"/> returns <see langword="false"/>.</param>
	/// <returns>
	/// <paramref name="this"/> if it is a <see cref="Failure"/> or <paramref name="fTest"/> returns <see langword="true"/>,
	/// otherwise the <see cref="Failure"/> returned by <paramref name="fFail"/>.
	/// </returns>
	public static Result<T> Filter<T>(this Result<T> @this, Func<T, bool> fTest, Func<T, Failure> fFail) =>
		@this switch
		{
			Ok<T>(var x) when fTest(x) =>
				@this,

			Ok<T>(var x) =>
				fFail(x),

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Result<T> @this, Func<T, bool> fTest, Func<T, Task<Failure>> fFail) =>
		@this switch
		{
			Ok<T>(var x) when fTest(x) =>
				@this,

			Ok<T>(var x) =>
				await fFail(x),

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Result<T> @this, Func<T, Task<bool>> fTest, Func<T, Failure> fFail) =>
		@this switch
		{
			Ok<T>(var x) when await fTest(x) =>
				@this,

			Ok<T>(var x) =>
				fFail(x),

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Result<T> @this, Func<T, Task<bool>> fTest, Func<T, Task<Failure>> fFail) =>
		@this switch
		{
			Ok<T>(var x) when await fTest(x) =>
				@this,

			Ok<T>(var x) =>
				await fFail(x),

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Task<Result<T>> @this, Func<T, bool> fTest, Func<T, Failure> fFail) =>
		(await @this).Filter(fTest, fFail);

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Task<Result<T>> @this, Func<T, bool> fTest, Func<T, Task<Failure>> fFail) =>
		await @this switch
		{
			Ok<T>(var x) when fTest(x) =>
				x,

			Ok<T>(var x) =>
				await fFail(x),

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Task<Result<T>> @this, Func<T, Task<bool>> fTest, Func<T, Failure> fFail) =>
		await @this switch
		{
			Ok<T>(var x) when await fTest(x) =>
				x,

			Ok<T>(var x) =>
				fFail(x),

			{ } x =>
				x
		};

	/// <inheritdoc cref="Filter{T}(Result{T}, Func{T, bool}, Func{T, Failure})"/>
	public static async Task<Result<T>> FilterAsync<T>(this Task<Result<T>> @this, Func<T, Task<bool>> fTest, Func<T, Task<Failure>> fFail) =>
		await @this switch
		{
			Ok<T>(var x) when await fTest(x) =>
				x,

			Ok<T>(var x) =>
				await fFail(x),

			{ } x =>
				x
		};
}
