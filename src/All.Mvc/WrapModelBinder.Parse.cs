// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;
using Wrap.Extensions;

namespace Wrap.Mvc;

public abstract partial class WrapModelBinder<TValue>
{
	/// <summary>
	/// Parse <paramref name="value"/> as a <typeparamref name="TValue"/>, if it is a supported primitive type.
	/// </summary>
	/// <remarks>
	/// Each type is read as its <c>M.Parse*</c> function reads it, with the same styles, but using
	/// <paramref name="culture"/> instead of <see cref="F.DisplayCulture"/>.
	/// </remarks>
	/// <param name="value">String value.</param>
	/// <param name="culture">Culture to parse numbers, dates and times with.</param>
	/// <returns>The parsed value, boxed, or <see langword="null"/> if parsing fails or <typeparamref name="TValue"/> is not supported.</returns>
	internal object? Parse(string? value, CultureInfo culture) =>
		default(TValue) switch
		{
			bool =>
				M.Parse<bool>(value).Match(FNone, FSome),

			char =>
				M.Parse<char>(value).Match(FNone, FSome),

			Guid =>
				M.Parse<Guid>(value).Match(FNone, FSome),

			DateOnly or DateTime or DateTimeOffset or TimeOnly =>
				ParseDate(value, culture),

			decimal or double or float =>
				ParseFloat(value, culture),

			byte or short or int or long or Int128 or nint or ushort or uint or ulong or UInt128 or nuint =>
				ParseInteger(value, culture),

			_ when EnumType is not null =>
				ParseEnum(EnumType, value),

			// returned as it is, so it skips the JSON round trip in GetValue, which would give back the same text.
			// It is checked by type because default(string) is null, which a 'string' pattern never matches.
			_ when typeof(TValue) == typeof(string) =>
				value,

			_ =>
				null
		};

	/// <summary>
	/// Parse <paramref name="value"/> as a <typeparamref name="TValue"/> that is a date or time type, with the styles
	/// <c>M.ParseDateOnly</c>, <c>M.ParseDateTime</c>, <c>M.ParseDateTimeOffset</c> and <c>M.ParseTimeOnly</c> use.
	/// </summary>
	/// <param name="value">String value.</param>
	/// <param name="culture">Culture to parse with.</param>
	/// <returns>The parsed value, boxed, or <see langword="null"/> if parsing fails or <typeparamref name="TValue"/> is not a date or time type.</returns>
	private static object? ParseDate(string? value, CultureInfo culture) =>
		default(TValue) switch
		{
			DateOnly =>
				DateOnly.TryParse(value, culture, DateTimeStyles.None, out var x) ? x : FNone(),

			DateTime =>
				DateTime.TryParse(value, culture, DateTimeStyles.RoundtripKind, out var x) ? x : FNone(),

			DateTimeOffset =>
				DateTimeOffset.TryParse(value, culture, DateTimeStyles.AssumeUniversal, out var x) ? x : FNone(),

			TimeOnly =>
				TimeOnly.TryParse(value, culture, DateTimeStyles.None, out var x) ? x : FNone(),

			_ =>
				null
		};

	/// <summary>
	/// Parse <paramref name="value"/> as a <typeparamref name="TValue"/> that is a floating-point type, with the styles
	/// the <c>M.Parse*</c> functions use.
	/// </summary>
	/// <param name="value">String value.</param>
	/// <param name="culture">Culture to parse with.</param>
	/// <returns>The parsed value, boxed, or <see langword="null"/> if parsing fails or <typeparamref name="TValue"/> is not a floating-point type.</returns>
	private static object? ParseFloat(string? value, CultureInfo culture) =>
		default(TValue) switch
		{
			decimal =>
				decimal.TryParse(value, M.FloatNumberStyles, culture, out var x) ? x : FNone(),

			double =>
				double.TryParse(value, M.FloatNumberStyles, culture, out var x) ? x : FNone(),

			float =>
				float.TryParse(value, M.FloatNumberStyles, culture, out var x) ? x : FNone(),

			_ =>
				null
		};

	/// <summary>
	/// Parse <paramref name="value"/> as a <typeparamref name="TValue"/> that is an integer type, with the styles the
	/// <c>M.Parse*</c> functions use.
	/// </summary>
	/// <param name="value">String value.</param>
	/// <param name="culture">Culture to parse with.</param>
	/// <returns>The parsed value, boxed, or <see langword="null"/> if parsing fails or <typeparamref name="TValue"/> is not an integer type.</returns>
	private static object? ParseInteger(string? value, CultureInfo culture) =>
		default(TValue) switch
		{
			byte =>
				byte.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			short =>
				short.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			int =>
				int.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			long =>
				long.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			Int128 =>
				Int128.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			nint =>
				nint.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			ushort =>
				ushort.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			uint =>
				uint.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			ulong =>
				ulong.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			UInt128 =>
				UInt128.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			nuint =>
				nuint.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			_ =>
				null
		};

	/// <summary>
	/// Parse <paramref name="value"/> as a member of <paramref name="enumType"/>, with the rules of <c>M.ParseEnum</c>
	/// but ignoring case, as MVC binds enums.
	/// </summary>
	/// <param name="enumType">Enum type.</param>
	/// <param name="value">String value.</param>
	/// <returns>
	/// The parsed value, boxed, or <see langword="null"/> if it is not a member, or is a comma-separated list and
	/// <paramref name="enumType"/> is not a <see cref="FlagsAttribute"/> enum.
	/// </returns>
	private static object? ParseEnum(Type enumType, string? value) =>
		Enum.TryParse(enumType, value, ignoreCase: true, out var x) && Enum.IsDefined(enumType, x)
			// Enum.TryParse ORs a list together, which on a plain enum can land on another member
			&& (value?.Contains(',', StringComparison.Ordinal) != true || enumType.IsDefined(typeof(FlagsAttribute), false))
			? x
			: null;
}
