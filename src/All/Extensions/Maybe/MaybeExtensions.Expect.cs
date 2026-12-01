// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class MaybeExtensions
{
	/// <inheritdoc cref="Maybe{T}.Expect(string)"/>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="message">Why the value must exist.</param>
	public static async Task<T> ExpectAsync<T>(this Task<Maybe<T>> @this, string message) =>
		(await @this).Expect(message);
}
