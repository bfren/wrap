// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap.Exceptions;

/// <summary>
/// The exception thrown by <c>Unwrap()</c> and <c>Expect()</c> on a <c>None</c> or a <c>Failure</c>,
/// and by <c>Unsafe().Unwrap()</c> on an <c>Either</c> holding a left (error / invalid) value.
/// </summary>
public sealed class UnsafeUnwrapException : WrapException
{
	/// <summary>
	/// Create an UnsafeUnwrapException for a left value that carries no exception.
	/// </summary>
	/// <remarks>
	/// The message includes <paramref name="left"/> converted to a string, and <see cref="Exception.InnerException"/>
	/// is <see langword="null"/>.
	/// </remarks>
	/// <param name="left">The left value that was found instead of a right value.</param>
	public UnsafeUnwrapException(object? left) : base(GetMessage(left))
	{ }

	/// <summary>
	/// Create an UnsafeUnwrapException for a left value that carries an exception.
	/// </summary>
	/// <remarks>
	/// The message includes <paramref name="left"/> converted to a string. <paramref name="inner"/> becomes
	/// <see cref="Exception.InnerException"/>, so the original stack trace is kept.
	/// </remarks>
	/// <param name="left">The left value that was found instead of a right value.</param>
	/// <param name="inner">The exception carried by <paramref name="left"/>, from <see cref="IWithException.Exception"/>.</param>
	public UnsafeUnwrapException(object? left, Exception inner) : base(GetMessage(left), inner)
	{ }

	/// <summary>
	/// Create an UnsafeUnwrapException for <c>Unwrap()</c> or <c>Expect()</c> on a <c>Maybe</c> or <c>Result</c>.
	/// </summary>
	/// <param name="message">The whole exception message, worded by the caller.</param>
	/// <param name="inner">The exception held by a <c>Failure</c>, or <see langword="null"/>.</param>
	// inner!: System.Exception accepts a null inner exception, though WrapException does not say so
	internal UnsafeUnwrapException(string message, Exception? inner) :
		base(message, inner!)
	{ }

	private static string GetMessage(object? left) =>
		string.Create(F.DefaultCulture, $"Unsafe Unwrap threw an exception: {left}");
}
