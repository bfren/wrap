// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Mvc.Binding_Tests;

/// <summary>
/// The culture a value is read with depends on where it came from, not on the culture of the request. With
/// <c>InvariantGlobalization</c> every request has the invariant culture, which is the empty name here.
/// </summary>
[Collection(nameof(DisplayCultureCollection))]
public class Culture_Tests(BindingApp app) : IClassFixture<BindingApp>
{
	public static TheoryData<string> RequestCultures =>
		["", "en-US", "sv-SE"];

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_Date_Reads_With_DisplayCulture(string requestCulture)
	{
		// Arrange

		// Act
		var r0 = await app.SendAsync("culture", "date", "value=03/04/2026", requestCulture);
		var r1 = await app.SendAsync("culture", "date", "value=25/12/2026", requestCulture);
		var r2 = await app.SendAsync("culture", "monad", "value=03/04/2026", requestCulture);

		// Assert
		Assert.Equal("200 2026-04-03", r0);
		Assert.Equal("200 2026-12-25", r1);
		Assert.Equal("200 2026-04-03", r2);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_List_Reads_With_DisplayCulture(string requestCulture)
	{
		// Arrange

		// Act
		var r0 = await app.SendAsync("culture", "list", "Values[0]=03/04/2026&Values[1]=25/12/2026", requestCulture);
		var r1 = await app.SendAsync("culture", "list", "Values=03/04/2026&Values=25/12/2026", requestCulture);

		// Assert
		Assert.Equal("200 2026-04-03,2026-12-25", r0);
		Assert.Equal("200 2026-04-03,2026-12-25", r1);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Route_And_Query_Dates_Read_With_InvariantCulture(string requestCulture)
	{
		// Arrange

		// Act
		var r0 = await app.SendAsync("culture", "date?value=03/04/2026", null, requestCulture);
		var r1 = await app.SendAsync("culture", "date/03-04-2026", null, requestCulture);

		// Assert
		Assert.Equal("200 2026-03-04", r0);
		Assert.Equal("200 2026-03-04", r1);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task FromQuery_Date_Ignores_Form_Field_With_Same_Name(string requestCulture)
	{
		// Arrange

		// Act
		var result = await app.SendAsync("culture", "from-query?value=03/04/2026", "value=25/12/2026", requestCulture);

		// Assert
		Assert.Equal("200 2026-03-04", result);
	}

	// MVC reads model[Value], the name jQuery posts, as model.Value, but only after the query
	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Query_Date_Ignores_JQuery_Form_Field_With_Same_Name(string requestCulture)
	{
		// Arrange

		// Act
		var r0 = await app.SendAsync("culture", "model?model.Value=03/04/2026", "model[Value]=25/12/2026", requestCulture);
		var r1 = await app.SendAsync("culture", "model", "model[Value]=03/04/2026", requestCulture);

		// Assert
		Assert.Equal("200 2026-03-04", r0);
		Assert.Equal("200 2026-04-03", r1);
	}

	// MVC writes number and date inputs with the invariant culture, and names them in a hidden __Invariant field
	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_Field_Marked_Invariant_Reads_With_InvariantCulture(string requestCulture)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var r0 = await app.SendAsync("culture", "decimal", "value=42,5", requestCulture);
		var r1 = await app.SendAsync("culture", "decimal", "value=42.5&__Invariant=value", requestCulture);
		var r2 = await app.SendAsync("culture", "decimal", "value=42.5&__Invariant=Other&__Invariant=Value", requestCulture);

		// Assert
		Assert.Equal("200 42.5", r0);
		Assert.Equal("200 42.5", r1);
		Assert.Equal("200 42.5", r2);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_Maybe_Monad_Reads_With_DisplayCulture(string requestCulture)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var r0 = await app.SendAsync("culture", "maybe-price", "value=1.234", requestCulture);
		var r1 = await app.SendAsync("culture", "maybe-price", "value=1,5", requestCulture);
		var r2 = await app.SendAsync("culture", "maybe-price", "value=42.5&__Invariant=value", requestCulture);
		var r3 = await app.SendAsync("culture", "maybe-price", "value=", requestCulture);

		// Assert
		Assert.Equal("200 1234", r0);
		Assert.Equal("200 1.5", r1);
		Assert.Equal("200 42.5", r2);
		Assert.Equal("200 -", r3);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_Maybe_Monad_Date_Reads_With_DisplayCulture(string requestCulture)
	{
		// Arrange

		// Act
		var r0 = await app.SendAsync("culture", "maybe-date", "value=03/04/2026", requestCulture);
		var r1 = await app.SendAsync("culture", "maybe-date", "value=25/12/2026", requestCulture);
		var r2 = await app.SendAsync("culture", "maybe-date-list", "Values[0]=03/04/2026&Values[1]=&Values[2]=25/12/2026", requestCulture);

		// Assert
		Assert.Equal("200 2026-04-03", r0);
		Assert.Equal("200 2026-12-25", r1);
		Assert.Equal("200 2026-04-03,-,2026-12-25", r2);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Route_And_Query_Maybe_Monads_Read_With_InvariantCulture(string requestCulture)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var r0 = await app.SendAsync("culture", "maybe-price?value=1.234", null, requestCulture);
		var r1 = await app.SendAsync("culture", "maybe-price/1.234", null, requestCulture);
		var r2 = await app.SendAsync("culture", "maybe-date?value=03/04/2026", null, requestCulture);

		// Assert
		Assert.Equal("200 1.234", r0);
		Assert.Equal("200 1.234", r1);
		Assert.Equal("200 2026-03-04", r2);
	}

	// With no offset it is UTC, not the server's time zone. A server on UTC can't tell the two apart.
	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Maybe_Monad_DateTimeOffset_Keeps_Offset_Or_Assumes_Utc(string requestCulture)
	{
		// Arrange

		// Act
		var r0 = await app.SendAsync("culture", "maybe-date-time-offset", "value=03/04/2026 10:00 %2B05:30", requestCulture);
		var r1 = await app.SendAsync("culture", "maybe-date-time-offset", "value=03/04/2026 10:00", requestCulture);
		var r2 = await app.SendAsync("culture", "maybe-date-time-offset?value=2026-04-03T10:00:00%2B05:30", null, requestCulture);
		var r3 = await app.SendAsync("culture", "maybe-date-time-offset?value=2026-04-03T10:00:00", null, requestCulture);

		// Assert
		Assert.Equal("200 2026-04-03 10:00 +05:30", r0);
		Assert.Equal("200 2026-04-03 10:00 +00:00", r1);
		Assert.Equal("200 2026-04-03 10:00 +05:30", r2);
		Assert.Equal("200 2026-04-03 10:00 +00:00", r3);
	}

	// DisplayCultureScope writes a negative sign as ~, so -7 only reads with the invariant culture
	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_Maybe_Id_Reads_With_InvariantCulture(string requestCulture)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = await app.SendAsync("culture", "maybe-id", "value=-7", requestCulture);

		// Assert
		Assert.Equal("200 -7", result);
	}

	[Theory]
	[MemberData(nameof(RequestCultures))]
	public async Task Form_Half_Reads_With_DisplayCulture(string requestCulture)
	{
		// Arrange
		using var culture = new DisplayCultureScope();

		// Act
		var result = await app.SendAsync("culture", "half", "value=1,5", requestCulture);

		// Assert
		Assert.Equal("200 1.5", result);
	}
}
