// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap;

/// <summary>
/// Date and time input for the <c>M.Parse…</c> and <c>R.Parse…</c> tests, shared so both read the same values.
/// </summary>
public static class ParseInput
{
	public static TheoryData<string> Valid_DateOnly() =>
		[
			"16/5/2009",
			"2009-05-16",
			"16 May 2009",
			"Sat, 16 May 2009"
		];

	public static TheoryData<string> Invalid_DateOnly() =>
		[
			"Invalid DateOnly",
			"5/16/2009",
			"2009-16-5",
			"32/5/2009",
			"2009-5-32",
			"16/13/2009",
			"2009-13-16",
			"16/5/10000",
			"10000-5-16",
			"32 May 2009",
			"Fri, 16 May 2009"
		];

	public static TheoryData<string> Valid_DateTime() =>
		[
			"16/5/2009 14:57:32.8",
			"2009-05-16 14:57:32.8",
			"2009-05-16T14:57:32.8375298-04:00",
			"16/5/2008 14:57:32.80 -07:00",
			"16 May 2008 2:57:32.8 PM",
			"16-05-2009 1:00:32 PM",
			"Sat, 16 May 2009 20:10:57 GMT"
		];

	public static TheoryData<string> Invalid_DateTime() =>
		[
			"Invalid DateTime",
			"5/16/2009 14:57:32.8",
			"2009-16-05 14:57:32.8",
			"2009-16-05T14:57:32.8375298-04:00",
			"5/16/2008 14:57:32.80 -07:00",
			"05-16-2009 1:00:32 PM",
			"Fri, 16 May 2009 20:10:57 GMT"
		];

	public static TheoryData<string> Valid_TimeOnly() =>
		[
			"13:59",
			"1:59 PM",
			"13:59 PM",
			"13:59:59",
			"1:59:59 PM",
			"1.59.59 PM"
		];

	public static TheoryData<string> Invalid_TimeOnly() =>
		[
			"Invalid TimeOnly",
			"1:59.59 PM",
			"24:59",
			"13:79",
			"1:79 PM"
		];
}
