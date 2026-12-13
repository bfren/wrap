// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap.Functions_Tests;

public class ParseDateTime_Tests : Abstracts.Parse_Tests<DateTime>
{
	[Theory]
	[MemberData(nameof(ParseInput.Valid_DateOnly), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Valid_DateTime), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Valid_TimeOnly), MemberType = typeof(ParseInput))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => DateTime.Parse(s, F.DisplayCulture, DateTimeStyles.RoundtripKind), M.ParseDateTime, M.ParseDateTime);

	[Theory]
	[MemberData(nameof(ParseInput.Invalid_DateOnly), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Invalid_DateTime), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Invalid_TimeOnly), MemberType = typeof(ParseInput))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.ParseDateTime, M.ParseDateTime);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.ParseDateTime, M.ParseDateTime);
}
