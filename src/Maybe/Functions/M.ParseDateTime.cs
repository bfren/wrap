// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class M
{
	/// <summary>
	/// Attempt to parse <paramref name="input"/>, using <see cref="F.DisplayCulture"/>.
	/// </summary>
	/// <param name="input">Input value.</param>
	/// <returns>The parsed value, or <see cref="Wrap.None"/> if <paramref name="input"/> cannot be parsed.</returns>
	public static Maybe<DateOnly> ParseDateOnly(string? input) =>
		ParseDateOnly(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<DateOnly> ParseDateOnly(ReadOnlySpan<char> input) =>
		ParseDateOnly(input, F.DisplayCulture);

	/// <summary>
	/// Attempt to parse <paramref name="input"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <param name="input">Input value.</param>
	/// <param name="culture">Culture used to read dates and times.</param>
	/// <returns>The parsed value, or <see cref="Wrap.None"/> if <paramref name="input"/> cannot be parsed.</returns>
	public static Maybe<DateOnly> ParseDateOnly(string? input, CultureInfo culture) =>
		ParseDateOnly(input.AsSpan(), culture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	public static Maybe<DateOnly> ParseDateOnly(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseDateOnly(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<DateTime> ParseDateTime(string? input) =>
		ParseDateTime(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateTime(string?)"/>
	public static Maybe<DateTime> ParseDateTime(ReadOnlySpan<char> input) =>
		ParseDateTime(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	public static Maybe<DateTime> ParseDateTime(string? input, CultureInfo culture) =>
		ParseDateTime(input.AsSpan(), culture);

	/// <inheritdoc cref="ParseDateTime(string?, CultureInfo)"/>
	public static Maybe<DateTime> ParseDateTime(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseDateTime(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	/// <remarks>
	/// Input without an offset is treated as UTC, not server local time, so the result is the same on every machine.
	/// </remarks>
	public static Maybe<DateTimeOffset> ParseDateTimeOffset(string? input) =>
		ParseDateTimeOffset(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateTimeOffset(string?)"/>
	public static Maybe<DateTimeOffset> ParseDateTimeOffset(ReadOnlySpan<char> input) =>
		ParseDateTimeOffset(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	/// <remarks>
	/// Input without an offset is treated as UTC, not server local time, so the result is the same on every machine.
	/// </remarks>
	public static Maybe<DateTimeOffset> ParseDateTimeOffset(string? input, CultureInfo culture) =>
		ParseDateTimeOffset(input.AsSpan(), culture);

	/// <inheritdoc cref="ParseDateTimeOffset(string?, CultureInfo)"/>
	public static Maybe<DateTimeOffset> ParseDateTimeOffset(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseDateTimeOffset(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<TimeOnly> ParseTimeOnly(string? input) =>
		ParseTimeOnly(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseTimeOnly(string?)"/>
	public static Maybe<TimeOnly> ParseTimeOnly(ReadOnlySpan<char> input) =>
		ParseTimeOnly(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	public static Maybe<TimeOnly> ParseTimeOnly(string? input, CultureInfo culture) =>
		ParseTimeOnly(input.AsSpan(), culture);

	/// <inheritdoc cref="ParseTimeOnly(string?, CultureInfo)"/>
	public static Maybe<TimeOnly> ParseTimeOnly(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseTimeOnly(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				None
		};
}
