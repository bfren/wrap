// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap;

public static partial class R
{
	#region Without Return Value

	/// <summary>
	/// Run an action based on the value of <paramref name="result"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is shorthand for a <see langword="switch"/> over the <see cref="Ok{T}"/> and <see cref="Failure"/> cases
	/// that passes the unwrapped value to <paramref name="fOk"/>. Both approaches make you handle both cases:
	/// here through the required arguments, and in a <see langword="switch"/> through the compiler's exhaustiveness check.
	/// </para>
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="result">Result object.</param>
	/// <param name="fFail">Action to run with the failure when <paramref name="result"/> is a <see cref="Failure"/>.</param>
	/// <param name="fOk">Action to run with the value when <paramref name="result"/> is an <see cref="Ok{T}"/>.</param>
	internal static void Match<T>(Result<T> result, Action<Failure> fFail, Action<T> fOk)
	{
		switch (result)
		{
			case Ok<T>(var x):
				fOk(x);
				return;

			// default, not `case Failure f:`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (see Match<T, TReturn>)
			default:
				fFail(result.GetFailure());
				return;
		}
	}

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static Task MatchAsync<T>(Result<T> result, Action<Failure> fFail, Func<T, Task> fOk)
	{
		// not async: returning the callback's own task avoids allocating a state machine and a second task (#254)
		switch (result)
		{
			case Ok<T>(var x):
				return fOk(x);

			// default, not `case Failure f:`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (see Match<T, TReturn>)
			default:
				fFail(result.GetFailure());
				return Task.CompletedTask;
		}
	}

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static Task MatchAsync<T>(Result<T> result, Func<Failure, Task> fFail, Action<T> fOk)
	{
		// not async: returning the callback's own task avoids allocating a state machine and a second task (#254)
		switch (result)
		{
			case Ok<T>(var x):
				fOk(x);
				return Task.CompletedTask;

			// default, not `case Failure f:`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (see Match<T, TReturn>)
			default:
				return fFail(result.GetFailure());
		}
	}

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static Task MatchAsync<T>(Result<T> result, Func<Failure, Task> fFail, Func<T, Task> fOk) =>
		// not async: returning the callback's own task avoids allocating a state machine and a second task (#254)
		result switch
		{
			Ok<T>(var x) =>
				fOk(x),

			// a discard, not `Failure f =>`: a Failure arm makes the JIT set up a 40-byte Failure local on every call (see Match<T, TReturn>)
			_ =>
				fFail(result.GetFailure())
		};

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static async Task MatchAsync<T>(Task<Result<T>> result, Action<Failure> fFail, Action<T> fOk) =>
		Match(await result, fFail, fOk);

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static async Task MatchAsync<T>(Task<Result<T>> result, Action<Failure> fFail, Func<T, Task> fOk) =>
		await MatchAsync(await result, fFail, fOk);

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static async Task MatchAsync<T>(Task<Result<T>> result, Func<Failure, Task> fFail, Action<T> fOk) =>
		await MatchAsync(await result, fFail, fOk);

	/// <inheritdoc cref="Match{T}(Result{T}, Action{Failure}, Action{T})"/>
	internal static async Task MatchAsync<T>(Task<Result<T>> result, Func<Failure, Task> fFail, Func<T, Task> fOk) =>
		await MatchAsync(await result, fFail, fOk);

	#endregion

	#region With Return Value

	/// <summary>
	/// Run a function based on the value of <paramref name="result"/> and return its value.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is shorthand for a <see langword="switch"/> over the <see cref="Ok{T}"/> and <see cref="Failure"/> cases
	/// that passes the unwrapped value to <paramref name="fOk"/>. Both approaches make you handle both cases:
	/// here through the required arguments, and in a <see langword="switch"/> through the compiler's exhaustiveness check.
	/// </para>
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <typeparam name="TReturn">Return value type.</typeparam>
	/// <param name="result">Result object.</param>
	/// <param name="fFail">Function to run with the failure when <paramref name="result"/> is a <see cref="Failure"/>.</param>
	/// <param name="fOk">Function to run with the value when <paramref name="result"/> is an <see cref="Ok{T}"/>.</param>
	/// <returns>Value generated by either <paramref name="fFail"/> or <paramref name="fOk"/>.</returns>
	internal static TReturn Match<T, TReturn>(Result<T> result, Func<Failure, TReturn> fFail, Func<T, TReturn> fOk) =>
		result switch
		{
			Ok<T>(var x) =>
				fOk(x),

			// a discard, not `Failure f =>`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (MatchOk measured 2.2 ns with it, 1.7 ns without, and Result Chain 19 ns vs 8.5 ns)
			_ =>
				fFail(result.GetFailure())
		};

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static Task<TReturn> MatchAsync<T, TReturn>(Result<T> result, Func<Failure, TReturn> fFail, Func<T, Task<TReturn>> fOk) =>
		// not async: returning the callback's own task avoids allocating a state machine and a second task (#254)
		result switch
		{
			Ok<T>(var x) =>
				fOk(x),

			// a discard, not `Failure f =>`: a Failure arm makes the JIT set up a 40-byte Failure local on every call (see Match<T, TReturn>)
			_ =>
				Task.FromResult(fFail(result.GetFailure()))
		};

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static Task<TReturn> MatchAsync<T, TReturn>(Result<T> result, Func<Failure, Task<TReturn>> fFail, Func<T, TReturn> fOk) =>
		// not async: returning the callback's own task avoids allocating a state machine and a second task (#254)
		result switch
		{
			Ok<T>(var x) =>
				Task.FromResult(fOk(x)),

			// a discard, not `Failure f =>`: a Failure arm makes the JIT set up a 40-byte Failure local on every call (see Match<T, TReturn>)
			_ =>
				fFail(result.GetFailure())
		};

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static Task<TReturn> MatchAsync<T, TReturn>(Result<T> result, Func<Failure, Task<TReturn>> fFail, Func<T, Task<TReturn>> fOk) =>
		// not async: returning the callback's own task avoids allocating a state machine and a second task (#254)
		result switch
		{
			Ok<T>(var x) =>
				fOk(x),

			// a discard, not `Failure f =>`: a Failure arm makes the JIT set up a 40-byte Failure local on every call (see Match<T, TReturn>)
			_ =>
				fFail(result.GetFailure())
		};

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static async Task<TReturn> MatchAsync<T, TReturn>(Task<Result<T>> result, Func<Failure, TReturn> fFail, Func<T, TReturn> fOk) =>
		Match(await result, fFail, fOk);

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static async Task<TReturn> MatchAsync<T, TReturn>(Task<Result<T>> result, Func<Failure, TReturn> fFail, Func<T, Task<TReturn>> fOk) =>
		await MatchAsync(await result, fFail, fOk);

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static async Task<TReturn> MatchAsync<T, TReturn>(Task<Result<T>> result, Func<Failure, Task<TReturn>> fFail, Func<T, TReturn> fOk) =>
		await MatchAsync(await result, fFail, fOk);

	/// <inheritdoc cref="Match{T, TReturn}(Result{T}, Func{Failure, TReturn}, Func{T, TReturn})"/>
	internal static async Task<TReturn> MatchAsync<T, TReturn>(Task<Result<T>> result, Func<Failure, Task<TReturn>> fFail, Func<T, Task<TReturn>> fOk) =>
		await MatchAsync(await result, fFail, fOk);

	#endregion
}
