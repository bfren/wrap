// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap;

public static partial class R
{
	/// <summary>
	/// Run <paramref name="f"/>, returning its value and catching any exceptions with <see cref="DefaultExceptionHandler"/>.
	/// </summary>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="f">Function to run.</param>
	/// <returns>
	/// The value of <paramref name="f"/> as an <see cref="Ok{T}"/> (or a <see cref="Failure"/> if it is <see langword="null"/>),
	/// or a <see cref="Failure"/> holding the exception if <paramref name="f"/> throws.
	/// </returns>
	public static Result<T> Try<T>(Func<T> f) =>
		Try(f, DefaultExceptionHandler);

	/// <summary>
	/// Run <paramref name="f"/>, returning its value and catching any exceptions with <paramref name="handler"/>.
	/// </summary>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="f">Function to run.</param>
	/// <param name="handler">Exception handler.</param>
	/// <returns>
	/// The value of <paramref name="f"/> as an <see cref="Ok{T}"/> (or a <see cref="Failure"/> if it is <see langword="null"/>),
	/// or the <see cref="Failure"/> returned by <paramref name="handler"/> if <paramref name="f"/> throws.
	/// </returns>
	public static Result<T> Try<T>(Func<T> f, ExceptionHandler handler)
	{
		try
		{
			return f();
		}
		catch (Exception ex)
		{
			return handler(ex);
		}
	}

	/// <inheritdoc cref="Try{T}(Func{T})"/>
	public static Task<Result<T>> TryAsync<T>(Func<Task<T>> f) =>
		TryAsync(f, DefaultExceptionHandler);

	/// <inheritdoc cref="Try{T}(Func{T}, ExceptionHandler)"/>
	public static async Task<Result<T>> TryAsync<T>(Func<Task<T>> f, ExceptionHandler handler)
	{
		try
		{
			return await f();
		}
		catch (Exception ex)
		{
			return handler(ex);
		}
	}

	/// <summary>
	/// Run <paramref name="f"/> with <paramref name="value"/>, returning its value and catching any exceptions with <paramref name="handler"/>.
	/// </summary>
	/// <remarks>
	/// Takes the value as an argument so callers such as <c>Map</c> don't need a closure.
	/// </remarks>
	/// <typeparam name="T">Input value type.</typeparam>
	/// <typeparam name="TReturn">Return value type.</typeparam>
	/// <param name="f">Function to run.</param>
	/// <param name="value">Value to pass to <paramref name="f"/>.</param>
	/// <param name="handler">Exception handler.</param>
	/// <returns>The value returned by <paramref name="f"/>, or the <see cref="Failure"/> returned by <paramref name="handler"/>.</returns>
	internal static Result<TReturn> Try<T, TReturn>(Func<T, TReturn> f, T value, ExceptionHandler handler) =>
		Invoke(f, value, out var result) is { } ex ? handler(ex) : result;

	/// <summary>
	/// Run <paramref name="f"/> with <paramref name="value"/>, catching any exception it throws.
	/// </summary>
	/// <remarks>
	/// Only this method holds the <see langword="try"/>, so <see cref="Try{T, TReturn}(Func{T, TReturn}, T, ExceptionHandler)"/>
	/// can be inlined and build the <see cref="Result{T}"/> in registers: a method with a <see langword="try"/> can't be
	/// inlined, and returning the whole struct from one made the caller copy it back from memory.
	/// </remarks>
	/// <typeparam name="T">Input value type.</typeparam>
	/// <typeparam name="TReturn">Return value type.</typeparam>
	/// <param name="f">Function to run.</param>
	/// <param name="value">Value to pass to <paramref name="f"/>.</param>
	/// <param name="result">The value returned by <paramref name="f"/>, or <see langword="default"/> if it throws.</param>
	/// <returns><see langword="null"/>, or the exception thrown by <paramref name="f"/>.</returns>
	private static Exception? Invoke<T, TReturn>(Func<T, TReturn> f, T value, out TReturn result)
	{
		try
		{
			result = f(value);
			return null;
		}
		catch (Exception ex)
		{
			result = default!;
			return ex;
		}
	}

	/// <summary>
	/// Run <paramref name="f"/> with <paramref name="value1"/> and <paramref name="value2"/>, returning its value and
	/// catching any exceptions with <paramref name="handler"/>.
	/// </summary>
	/// <remarks>
	/// Takes the values as arguments so callers such as <c>SelectMany</c> don't need a closure.
	/// </remarks>
	/// <typeparam name="T1">First input value type.</typeparam>
	/// <typeparam name="T2">Second input value type.</typeparam>
	/// <typeparam name="TReturn">Return value type.</typeparam>
	/// <param name="f">Function to run.</param>
	/// <param name="value1">First value to pass to <paramref name="f"/>.</param>
	/// <param name="value2">Second value to pass to <paramref name="f"/>.</param>
	/// <param name="handler">Exception handler.</param>
	/// <returns>The value returned by <paramref name="f"/>, or the <see cref="Failure"/> returned by <paramref name="handler"/>.</returns>
	internal static Result<TReturn> Try<T1, T2, TReturn>(Func<T1, T2, TReturn> f, T1 value1, T2 value2, ExceptionHandler handler) =>
		Invoke(f, value1, value2, out var result) is { } ex ? handler(ex) : result;

	/// <summary>
	/// Run <paramref name="f"/> with <paramref name="value1"/> and <paramref name="value2"/>, catching any exception it throws.
	/// </summary>
	/// <remarks>
	/// Only this method holds the <see langword="try"/>, so
	/// <see cref="Try{T1, T2, TReturn}(Func{T1, T2, TReturn}, T1, T2, ExceptionHandler)"/> can be inlined -
	/// see <see cref="Invoke{T, TReturn}(Func{T, TReturn}, T, out TReturn)"/>.
	/// </remarks>
	/// <typeparam name="T1">First input value type.</typeparam>
	/// <typeparam name="T2">Second input value type.</typeparam>
	/// <typeparam name="TReturn">Return value type.</typeparam>
	/// <param name="f">Function to run.</param>
	/// <param name="value1">First value to pass to <paramref name="f"/>.</param>
	/// <param name="value2">Second value to pass to <paramref name="f"/>.</param>
	/// <param name="result">The value returned by <paramref name="f"/>, or <see langword="default"/> if it throws.</param>
	/// <returns><see langword="null"/>, or the exception thrown by <paramref name="f"/>.</returns>
	private static Exception? Invoke<T1, T2, TReturn>(Func<T1, T2, TReturn> f, T1 value1, T2 value2, out TReturn result)
	{
		try
		{
			result = f(value1, value2);
			return null;
		}
		catch (Exception ex)
		{
			result = default!;
			return ex;
		}
	}

	/// <inheritdoc cref="Try{T, TReturn}(Func{T, TReturn}, T, ExceptionHandler)"/>
	internal static async Task<Result<TReturn>> TryAsync<T, TReturn>(Func<T, Task<TReturn>> f, T value, ExceptionHandler handler)
	{
		try
		{
			return await f(value);
		}
		catch (Exception ex)
		{
			return handler(ex);
		}
	}
}
