// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseDateOnly_Tests : Abstracts.Parse_Tests<DateOnly>
{
	[Theory]
	[MemberData(nameof(ParseInput.Valid_DateOnly), MemberType = typeof(ParseInput))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => DateOnly.Parse(s, F.DisplayCulture), M.ParseDateOnly, M.ParseDateOnly);

	[Theory]
	[MemberData(nameof(ParseInput.Invalid_DateOnly), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Valid_DateTime), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Invalid_DateTime), MemberType = typeof(ParseInput))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.ParseDateOnly, M.ParseDateOnly);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.ParseDateOnly, M.ParseDateOnly);
}
