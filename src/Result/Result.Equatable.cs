// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;

namespace Wrap;

public readonly partial struct Result<T>
{

	/// <summary>
	/// Compare this object with <paramref name="obj"/> - see <see cref="Equals(Result{T})"/>.
	/// </summary>
	/// <param name="obj">Object to compare.</param>
	/// <returns><see langword="true"/> if <paramref name="obj"/> is a <see cref="Result{T}"/> equal to this object.</returns>
	public override bool Equals(object? obj) =>
		obj is Result<T> m && Equals(m);

	/// <summary>
	/// Compare this object with <paramref name="other"/>.
	/// </summary>
	/// <remarks>
	/// Failures are compared with <see cref="Failure.Equals(Failure)"/>.
	/// </remarks>
	/// <param name="other">Result to compare.</param>
	/// <returns>
	/// <see langword="true"/> if both are <see cref="Ok{T}"/> with equal values, or both are equal <see cref="Failure"/> values.
	/// </returns>
	public bool Equals(Result<T> other) =>
		other switch
		{
			Ok<T>(var x) when this is Ok<T>(var y) =>
				EqualityComparer<T>.Default.Equals(x, y),

			// not `Failure x when this is Failure y`: a Failure pattern makes the JIT set up a 40-byte Failure local on every call (see R.Match)
			not Ok<T> when this is not Ok<T> =>
				EqualityComparer<Failure>.Default.Equals(GetFailure(), other.GetFailure()),

			_ =>
				false
		};

	/// <summary>
	/// Get a hash code that is the same for equal results - see <see cref="Equals(Result{T})"/>.
	/// </summary>
	/// <returns>The hash code of the <see cref="Ok{T}"/> value, or zero if it is <see langword="null"/>, or the hash code of the <see cref="Failure"/>.</returns>
	public override int GetHashCode() =>
		this is Ok<T>(var s) ? s?.GetHashCode() ?? 0 : GetFailure().GetHashCode();

	/// <summary>
	/// Compare two <see cref="Result{T}"/> objects - see <see cref="Equals(Result{T})"/>.
	/// </summary>
	/// <param name="l">Result.</param>
	/// <param name="r">Result.</param>
	/// <returns><see langword="true"/> if both are <see cref="Ok{T}"/> with equal values, or both are equal <see cref="Failure"/> values.</returns>
	public static bool operator ==(Result<T> l, Result<T> r) =>
		EqualityComparer<Result<T>>.Default.Equals(l, r);

	/// <summary>
	/// Compare two <see cref="Result{T}"/> objects - see <see cref="Equals(Result{T})"/>.
	/// </summary>
	/// <param name="l">Result.</param>
	/// <param name="r">Result.</param>
	/// <returns><see langword="true"/> unless both are <see cref="Ok{T}"/> with equal values, or both are equal <see cref="Failure"/> values.</returns>
	public static bool operator !=(Result<T> l, Result<T> r) =>
		!EqualityComparer<Result<T>>.Default.Equals(l, r);

	/// <summary>
	/// Compare a <see cref="Result{T}"/> with a <typeparamref name="T"/> value.
	/// </summary>
	/// <param name="l">Result.</param>
	/// <param name="r">Value.</param>
	/// <returns><see langword="true"/> if <paramref name="l"/> is an <see cref="Ok{T}"/> and its value equals <paramref name="r"/>.</returns>
	public static bool operator ==(Result<T> l, T r) =>
		l is Ok<T>(var s) && EqualityComparer<T>.Default.Equals(s, r);

	/// <summary>
	/// Compare a <see cref="Result{T}"/> with a <typeparamref name="T"/> value.
	/// </summary>
	/// <param name="l">Result.</param>
	/// <param name="r">Value.</param>
	/// <returns><see langword="true"/> if <paramref name="l"/> is a <see cref="Failure"/>, or an <see cref="Ok{T}"/> whose value does not equal <paramref name="r"/>.</returns>
	public static bool operator !=(Result<T> l, T r) =>
		!(l is Ok<T>(var s) && EqualityComparer<T>.Default.Equals(s, r));

	/// <summary>
	/// Compare a <typeparamref name="T"/> value with a <see cref="Result{T}"/>.
	/// </summary>
	/// <param name="l">Value.</param>
	/// <param name="r">Result.</param>
	/// <returns><see langword="true"/> if <paramref name="r"/> is an <see cref="Ok{T}"/> and its value equals <paramref name="l"/>.</returns>
	public static bool operator ==(T l, Result<T> r) =>
		r is Ok<T>(var s) && EqualityComparer<T>.Default.Equals(s, l);

	/// <summary>
	/// Compare a <typeparamref name="T"/> value with a <see cref="Result{T}"/>.
	/// </summary>
	/// <param name="l">Value.</param>
	/// <param name="r">Result.</param>
	/// <returns><see langword="true"/> if <paramref name="r"/> is a <see cref="Failure"/>, or an <see cref="Ok{T}"/> whose value does not equal <paramref name="l"/>.</returns>
	public static bool operator !=(T l, Result<T> r) =>
		!(r is Ok<T>(var s) && EqualityComparer<T>.Default.Equals(s, l));
}
