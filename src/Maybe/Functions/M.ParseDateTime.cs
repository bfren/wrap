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
		Parse(input, (string? s, out DateOnly result) =>
			DateOnly.TryParse(s, F.DisplayCulture, DateTimeStyles.None, out result)
		);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<DateOnly> ParseDateOnly(ReadOnlySpan<char> input) =>
		Parse(input, (ReadOnlySpan<char> s, out DateOnly result) =>
			DateOnly.TryParse(s, F.DisplayCulture, DateTimeStyles.None, out result)
		);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<DateTime> ParseDateTime(string? input) =>
		Parse(input, (string? s, out DateTime result) =>
			DateTime.TryParse(s, F.DisplayCulture, DateTimeStyles.RoundtripKind, out result)
		);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<DateTime> ParseDateTime(ReadOnlySpan<char> input) =>
		Parse(input, (ReadOnlySpan<char> s, out DateTime result) =>
			DateTime.TryParse(s, F.DisplayCulture, DateTimeStyles.RoundtripKind, out result)
		);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	/// <remarks>
	/// Input without an offset is treated as UTC, not server local time, so the result is the same on every machine.
	/// </remarks>
	public static Maybe<DateTimeOffset> ParseDateTimeOffset(string? input) =>
		Parse(input, (string? s, out DateTimeOffset result) =>
			DateTimeOffset.TryParse(s, F.DisplayCulture, DateTimeStyles.AssumeUniversal, out result)
		);

	/// <inheritdoc cref="ParseDateTimeOffset(string?)"/>
	public static Maybe<DateTimeOffset> ParseDateTimeOffset(ReadOnlySpan<char> input) =>
		Parse(input, (ReadOnlySpan<char> s, out DateTimeOffset result) =>
			DateTimeOffset.TryParse(s, F.DisplayCulture, DateTimeStyles.AssumeUniversal, out result)
		);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<TimeOnly> ParseTimeOnly(string? input) =>
		Parse(input, (string? s, out TimeOnly result) =>
			TimeOnly.TryParse(s, F.DisplayCulture, DateTimeStyles.None, out result)
		);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Maybe<TimeOnly> ParseTimeOnly(ReadOnlySpan<char> input) =>
		Parse(input, (ReadOnlySpan<char> s, out TimeOnly result) =>
			TimeOnly.TryParse(s, F.DisplayCulture, DateTimeStyles.None, out result)
		);
}
