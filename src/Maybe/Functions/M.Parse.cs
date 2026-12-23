// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class M
{
	/// <summary>
	/// Attempt to parse <paramref name="input"/> as <typeparamref name="T"/>, using <see cref="F.DisplayCulture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <returns>The parsed value, or <see cref="Wrap.None"/> if <paramref name="input"/> cannot be parsed.</returns>
	public static Maybe<T> Parse<T>(ReadOnlySpan<char> input)
		where T : ISpanParsable<T> =>
		Parse<T>(input, F.DisplayCulture);

	/// <summary>
	/// Attempt to parse <paramref name="input"/> as <typeparamref name="T"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <param name="culture">Culture used to read numbers, dates and times.</param>
	/// <returns>The parsed value, or <see cref="Wrap.None"/> if <paramref name="input"/> cannot be parsed.</returns>
	public static Maybe<T> Parse<T>(ReadOnlySpan<char> input, CultureInfo culture)
		where T : ISpanParsable<T> =>
		T.TryParse(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char})"/>
	/// <returns>
	/// The parsed value, or <see cref="Wrap.None"/> if <paramref name="input"/> is <see langword="null"/> or cannot be parsed.
	/// </returns>
	public static Maybe<T> Parse<T>(string? input)
		where T : IParsable<T> =>
		Parse<T>(input, F.DisplayCulture);

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char}, CultureInfo)"/>
	/// <returns>
	/// The parsed value, or <see cref="Wrap.None"/> if <paramref name="input"/> is <see langword="null"/> or cannot be parsed.
	/// </returns>
	public static Maybe<T> Parse<T>(string? input, CultureInfo culture)
		where T : IParsable<T> =>
		T.TryParse(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};
}
