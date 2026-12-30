// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class R
{
	/// <summary>
	/// Attempt to parse <paramref name="input"/> as <typeparamref name="T"/>, using <see cref="F.DisplayCulture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// <para>
	/// The failure's message includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </para>
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/>
	/// with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="input"/> cannot be parsed.
	/// </returns>
	public static Result<T> Parse<T>(ReadOnlySpan<char> input)
		where T : ISpanParsable<T> =>
		Parse<T>(input, F.DisplayCulture);

	/// <summary>
	/// Attempt to parse <paramref name="input"/> as <typeparamref name="T"/>, using <paramref name="culture"/>.
	/// </summary>
	/// <remarks>
	/// Uses the default styles of <typeparamref name="T"/>'s own <c>TryParse</c>: for example <see cref="decimal"/>
	/// accepts thousands separators and a trailing sign but no exponent, and integers accept neither.
	/// <para>
	/// The failure's message includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </para>
	/// </remarks>
	/// <typeparam name="T">Parsed value type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <param name="culture">Culture used to read numbers, dates and times.</param>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/>
	/// with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="input"/> cannot be parsed.
	/// </returns>
	public static Result<T> Parse<T>(ReadOnlySpan<char> input, CultureInfo culture)
		where T : ISpanParsable<T> =>
		T.TryParse(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<T>(input.ToString())
		};

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char})"/>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/>
	/// with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="input"/> is <see langword="null"/>
	/// or cannot be parsed.
	/// </returns>
	public static Result<T> Parse<T>(string? input)
		where T : IParsable<T> =>
		Parse<T>(input, F.DisplayCulture);

	/// <inheritdoc cref="Parse{T}(ReadOnlySpan{char}, CultureInfo)"/>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/>, or a <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/>
	/// with the message <c>'{Value}' is not a valid {Type}.</c> if <paramref name="input"/> is <see langword="null"/>
	/// or cannot be parsed.
	/// </returns>
	public static Result<T> Parse<T>(string? input, CultureInfo culture)
		where T : IParsable<T> =>
		T.TryParse(input, culture, out var result) switch
		{
			true =>
				result,

			false =>
				ParseFail<T>(input)
		};

	// the type's name, not the Type: System.Text.Json won't write a Type, so the failure couldn't be serialised
	private static Result<T> ParseFail<T>(string? value) =>
		Fail("'{Value}' is not a valid {Type}.", value, typeof(T).Name).WithKind(FailureKind.Invalid);
}
