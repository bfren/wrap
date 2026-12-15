// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class R
{
	/// <summary>
	/// Attempt to parse <paramref name="value"/> as <typeparamref name="T"/>, using <see cref="F.DisplayCulture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="value">Input value.</param>
	/// <returns>The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="value"/> cannot be parsed.</returns>
	public static Result<T> Parse<T>(ReadOnlySpan<char> value)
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
	/// <returns>The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="value"/> cannot be parsed.</returns>
	public static Result<T> Parse<T>(ReadOnlySpan<char> value, CultureInfo culture)
		where T : ISpanParsable<T> =>
		T.TryParse(value, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<T>(value.ToString())
		};

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char})"/>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> with the message
	/// <c>'{Value}' is not a valid {Type}.</c> if <paramref name="value"/> is <see langword="null"/> or cannot be parsed.
	/// </returns>
	public static Result<T> Parse<T>(string? value)
		where T : IParsable<T> =>
		Parse<T>(value, F.DisplayCulture);

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char}, CultureInfo)"/>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> with the message
	/// <c>'{Value}' is not a valid {Type}.</c> if <paramref name="value"/> is <see langword="null"/> or cannot be parsed.
	/// </returns>
	public static Result<T> Parse<T>(string? value, CultureInfo culture)
		where T : IParsable<T> =>
		T.TryParse(value, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<T>(value)
		};

	// the type's name, not the Type: System.Text.Json won't write a Type, so the failure couldn't be serialised
	private static Result<T> ParseFail<T>(string? value) =>
		Fail("'{Value}' is not a valid {Type}.", value, typeof(T).Name);
}
