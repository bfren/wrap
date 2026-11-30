// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using Wrap.Exceptions;

namespace Wrap;

public readonly partial struct Maybe<T>
{
	#region IEither

	/// <inheritdoc/>
	bool IEither<None, T>.TryGetLeft(out None left)
	{
		left = default;
		return !isSome;
	}

	/// <inheritdoc/>
	bool IEither<None, T>.TryGetRight(out T right)
	{
		right = value!;
		return isSome;
	}

	#endregion

	#region TryGetValue

	/// <summary>
	/// Get the <see cref="Some{T}"/> case, if this object holds one.
	/// </summary>
	/// <remarks>
	/// Called by the compiler for <c>maybe is Some&lt;T&gt;</c> patterns and <see langword="switch"/>, so matching does not allocate.
	/// </remarks>
	/// <param name="some">The <see cref="Some{T}"/> case, or a <see cref="Some{T}"/> holding <see langword="default"/> if this is <see cref="None"/>.</param>
	/// <returns><see langword="true"/> if this is a <see cref="Some{T}"/>, otherwise <see langword="false"/>.</returns>
	public bool TryGetValue(out Some<T> some)
	{
		some = new(value!);
		return isSome;
	}

	/// <summary>
	/// Get the <see cref="None"/> case, if this object holds it.
	/// </summary>
	/// <remarks>
	/// Called by the compiler for <c>maybe is None</c> patterns and <see langword="switch"/>, so matching does not allocate.
	/// </remarks>
	/// <param name="none">Always the default <see cref="None"/> value.</param>
	/// <returns><see langword="true"/> if this is <see cref="None"/>, otherwise <see langword="false"/>.</returns>
	public bool TryGetValue(out None none)
	{
		none = default;
		return !isSome;
	}

	#endregion

	#region Unwrap

	/// <summary>
	/// Return the value if this is a <see cref="Some{T}"/>, otherwise <paramref name="valueIfNone"/>.
	/// </summary>
	/// <param name="valueIfNone">The value to use if this is <see cref="None"/>.</param>
	/// <returns>The <see cref="Some{T}"/> value, or <paramref name="valueIfNone"/>.</returns>
	public T UnwrapOr(T valueIfNone) =>
		this switch
		{
			Some<T> x =>
				x.Value,

			None =>
				valueIfNone
		};

	/// <summary>
	/// Return the value if this is a <see cref="Some{T}"/>, otherwise the value returned by <paramref name="fNone"/>.
	/// </summary>
	/// <param name="fNone">Returns the value to use if this is <see cref="None"/>.</param>
	/// <returns>The <see cref="Some{T}"/> value, or the value returned by <paramref name="fNone"/>.</returns>
	public T UnwrapOrElse(Func<T> fNone) =>
		this switch
		{
			Some<T> x =>
				x.Value,

			None =>
				fNone()
		};

	/// <summary>
	/// Return the value if this is a <see cref="Some{T}"/>, otherwise throw.
	/// </summary>
	/// <remarks>
	/// This is Rust's <c>unwrap()</c>. Use it only where <see cref="None"/> is a bug, such as in tests.
	/// To say why the value must exist, use <see cref="Expect(string)"/>.
	/// </remarks>
	/// <returns>The <see cref="Some{T}"/> value.</returns>
	/// <exception cref="UnsafeUnwrapException">Thrown when this is <see cref="None"/>.</exception>
	public T Unwrap() =>
		this is Some<T> x ? x.Value : ThrowUnwrapException("Called Unwrap() on None.");

	/// <summary>
	/// Return the value if this is a <see cref="Some{T}"/>, otherwise throw with <paramref name="message"/>.
	/// </summary>
	/// <remarks>
	/// This is Rust's <c>expect()</c>. Use it only where <see cref="None"/> is a bug, and say why the value must exist,
	/// for example <c>"the port is a number"</c>.
	/// </remarks>
	/// <param name="message">Why the value must exist, used as the exception message.</param>
	/// <returns>The <see cref="Some{T}"/> value.</returns>
	/// <exception cref="UnsafeUnwrapException">Thrown with <paramref name="message"/> when this is <see cref="None"/>.</exception>
	public T Expect(string message) =>
		this is Some<T> x ? x.Value : ThrowUnwrapException(message);

	/// <summary>
	/// Throw an <see cref="UnsafeUnwrapException"/> with <paramref name="message"/>.
	/// </summary>
	/// <remarks>
	/// Kept out of <see cref="Unwrap()"/> and <see cref="Expect(string)"/> so the JIT can inline the <see cref="Some{T}"/> path.
	/// </remarks>
	/// <param name="message">Exception message.</param>
	/// <returns>Never returns.</returns>
	/// <exception cref="UnsafeUnwrapException">Always thrown.</exception>
	private static T ThrowUnwrapException(string message) =>
		throw new UnsafeUnwrapException(message, null);

	/// <inheritdoc cref="UnwrapOrElse(Func{T})"/>
	[Obsolete("Use UnwrapOrElse()")]
	public T Unwrap(Func<T> fNone) =>
		UnwrapOrElse(fNone);

	#endregion

	#region ToString

	/// <summary>
	/// Convert the current object to a string.
	/// </summary>
	/// <returns>
	/// If this is a <see cref="Some{T}"/>, the value's string written using <see cref="F.DefaultCulture"/> (or <c>Some: {type name}</c> when that is <see langword="null"/>).
	/// If this is <see cref="None"/>, <c>None: {type name}</c>.
	/// </returns>
	public override string ToString() =>
		M.Match(this,
			fNone: () => $"None: {typeof(T).Name}",
			fSome: x => Convert.ToString(x, F.DefaultCulture) switch
			{
				string value =>
					value,

				_ =>
					$"Some: {typeof(T).Name}"
			}
		);

	#endregion
}
