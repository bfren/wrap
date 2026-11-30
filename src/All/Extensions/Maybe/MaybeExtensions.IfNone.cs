// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <summary>
	/// Run <paramref name="f"/> if <paramref name="this"/> is <see cref="None"/>.
	/// </summary>
	/// <remarks>
	/// Exceptions thrown by <paramref name="f"/> are ignored - see <see cref="Audit{T}(Maybe{T}, Action?, Action{T}?)"/>.
	/// </remarks>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="f">Function to run when <paramref name="this"/> is <see cref="None"/>.</param>
	/// <returns>The original value of <paramref name="this"/>.</returns>
	[Obsolete("Use InspectNone()")]
	public static Maybe<T> IfNone<T>(this Maybe<T> @this, Action f) =>
		@this.Audit(fNone: f, fSome: null);

	/// <inheritdoc cref="IfNone{T}(Maybe{T}, Action)"/>
	[Obsolete("Use InspectNoneAsync()")]
	public static Task<Maybe<T>> IfNoneAsync<T>(this Maybe<T> @this, Func<Task> f) =>
		@this.AuditAsync(fNone: f, fSome: null);

	/// <inheritdoc cref="IfNone{T}(Maybe{T}, Action)"/>
	[Obsolete("Use InspectNoneAsync()")]
	public static Task<Maybe<T>> IfNoneAsync<T>(this Task<Maybe<T>> @this, Action f) =>
		@this.AuditAsync(fNone: f, fSome: null);

	/// <inheritdoc cref="IfNone{T}(Maybe{T}, Action)"/>
	[Obsolete("Use InspectNoneAsync()")]
	public static Task<Maybe<T>> IfNoneAsync<T>(this Task<Maybe<T>> @this, Func<Task> f) =>
		@this.AuditAsync(fNone: f, fSome: null);
}
