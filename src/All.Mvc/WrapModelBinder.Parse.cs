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
				M.ParseBool(value).Match(FNone, FSome),

			byte =>
				byte.TryParse(value, M.IntegerNumberStyles, culture, out var x) ? x : FNone(),

			char =>
				M.ParseChar(value).Match(FNone, FSome),

			// the date and time styles match M.ParseDateOnly, M.ParseDateTime, M.ParseDateTimeOffset and M.ParseTimeOnly
			DateOnly =>
				DateOnly.TryParse(value, culture, DateTimeStyles.None, out var x) ? x : FNone(),

			DateTime =>
				DateTime.TryParse(value, culture, DateTimeStyles.RoundtripKind, out var x) ? x : FNone(),

			DateTimeOffset =>
				DateTimeOffset.TryParse(value, culture, DateTimeStyles.AssumeUniversal, out var x) ? x : FNone(),

			decimal =>
				decimal.TryParse(value, M.FloatNumberStyles, culture, out var x) ? x : FNone(),

			double =>
				double.TryParse(value, M.FloatNumberStyles, culture, out var x) ? x : FNone(),

			Guid =>
				M.ParseGuid(value).Match(FNone, FSome),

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

			float =>
				float.TryParse(value, M.FloatNumberStyles, culture, out var x) ? x : FNone(),

			TimeOnly =>
				TimeOnly.TryParse(value, culture, DateTimeStyles.None, out var x) ? x : FNone(),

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

			_ when EnumType is not null =>
				ParseEnum(EnumType, value),

			// returned as it is, so it skips the JSON round trip in GetValue, which would give back the same text;
			// checked by type because default(string) is null, which a 'string' pattern never matches
			_ when typeof(TValue) == typeof(string) =>
				value,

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
