// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class M
{
	/// <summary>
	/// A <c>TryParse</c> function that reads a span of characters.
	/// </summary>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <param name="result">Parsed value, if parsing succeeds.</param>
	/// <returns><see langword="true"/> if parsing succeeds.</returns>
	internal delegate bool TryParseSpan<T>(ReadOnlySpan<char> input, out T result);

	/// <summary>
	/// A <c>TryParse</c> function that reads a string.
	/// </summary>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <param name="result">Parsed value, if parsing succeeds.</param>
	/// <returns><see langword="true"/> if parsing succeeds.</returns>
	internal delegate bool TryParseString<T>(string? input, out T result);

	/// <summary>
	/// Attempt to parse <paramref name="value"/> as <typeparamref name="T"/>, using <see cref="F.DisplayCulture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="value">Input value.</param>
	/// <returns>The parsed value, or <see cref="Wrap.None"/> if <paramref name="value"/> cannot be parsed.</returns>
	public static Maybe<T> Parse<T>(ReadOnlySpan<char> value)
		where T : ISpanParsable<T> =>
		Parse<T>(value, F.DisplayCulture);

	/// <summary>
	/// Attempt to parse <paramref name="value"/> as <typeparamref name="T"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="value">Input value.</param>
	/// <param name="culture">Culture used to read numbers, dates and times.</param>
	/// <returns>The parsed value, or <see cref="Wrap.None"/> if <paramref name="value"/> cannot be parsed.</returns>
	public static Maybe<T> Parse<T>(ReadOnlySpan<char> value, CultureInfo culture)
		where T : ISpanParsable<T> =>
		T.TryParse(value, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char})"/>
	/// <returns>
	/// The parsed value, or <see cref="Wrap.None"/> if <paramref name="value"/> is <see langword="null"/> or cannot be parsed.
	/// </returns>
	public static Maybe<T> Parse<T>(string? value)
		where T : IParsable<T> =>
		Parse<T>(value, F.DisplayCulture);

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char}, CultureInfo)"/>
	/// <returns>
	/// The parsed value, or <see cref="Wrap.None"/> if <paramref name="value"/> is <see langword="null"/> or cannot be parsed.
	/// </returns>
	public static Maybe<T> Parse<T>(string? value, CultureInfo culture)
		where T : IParsable<T> =>
		T.TryParse(value, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};

	/// <summary>
	/// Attempt to parse <paramref name="value"/> using <paramref name="tryParse"/>.
	/// </summary>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="value">Input value.</param>
	/// <param name="tryParse">Parse function.</param>
	/// <returns>The parsed value on success, otherwise <see cref="Wrap.None"/>.</returns>
	internal static Maybe<T> Parse<T>(ReadOnlySpan<char> value, TryParseSpan<T> tryParse) =>
		tryParse(value, out var result) switch
		{
			false =>
				None,

			true =>
				result
		};

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char}, TryParseSpan{T})"/>
	internal static Maybe<T> Parse<T>(string? value, TryParseString<T> tryParse) =>
		tryParse(value, out var result) switch
		{
			false =>
				None,

			true =>
				result
		};
}
