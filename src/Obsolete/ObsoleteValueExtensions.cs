// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap;

/// <summary>
/// Obsolete <c>Unwrap</c> overloads that were methods on <see cref="Maybe{T}"/> and <see cref="Result{T}"/>, removed in 3.0.
/// </summary>
/// <remarks>
/// In namespace <c>Wrap</c>, not <c>Wrap.Extensions</c>, so calls that compiled against the old instance methods
/// still compile without a new <see langword="using"/>.
/// </remarks>
public static class ObsoleteValueExtensions
{
	/// <summary>
	/// Return the value if <paramref name="this"/> is <see cref="Some{T}"/>, otherwise the value returned by <paramref name="fNone"/>.
	/// </summary>
	/// <seealso cref="Maybe{T}.UnwrapOrElse(Func{T})"/>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="fNone">Returns the value to use if <paramref name="this"/> is <see cref="None"/>.</param>
	/// <returns>The <see cref="Some{T}"/> value, or the value returned by <paramref name="fNone"/>.</returns>
	[Obsolete("Use UnwrapOrElse()")]
	public static T Unwrap<T>(this Maybe<T> @this, Func<T> fNone) =>
		@this.UnwrapOrElse(fNone);

	/// <summary>
	/// Return the value if <paramref name="this"/> is <see cref="Ok{T}"/>, otherwise the value returned by <paramref name="fFail"/>.
	/// </summary>
	/// <seealso cref="Result{T}.UnwrapOrElse(Func{Failure, T})"/>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fFail">Returns the value to use, given the <see cref="Failure"/>.</param>
	/// <returns>The <see cref="Ok{T}"/> value, or the value returned by <paramref name="fFail"/>.</returns>
	[Obsolete("Use UnwrapOrElse()")]
	public static T Unwrap<T>(this Result<T> @this, Func<Failure, T> fFail) =>
		@this.UnwrapOrElse(fFail);

	/// <summary>
	/// Return the value if <paramref name="this"/> is an <see cref="Ok{T}"/>, otherwise run <paramref name="fFail"/>
	/// and return the value returned by <paramref name="fValue"/>.
	/// </summary>
	/// <remarks>
	/// Unlike the replacement chain, an exception thrown by <paramref name="fFail"/> is not ignored.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="fFail">Action to run with the <see cref="Failure"/>, for example to log it.</param>
	/// <param name="fValue">Returns the value to use if <paramref name="this"/> is a <see cref="Failure"/>.</param>
	/// <returns>The <see cref="Ok{T}"/> value, or the value returned by <paramref name="fValue"/>.</returns>
	[Obsolete("Use InspectFailure(fFail).UnwrapOrElse(_ => fValue())")]
	public static T Unwrap<T>(this Result<T> @this, Action<Failure> fFail, Func<T> fValue)
	{
		switch (@this)
		{
			case Ok<T> x:
				return x.Value;

			// default, not `case Failure f:`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (see R.Match)
			default:
				fFail(@this.GetFailure());
				return fValue();
		}
	}
}
