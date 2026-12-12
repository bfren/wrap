// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Wrap.Extensions;

public static partial class DictionaryExtensions
{
	/// <summary>
	/// Get the value stored under <paramref name="key"/>, without throwing if there isn't one.
	/// </summary>
	/// <remarks>
	/// A dictionary that is also an <see cref="IReadOnlyDictionary{TKey, TValue}"/>, such as
	/// <see cref="Dictionary{TKey, TValue}"/> or a frozen or immutable dictionary, uses the read-only overload.
	/// </remarks>
	/// <typeparam name="TKey">Key type.</typeparam>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="this">Dictionary object.</param>
	/// <param name="key">Key whose value to get.</param>
	/// <returns><see cref="Some{T}"/> holding the value, or <see cref="None"/> if there is no entry for <paramref name="key"/> or its value is <see langword="null"/>.</returns>
	public static Maybe<TValue> GetValueOrNone<TKey, TValue>(this IDictionary<TKey, TValue> @this, TKey key) =>
		@this.TryGetValue(key, out var value) switch
		{
			false =>
				M.None,

			true =>
				value
		};

	/// <inheritdoc cref="GetValueOrNone{TKey, TValue}(IDictionary{TKey, TValue}, TKey)"/>
	// both overloads stay, as ExpandoObject and ASP.NET Core's ViewDataDictionary, TempDataDictionary and
	// IHeaderDictionary implement only IDictionary: the priority picks this one for a type that implements both,
	// such as Dictionary, which would otherwise be ambiguous (#266)
	[OverloadResolutionPriority(1)]
	public static Maybe<TValue> GetValueOrNone<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> @this, TKey key) =>
		@this.TryGetValue(key, out var value) switch
		{
			false =>
				M.None,

			true =>
				value
		};
}
