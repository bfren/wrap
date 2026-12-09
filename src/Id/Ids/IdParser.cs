// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Wrap.Ids;

/// <summary>
/// Parse text as IDs for the <see cref="ISpanParsable{TSelf}"/> implementations on the ID base types.
/// </summary>
internal static class IdParser
{
	/// <summary>
	/// Parse <paramref name="s"/> as a <typeparamref name="TId"/>, using <see cref="CultureInfo.InvariantCulture"/>.
	/// </summary>
	/// <typeparam name="TId">ID type.</typeparam>
	/// <typeparam name="TValue">ID value type.</typeparam>
	/// <param name="s">Characters to parse.</param>
	/// <returns>A new <typeparamref name="TId"/> holding the value parsed.</returns>
	/// <exception cref="FormatException"><paramref name="s"/> is not a valid <typeparamref name="TValue"/>.</exception>
	internal static TId Parse<TId, TValue>(ReadOnlySpan<char> s)
		where TId : Id<TId, TValue>, new()
		where TValue : struct, ISpanParsable<TValue> =>
		TryParse<TId, TValue>(s, out var id) switch
		{
			true =>
				id,

			false =>
				throw new FormatException(string.Create(CultureInfo.InvariantCulture, $"'{s}' is not a valid {typeof(TId).Name}."))
		};

	/// <summary>
	/// Try to parse <paramref name="s"/> as a <typeparamref name="TId"/>, using <see cref="CultureInfo.InvariantCulture"/>.
	/// </summary>
	/// <typeparam name="TId">ID type.</typeparam>
	/// <typeparam name="TValue">ID value type.</typeparam>
	/// <param name="s">String to parse.</param>
	/// <param name="result">The ID parsed, or <see langword="null"/> if <paramref name="s"/> is not valid.</param>
	/// <returns><see langword="true"/> if <paramref name="s"/> is a valid <typeparamref name="TValue"/>, otherwise <see langword="false"/>.</returns>
	internal static bool TryParse<TId, TValue>([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out TId result)
		where TId : Id<TId, TValue>, new()
		where TValue : struct, ISpanParsable<TValue>
	{
		if (s is null)
		{
			result = null;
			return false;
		}

		return TryParse<TId, TValue>(s.AsSpan(), out result);
	}

	/// <inheritdoc cref="TryParse{TId, TValue}(string?, out TId)"/>
	/// <param name="s">Characters to parse.</param>
	/// <param name="result">The ID parsed, or <see langword="null"/> if <paramref name="s"/> is not valid.</param>
	internal static bool TryParse<TId, TValue>(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out TId result)
		where TId : Id<TId, TValue>, new()
		where TValue : struct, ISpanParsable<TValue>
	{
		if (TValue.TryParse(s, CultureInfo.InvariantCulture, out var value))
		{
			result = Monad<TId, TValue>.Wrap(value);
			return true;
		}

		result = null;
		return false;
	}
}
