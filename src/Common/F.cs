// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

/// <summary>
/// Pure functions for interacting with Monad types.
/// </summary>
public static partial class F
{
	/// <summary>
	/// Default culture (en-GB) - used when working with strings.
	/// </summary>
	/// <remarks>
	/// When the app runs with <c>InvariantGlobalization</c>, the operating system's en-GB can't be loaded, so the default
	/// is the invariant culture with British date, currency and percent formats instead.
	/// </remarks>
	public static CultureInfo DefaultCulture { get; set; } =
		GetDefaultCulture();

	/// <summary>
	/// Get the operating system's en-GB culture, or build one from the invariant culture when it can't be loaded.
	/// </summary>
	/// <returns>A read-only culture.</returns>
	internal static CultureInfo GetDefaultCulture()
	{
		try
		{
			return CultureInfo.GetCultureInfo("en-GB");
		}
		catch (CultureNotFoundException)
		{
			return CreateDefaultCulture();
		}
	}

	/// <summary>
	/// Create an en-GB culture from the invariant culture, with British date, currency and percent formats.
	/// </summary>
	/// <returns>A read-only culture.</returns>
	internal static CultureInfo CreateDefaultCulture()
	{
		var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();

		var dates = culture.DateTimeFormat;
		dates.ShortDatePattern = "dd/MM/yyyy";
		dates.LongDatePattern = "dddd d MMMM yyyy";
		dates.FullDateTimePattern = "dddd d MMMM yyyy HH:mm:ss";
		dates.MonthDayPattern = "d MMMM";
		dates.YearMonthPattern = "MMMM yyyy";
		dates.FirstDayOfWeek = DayOfWeek.Sunday;
		dates.CalendarWeekRule = CalendarWeekRule.FirstFourDayWeek;

		var numbers = culture.NumberFormat;
		numbers.CurrencySymbol = "£";
		numbers.CurrencyNegativePattern = 1;
		numbers.PercentPositivePattern = 1;
		numbers.PercentNegativePattern = 1;

		return CultureInfo.ReadOnly(culture);
	}

	/// <summary>
	/// Log failures.
	/// </summary>
	/// <param name="failure">Failure message.</param>
	/// <param name="args">[Optional] Arguments to use when <paramref name="failure"/> contains placeholders.</param>
	public delegate void FailureLogger(string failure, params object?[] args);

	/// <summary>
	/// Log exceptions.
	/// </summary>
	/// <param name="exception">Exception object.</param>
	public delegate void ExceptionLogger(Exception exception);
}
