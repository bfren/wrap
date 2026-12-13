// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseTimeOnly_Tests : Abstracts.Parse_Tests<TimeOnly>
{
	[Theory]
	[MemberData(nameof(ParseInput.Valid_TimeOnly), MemberType = typeof(ParseInput))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => TimeOnly.Parse(s, F.DisplayCulture), M.ParseTimeOnly, M.ParseTimeOnly);

	[Theory]
	[MemberData(nameof(ParseInput.Invalid_TimeOnly), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Valid_DateTime), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Invalid_DateTime), MemberType = typeof(ParseInput))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.ParseTimeOnly, M.ParseTimeOnly);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.ParseTimeOnly, M.ParseTimeOnly);
}
