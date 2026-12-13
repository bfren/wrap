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
		R.ParseDateOnly("05/16/2009", MonthFirst).AssertOk(expected);
		R.ParseDateOnly("05/16/2009".AsSpan(), MonthFirst).AssertOk(expected);
		foreach (var r in new[] { R.ParseDateOnly("05/16/2009"), R.ParseDateOnly("16/05/2009", MonthFirst) })
		{
			_ = r.AssertFailure();
		}
	}

	[Fact]
	public void DateTime__Uses_Culture()
	{
		var expected = new DateTime(2009, 5, 16, 14, 57, 32);
		R.ParseDateTime("05/16/2009 14:57:32", MonthFirst).AssertOk(expected);
		R.ParseDateTime("05/16/2009 14:57:32".AsSpan(), MonthFirst).AssertOk(expected);
		foreach (var r in new[] { R.ParseDateTime("05/16/2009 14:57:32"), R.ParseDateTime("16/05/2009 14:57:32", MonthFirst) })
		{
			_ = r.AssertFailure();
		}
	}

	[Fact]
	public void DateTimeOffset__Uses_Culture_And_Assumes_Utc()
	{
		var expected = new DateTimeOffset(2009, 5, 16, 14, 57, 32, TimeSpan.Zero);
		R.ParseDateTimeOffset("05/16/2009 14:57:32", MonthFirst).AssertOk(expected);
		R.ParseDateTimeOffset("05/16/2009 14:57:32".AsSpan(), MonthFirst).AssertOk(expected);
		foreach (var r in new[] { R.ParseDateTimeOffset("05/16/2009 14:57:32"), R.ParseDateTimeOffset("16/05/2009 14:57:32", MonthFirst) })
		{
			_ = r.AssertFailure();
		}
	}

	[Fact]
	public void TimeOnly__Uses_Culture()
	{
		var expected = new TimeOnly(13, 59);
		R.ParseTimeOnly("1:59 nm", OwnPm).AssertOk(expected);
		R.ParseTimeOnly("1:59 nm".AsSpan(), OwnPm).AssertOk(expected);
		foreach (var r in new[] { R.ParseTimeOnly("1:59 nm") })
		{
			_ = r.AssertFailure();
		}
	}
}
