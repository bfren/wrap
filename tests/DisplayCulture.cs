// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap;

/// <summary>
/// Tests that change <see cref="F.DisplayCulture"/>, which is one setting for the whole process, so they run on their
/// own after every parallel test has finished.
/// </summary>
[CollectionDefinition(nameof(DisplayCultureCollection), DisableParallelization = true)]
public sealed class DisplayCultureCollection;

/// <summary>
/// Sets <see cref="F.DisplayCulture"/> to <see cref="Unusual"/>, or the culture passed in, and puts the previous culture back when disposed.
/// Use only in a class marked <c>[Collection(nameof(DisplayCultureCollection))]</c>.
/// </summary>
public sealed class DisplayCultureScope : IDisposable
{
	/// <summary>
	/// A culture an app might set that reads numbers differently from the invariant one: decimal comma and thousands
	/// dot (as de-DE does), and a negative sign of <c>~</c>, so <c>"42.5"</c> reads as 425 and <c>"-7"</c> does not
	/// read at all. Built from the invariant culture, so it needs no culture data from the operating system.
	/// </summary>
	public static CultureInfo Unusual { get; } =
		CreateUnusual();

	private readonly CultureInfo previous =
		F.DisplayCulture;

	public DisplayCultureScope() : this(Unusual) { }

	public DisplayCultureScope(CultureInfo culture) =>
		F.DisplayCulture = culture;

	public void Dispose() =>
		F.DisplayCulture = previous;

	private static CultureInfo CreateUnusual()
	{
		var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
		culture.NumberFormat.NumberDecimalSeparator = ",";
		culture.NumberFormat.NumberGroupSeparator = ".";
		culture.NumberFormat.NegativeSign = "~";
		return CultureInfo.ReadOnly(culture);
	}
}
