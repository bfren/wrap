// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Run <paramref name="f"/> with the failure if <paramref name="this"/> is a <see cref="Failure"/>.
	/// </summary>
	/// <remarks>
	/// Exceptions thrown by <paramref name="f"/> are ignored - see <see cref="Audit{T}(Result{T}, Action{Failure}?, Action{T}?)"/>.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="f">Function to run when <paramref name="this"/> is <see cref="Failure"/>.</param>
	/// <returns>The original value of <paramref name="this"/>.</returns>
	[Obsolete("Use InspectFailure()")]
	public static Result<T> IfFailed<T>(this Result<T> @this, Action<Failure> f) =>
		Audit(@this, fFail: f, fOk: null);

	/// <inheritdoc cref="IfFailed{T}(Result{T}, Action{Failure})"/>
	[Obsolete("Use InspectFailureAsync()")]
	public static Task<Result<T>> IfFailedAsync<T>(this Result<T> @this, Func<Failure, Task> f) =>
		AuditAsync(@this, fFail: f, fOk: null);

	/// <inheritdoc cref="IfFailed{T}(Result{T}, Action{Failure})"/>
	[Obsolete("Use InspectFailureAsync()")]
	public static Task<Result<T>> IfFailedAsync<T>(this Task<Result<T>> @this, Action<Failure> f) =>
		AuditAsync(@this, fFail: f, fOk: null);

	/// <inheritdoc cref="IfFailed{T}(Result{T}, Action{Failure})"/>
	[Obsolete("Use InspectFailureAsync()")]
	public static Task<Result<T>> IfFailedAsync<T>(this Task<Result<T>> @this, Func<Failure, Task> f) =>
		AuditAsync(@this, fFail: f, fOk: null);
}
