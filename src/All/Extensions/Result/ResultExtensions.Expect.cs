// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ResultExtensions
{
	/// <inheritdoc cref="Result{T}.Expect(string)"/>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="this">Result object.</param>
	/// <param name="message">Why the value must exist.</param>
	public static async Task<T> ExpectAsync<T>(this Task<Result<T>> @this, string message) =>
		(await @this).Expect(message);
}
