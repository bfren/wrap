// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

/// <summary>
/// Pure functions for working with monad types.
/// </summary>
public static partial class F
{
	/// <summary>
	/// Gets or sets the culture used for text people read or type (Wrap's fixed en-GB culture by default).
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is one setting for the whole process, not per request or per thread. Set it once at startup to the culture
	/// your app expects: for example, the MVC model binders use it to parse dates and numbers in forms for every
	/// client, so with the default <c>03/04/2026</c> is read as 3 April.
	/// </para>
	/// <para>
	/// It is used by <c>F.Format</c>, by <c>ToString()</c> on monads, <c>Some</c> and <c>Ok</c>, by the
	/// <c>M.Parse*</c> functions, and in MVC by <c>TextBoxForMaybe</c>, <c>HiddenForMonad</c> and the model binders
	/// for form values. Values a machine reads back always use <see cref="CultureInfo.InvariantCulture"/>, whatever
	/// this is set to: typed IDs, database text read by <c>Wrap.Id.Dapper</c>, and route and query values (#232).
	/// </para>
	/// <para>
	/// The default is not the operating system's en-GB (<c>CultureInfo.GetCultureInfo("en-GB")</c>): it is the
	/// invariant culture with British date, currency and percent formats, so it formats the same on every server and
	/// works when the app runs with <c>InvariantGlobalization</c>. Its <see cref="CultureInfo.Name"/> is empty.
	/// </para>
	/// </remarks>
	public static CultureInfo DisplayCulture { get; set; } =
		CreateDisplayCulture();

	/// <summary>
	/// Create Wrap's fixed en-GB culture: the invariant culture with British date, currency and percent formats.
	/// </summary>
	/// <remarks>
	/// Only these are set: day-first dates, long dates with no comma (<c>Friday 3 April 2026</c>), weeks starting on
	/// Sunday, the first week of the year being the first with four days in it, <c>£</c>, <c>-£1.50</c> and
	/// <c>12.5%</c>. Everything else, including <c>Sep</c>, two decimal places for <c>N</c> and <c>P</c>,
	/// <c>Infinity</c> and <c>AM</c>/<c>PM</c>, comes from the invariant culture, where ICU's en-GB (which .NET uses on
	/// Linux, macOS and, by default, Windows 10 and later) gives <c>Sept</c>, three decimal places, <c>∞</c> and
	/// <c>am</c>/<c>pm</c> in ICU 74, and weeks start on Monday. Nothing is read from the operating system.
	/// </remarks>
	/// <returns>A read-only culture.</returns>
	internal static CultureInfo CreateDisplayCulture()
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
}
