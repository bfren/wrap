// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseIntPtr_Tests : Abstracts.Parse_Tests<nint>
{
	public static TheoryData<string> Extreme_NInt_Input() =>
		[
			nint.MinValue.ToString(F.DisplayCulture),
			nint.MaxValue.ToString(F.DisplayCulture)
		];

	[Theory]
	[MemberData(nameof(ParseInt16_Tests.Valid_Integer_Input), MemberType = typeof(ParseInt16_Tests))]
	[MemberData(nameof(Extreme_NInt_Input))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => nint.Parse(s, F.DisplayCulture), M.Parse<nint>, M.Parse<nint>);

	[Theory]
	[MemberData(nameof(ParseInt16_Tests.Invalid_Integer_Input), MemberType = typeof(ParseInt16_Tests))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.Parse<nint>, M.Parse<nint>);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.Parse<nint>, M.Parse<nint>);
}
