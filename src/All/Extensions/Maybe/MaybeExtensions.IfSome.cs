// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Run <paramref name="f"/> with the value if <paramref name="this"/> is <see cref="Some{T}"/>.
	/// </summary>
	/// <remarks>
	/// Exceptions thrown by <paramref name="f"/> are ignored - see <see cref="Audit{T}(Maybe{T}, Action?, Action{T}?)"/>.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="f">Function to run when <paramref name="this"/> is <see cref="Some{T}"/>.</param>
	/// <returns>The original value of <paramref name="this"/>.</returns>
	[Obsolete("Use Inspect()")]
	public static Maybe<T> IfSome<T>(this Maybe<T> @this, Action<T> f) =>
		@this.Audit(fNone: null, fSome: f);

	/// <inheritdoc cref="IfSome{T}(Maybe{T}, Action{T})"/>
	[Obsolete("Use InspectAsync()")]
	public static Task<Maybe<T>> IfSomeAsync<T>(this Maybe<T> @this, Func<T, Task> f) =>
		@this.AuditAsync(fNone: null, fSome: f);

	/// <inheritdoc cref="IfSome{T}(Maybe{T}, Action{T})"/>
	[Obsolete("Use InspectAsync()")]
	public static Task<Maybe<T>> IfSomeAsync<T>(this Task<Maybe<T>> @this, Action<T> f) =>
		@this.AuditAsync(fNone: null, fSome: f);

	/// <inheritdoc cref="IfSome{T}(Maybe{T}, Action{T})"/>
	[Obsolete("Use InspectAsync()")]
	public static Task<Maybe<T>> IfSomeAsync<T>(this Task<Maybe<T>> @this, Func<T, Task> f) =>
		@this.AuditAsync(fNone: null, fSome: f);
}
