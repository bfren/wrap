// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class R
{
	/// <summary>
	/// Attempt to parse <paramref name="input"/>, using <see cref="F.DisplayCulture"/>.
	/// </summary>
	/// <remarks>
	/// The failure's message includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </remarks>
	/// <param name="input">Input value.</param>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/>
	/// with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="input"/> cannot be parsed.
	/// </returns>
	public static Result<DateOnly> ParseDateOnly(string? input) =>
		ParseDateOnly(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Result<DateOnly> ParseDateOnly(ReadOnlySpan<char> input) =>
		ParseDateOnly(input, F.DisplayCulture);

	/// <summary>
	/// Attempt to parse <paramref name="input"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <remarks>
	/// The failure's message includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </remarks>
	/// <param name="input">Input value.</param>
	/// <param name="culture">Culture used to read dates and times.</param>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/>
	/// with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="input"/> cannot be parsed.
	/// </returns>
	public static Result<DateOnly> ParseDateOnly(string? input, CultureInfo culture) =>
		F.TryParseDateOnly(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<DateOnly>(input)
		};

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	public static Result<DateOnly> ParseDateOnly(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseDateOnly(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<DateOnly>(input.ToString())
		};

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Result<DateTime> ParseDateTime(string? input) =>
		ParseDateTime(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateTime(string?)"/>
	public static Result<DateTime> ParseDateTime(ReadOnlySpan<char> input) =>
		ParseDateTime(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	public static Result<DateTime> ParseDateTime(string? input, CultureInfo culture) =>
		F.TryParseDateTime(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<DateTime>(input)
		};

	/// <inheritdoc cref="ParseDateTime(string?, CultureInfo)"/>
	public static Result<DateTime> ParseDateTime(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseDateTime(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<DateTime>(input.ToString())
		};

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	/// <remarks>
	/// Input without an offset is treated as UTC, not server local time, so the result is the same on every machine.
	/// <para>
	/// The failure's message includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </para>
	/// </remarks>
	public static Result<DateTimeOffset> ParseDateTimeOffset(string? input) =>
		ParseDateTimeOffset(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateTimeOffset(string?)"/>
	public static Result<DateTimeOffset> ParseDateTimeOffset(ReadOnlySpan<char> input) =>
		ParseDateTimeOffset(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	/// <remarks>
	/// Input without an offset is treated as UTC, not server local time, so the result is the same on every machine.
	/// <para>
	/// The failure's message includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </para>
	/// </remarks>
	public static Result<DateTimeOffset> ParseDateTimeOffset(string? input, CultureInfo culture) =>
		F.TryParseDateTimeOffset(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<DateTimeOffset>(input)
		};

	/// <inheritdoc cref="ParseDateTimeOffset(string?, CultureInfo)"/>
	public static Result<DateTimeOffset> ParseDateTimeOffset(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseDateTimeOffset(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<DateTimeOffset>(input.ToString())
		};

	/// <inheritdoc cref="ParseDateOnly(string?)"/>
	public static Result<TimeOnly> ParseTimeOnly(string? input) =>
		ParseTimeOnly(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseTimeOnly(string?)"/>
	public static Result<TimeOnly> ParseTimeOnly(ReadOnlySpan<char> input) =>
		ParseTimeOnly(input, F.DisplayCulture);

	/// <inheritdoc cref="ParseDateOnly(string?, CultureInfo)"/>
	public static Result<TimeOnly> ParseTimeOnly(string? input, CultureInfo culture) =>
		F.TryParseTimeOnly(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<TimeOnly>(input)
		};

	/// <inheritdoc cref="ParseTimeOnly(string?, CultureInfo)"/>
	public static Result<TimeOnly> ParseTimeOnly(ReadOnlySpan<char> input, CultureInfo culture) =>
		F.TryParseTimeOnly(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<TimeOnly>(input.ToString())
		};
}
