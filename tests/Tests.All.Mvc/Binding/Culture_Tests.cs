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
}
