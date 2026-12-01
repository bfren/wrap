// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap.Exceptions;

/// <summary>
/// The exception thrown by <c>Unwrap()</c> and <c>Expect()</c> on a <c>None</c> or a <c>Failure</c>.
/// </summary>
public sealed class UnsafeUnwrapException : WrapException
{
	/// <summary>
	/// Create an UnsafeUnwrapException for <c>Unwrap()</c> or <c>Expect()</c> on a <c>Maybe</c> or <c>Result</c>.
	/// </summary>
	/// <param name="message">The whole exception message, worded by the caller.</param>
	/// <param name="inner">The exception held by a <c>Failure</c>, or <see langword="null"/>.</param>
	// inner!: System.Exception accepts a null inner exception, though WrapException does not say so
	internal UnsafeUnwrapException(string message, Exception? inner) :
		base(message, inner!)
	{ }
}
