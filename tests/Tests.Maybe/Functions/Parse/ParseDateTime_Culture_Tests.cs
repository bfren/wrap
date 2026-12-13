// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap.Functions_Tests;

public class ParseDateTime_Culture_Tests
{
	/// <summary>
	/// Month first, unlike <see cref="F.DisplayCulture"/>, so <c>05/16/2009</c> reads only with this culture.
	/// </summary>
	private static CultureInfo MonthFirst { get; } =
		CultureInfo.InvariantCulture;

	/// <summary>
	/// An afternoon designator <see cref="F.DisplayCulture"/> does not know, built from the invariant culture so it needs no
	/// culture data from the operating system.
	/// </summary>
	private static CultureInfo OwnPm { get; } =
		CreateOwnPm();

	private static CultureInfo CreateOwnPm()
	{
		var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
		culture.DateTimeFormat.PMDesignator = "nm";
		return CultureInfo.ReadOnly(culture);
	}

	[Fact]
	public void DateOnly__Uses_Culture()
	{
		var expected = new DateOnly(2009, 5, 16);
		M.ParseDateOnly("05/16/2009", MonthFirst).AssertSome(expected);
		M.ParseDateOnly("05/16/2009".AsSpan(), MonthFirst).AssertSome(expected);
		foreach (var r in new[] { M.ParseDateOnly("05/16/2009"), M.ParseDateOnly("16/05/2009", MonthFirst) })
		{
			r.AssertNone();
		}
	}

	[Fact]
	public void DateTime__Uses_Culture()
	{
		var expected = new DateTime(2009, 5, 16, 14, 57, 32);
		M.ParseDateTime("05/16/2009 14:57:32", MonthFirst).AssertSome(expected);
		M.ParseDateTime("05/16/2009 14:57:32".AsSpan(), MonthFirst).AssertSome(expected);
		foreach (var r in new[] { M.ParseDateTime("05/16/2009 14:57:32"), M.ParseDateTime("16/05/2009 14:57:32", MonthFirst) })
		{
			r.AssertNone();
		}
	}

	[Fact]
	public void DateTimeOffset__Uses_Culture_And_Assumes_Utc()
	{
		var expected = new DateTimeOffset(2009, 5, 16, 14, 57, 32, TimeSpan.Zero);
		M.ParseDateTimeOffset("05/16/2009 14:57:32", MonthFirst).AssertSome(expected);
		M.ParseDateTimeOffset("05/16/2009 14:57:32".AsSpan(), MonthFirst).AssertSome(expected);
		foreach (var r in new[] { M.ParseDateTimeOffset("05/16/2009 14:57:32"), M.ParseDateTimeOffset("16/05/2009 14:57:32", MonthFirst) })
		{
			r.AssertNone();
		}
	}

	[Fact]
	public void TimeOnly__Uses_Culture()
	{
		var expected = new TimeOnly(13, 59);
		M.ParseTimeOnly("1:59 nm", OwnPm).AssertSome(expected);
		M.ParseTimeOnly("1:59 nm".AsSpan(), OwnPm).AssertSome(expected);
		foreach (var r in new[] { M.ParseTimeOnly("1:59 nm") })
		{
			r.AssertNone();
		}
	}
}
