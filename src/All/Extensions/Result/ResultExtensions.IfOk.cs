// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <summary>
	/// Run <paramref name="f"/> with the value if <paramref name="this"/> is <see cref="Ok{T}"/>.
	/// </summary>
	/// <remarks>
	/// Exceptions thrown by <paramref name="f"/> are ignored - see <see cref="Audit{T}(Result{T}, Action{Failure}?, Action{T}?)"/>.
	/// </remarks>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="f">Function to run when <paramref name="this"/> is <see cref="Ok{T}"/>.</param>
	/// <returns>The original value of <paramref name="this"/>.</returns>
	[Obsolete("Use Inspect()")]
	public static Result<T> IfOk<T>(this Result<T> @this, Action<T> f) =>
		Audit(@this, fFail: null, fOk: f);

	/// <inheritdoc cref="IfOk{T}(Result{T}, Action{T})"/>
	[Obsolete("Use InspectAsync()")]
	public static Task<Result<T>> IfOkAsync<T>(this Result<T> @this, Func<T, Task> f) =>
		AuditAsync(@this, fFail: null, fOk: f);

	/// <inheritdoc cref="IfOk{T}(Result{T}, Action{T})"/>
	[Obsolete("Use InspectAsync()")]
	public static Task<Result<T>> IfOkAsync<T>(this Task<Result<T>> @this, Action<T> f) =>
		AuditAsync(@this, fFail: null, fOk: f);

	/// <inheritdoc cref="IfOk{T}(Result{T}, Action{T})"/>
	[Obsolete("Use InspectAsync()")]
	public static Task<Result<T>> IfOkAsync<T>(this Task<Result<T>> @this, Func<T, Task> f) =>
		AuditAsync(@this, fFail: null, fOk: f);
}
