// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using Wrap.Exceptions;

namespace Wrap;

public readonly partial struct Result<T>
{
	#region IEither

	/// <inheritdoc/>
	/// <remarks>
	/// For an <see cref="Ok{T}"/>, and for <c>default(Result&lt;T&gt;)</c>, <paramref name="left"/> is a <see cref="Failure"/>
	/// with the message <c>Uninitialised Failure</c>, as with <see cref="TryGetValue(out Failure)"/>.
	/// </remarks>
	bool IEither<Failure, T>.TryGetLeft(out Failure left) =>
		TryGetValue(out left);

	/// <inheritdoc/>
	bool IEither<Failure, T>.TryGetRight(out T right)
	{
		right = value!;
		return isOk;
	}

	#endregion

	#region TryGetValue

	/// <summary>
	/// Get the <see cref="Ok{T}"/> case, if this object holds one.
	/// </summary>
	/// <remarks>
	/// Called by the compiler for <c>result is Ok&lt;T&gt;</c> patterns and <see langword="switch"/>, so matching does not allocate.
	/// </remarks>
	/// <param name="ok">The <see cref="Ok{T}"/> case, or an <see cref="Ok{T}"/> holding <see langword="default"/> if this is a <see cref="Failure"/>.</param>
	/// <returns><see langword="true"/> if this is an <see cref="Ok{T}"/>.</returns>
	public bool TryGetValue(out Ok<T> ok)
	{
		ok = new(value!);
		return isOk;
	}

	/// <summary>
	/// Get the <see cref="Failure"/> case, if this object holds one.
	/// </summary>
	/// <remarks>
	/// Called by the compiler for <c>result is Failure</c> patterns and <see langword="switch"/>, so matching does not allocate.
	/// For <c>default(Result&lt;T&gt;)</c> the failure has the message <c>Uninitialised Failure</c>.
	/// </remarks>
	/// <param name="failure">
	/// The <see cref="Failure"/> case, or a <see cref="Failure"/> with the message <c>Uninitialised Failure</c>
	/// if this is an <see cref="Ok{T}"/>.
	/// </param>
	/// <returns><see langword="true"/> if this is a <see cref="Failure"/>.</returns>
	public bool TryGetValue(out Failure failure)
	{
		failure = GetFailure();
		return !isOk;
	}

	#endregion

	#region Unwrap

	/// <summary>
	/// Return the value if this is an <see cref="Ok{T}"/>, otherwise <paramref name="valueIfFailure"/>.
	/// </summary>
	/// <param name="valueIfFailure">The value to use if this is a <see cref="Failure"/>.</param>
	/// <returns>The <see cref="Ok{T}"/> value, or <paramref name="valueIfFailure"/>.</returns>
	public T UnwrapOr(T valueIfFailure) =>
		this switch
		{
			Ok<T> x =>
				x.Value,

			// a discard, not `Failure =>`, for the same reason as UnwrapOrElse
			_ =>
				valueIfFailure
		};

	/// <summary>
	/// Return the value if this is an <see cref="Ok{T}"/>, otherwise the value returned by <paramref name="fFail"/>.
	/// </summary>
	/// <param name="fFail">Returns the value to use, given the <see cref="Failure"/>.</param>
	/// <returns>The <see cref="Ok{T}"/> value, or the value returned by <paramref name="fFail"/>.</returns>
	public T UnwrapOrElse(Func<Failure, T> fFail) =>
		this switch
		{
			Ok<T> x =>
				x.Value,

			// a discard, not `Failure f =>`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (see R.Match)
			_ =>
				fFail(GetFailure())
		};

	/// <summary>
	/// Return the value if this is an <see cref="Ok{T}"/>, otherwise throw.
	/// </summary>
	/// <remarks>
	/// This is Rust's <c>unwrap()</c>. Use it only where a <see cref="Failure"/> is a bug, such as in tests.
	/// To say why the value must exist, use <see cref="Expect(string)"/>.
	/// </remarks>
	/// <returns>The <see cref="Ok{T}"/> value.</returns>
	/// <exception cref="UnsafeUnwrapException">Thrown when this is a <see cref="Failure"/>. The message includes the
	/// <see cref="Failure"/>, and the inner exception is the <see cref="Failure"/>'s exception, if it has one.</exception>
	public T Unwrap() =>
		this is Ok<T> x ? x.Value : ThrowUnwrapException("Called Unwrap() on a Failure");

	/// <summary>
	/// Return the value if this is an <see cref="Ok{T}"/>, otherwise throw with <paramref name="message"/>.
	/// </summary>
	/// <remarks>
	/// This is Rust's <c>expect()</c>. Use it only where a <see cref="Failure"/> is a bug, and say why the value must exist,
	/// for example <c>"the user was saved"</c>.
	/// </remarks>
	/// <param name="message">Why the value must exist, used as the start of the exception message.</param>
	/// <returns>The <see cref="Ok{T}"/> value.</returns>
	/// <exception cref="UnsafeUnwrapException">Thrown when this is a <see cref="Failure"/>. The message is
	/// <paramref name="message"/> followed by the <see cref="Failure"/>, and the inner exception is the
	/// <see cref="Failure"/>'s exception, if it has one.</exception>
	public T Expect(string message) =>
		this is Ok<T> x ? x.Value : ThrowUnwrapException(message);

	/// <summary>
	/// Throw an <see cref="UnsafeUnwrapException"/> with <paramref name="message"/> followed by the <see cref="Failure"/>.
	/// </summary>
	/// <remarks>
	/// Kept out of <see cref="Unwrap()"/> and <see cref="Expect(string)"/> so the JIT can inline the <see cref="Ok{T}"/> path.
	/// </remarks>
	/// <param name="message">Start of the exception message.</param>
	/// <returns>Never returns.</returns>
	/// <exception cref="UnsafeUnwrapException">Always thrown.</exception>
	private T ThrowUnwrapException(string message)
	{
		var failure = GetFailure();
		throw new UnsafeUnwrapException(string.Create(F.DefaultCulture, $"{message}: {failure}"), failure.Exception);
	}

	/// <inheritdoc cref="UnwrapOrElse(Func{Failure, T})"/>
	[Obsolete("Use UnwrapOrElse()")]
	public T Unwrap(Func<Failure, T> fFail) =>
		UnwrapOrElse(fFail);

	/// <summary>
	/// Return the value if this is an <see cref="Ok{T}"/>, otherwise run <paramref name="fFail"/>
	/// and return the value returned by <paramref name="fValue"/>.
	/// </summary>
	/// <remarks>
	/// Unlike the replacement chain, an exception thrown by <paramref name="fFail"/> is not ignored.
	/// </remarks>
	/// <param name="fFail">Action to run with the <see cref="Failure"/>, for example to log it.</param>
	/// <param name="fValue">Returns the value to use if this is a <see cref="Failure"/>.</param>
	/// <returns>The <see cref="Ok{T}"/> value, or the value returned by <paramref name="fValue"/>.</returns>
	[Obsolete("Use InspectFailure(fFail).UnwrapOrElse(_ => fValue())")]
	public T Unwrap(Action<Failure> fFail, Func<T> fValue)
	{
		switch (this)
		{
			case Ok<T> x:
				return x.Value;

			// default, not `case Failure f:`: a Failure arm makes the JIT set up a 40-byte Failure local on every call,
			// even on the Ok path (see R.Match)
			default:
				fFail(GetFailure());
				return fValue();
		}
	}

	#endregion

	#region ToString

	/// <summary>
	/// Convert the current object to a string.
	/// </summary>
	/// <returns>
	/// If this is an <see cref="Ok{T}"/>, the value's string written using <see cref="F.DefaultCulture"/> (or <c>OK: {type name}</c> when that is <see langword="null"/>).
	/// If this is a <see cref="Failure"/>, its <see cref="Failure.Message"/> with the placeholders filled from <see cref="Failure.Args"/>.
	/// </returns>
	public override string ToString() =>
		R.Match(this,
			fFail: x => F.Format(x.Message, x.Args),
			fOk: x => Convert.ToString(x, F.DefaultCulture) switch
			{
				string value =>
					value,

				_ =>
					$"OK: {typeof(T).Name}"
			}
		);

	#endregion
}
