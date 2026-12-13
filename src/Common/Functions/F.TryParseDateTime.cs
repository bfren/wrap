// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Attempt to parse <paramref name="value"/> as a <see cref="DateOnly"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <param name="value">Input value.</param>
	/// <param name="culture">Culture used to read the date.</param>
	/// <param name="result">The parsed value, if parsing succeeds.</param>
	/// <returns><see langword="true"/> if parsing succeeds.</returns>
	internal static bool TryParseDateOnly(ReadOnlySpan<char> value, CultureInfo culture, out DateOnly result) =>
		DateOnly.TryParse(value, culture, DateTimeStyles.None, out result);

	/// <summary>
	/// Attempt to parse <paramref name="value"/> as a <see cref="DateTime"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <remarks>
	/// Uses <see cref="DateTimeStyles.RoundtripKind"/>, so the result keeps the <see cref="DateTimeKind"/> the input gives.
	/// </remarks>
	/// <param name="value">Input value.</param>
	/// <param name="culture">Culture used to read the date and time.</param>
	/// <param name="result">The parsed value, if parsing succeeds.</param>
	/// <returns><see langword="true"/> if parsing succeeds.</returns>
	internal static bool TryParseDateTime(ReadOnlySpan<char> value, CultureInfo culture, out DateTime result) =>
		DateTime.TryParse(value, culture, DateTimeStyles.RoundtripKind, out result);

	/// <summary>
	/// Attempt to parse <paramref name="value"/> as a <see cref="DateTimeOffset"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <remarks>
	/// Uses <see cref="DateTimeStyles.AssumeUniversal"/>, so input without an offset is treated as UTC, not server local
	/// time, and the result is the same on every machine.
	/// </remarks>
	/// <param name="value">Input value.</param>
	/// <param name="culture">Culture used to read the date and time.</param>
	/// <param name="result">The parsed value, if parsing succeeds.</param>
	/// <returns><see langword="true"/> if parsing succeeds.</returns>
	internal static bool TryParseDateTimeOffset(ReadOnlySpan<char> value, CultureInfo culture, out DateTimeOffset result) =>
		DateTimeOffset.TryParse(value, culture, DateTimeStyles.AssumeUniversal, out result);

	/// <summary>
	/// Attempt to parse <paramref name="value"/> as a <see cref="TimeOnly"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <param name="value">Input value.</param>
	/// <param name="culture">Culture used to read the time.</param>
	/// <param name="result">The parsed value, if parsing succeeds.</param>
	/// <returns><see langword="true"/> if parsing succeeds.</returns>
	internal static bool TryParseTimeOnly(ReadOnlySpan<char> value, CultureInfo culture, out TimeOnly result) =>
		TimeOnly.TryParse(value, culture, DateTimeStyles.None, out result);
}
