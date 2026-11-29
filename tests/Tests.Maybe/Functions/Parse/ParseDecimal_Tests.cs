// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseDecimal_Tests : Abstracts.Parse_Tests<decimal>
{
	public static TheoryData<string> Extreme_Decimal_Input() =>
		[
			decimal.MinValue.ToString(F.DefaultCulture),
			decimal.MaxValue.ToString(F.DefaultCulture)
		];

	[Theory]
	[MemberData(nameof(ParseSingle_Tests.Valid_Float_Input), MemberType = typeof(ParseSingle_Tests))]
	[MemberData(nameof(Extreme_Decimal_Input))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => decimal.Parse(s, F.DefaultCulture), M.ParseDecimal, M.ParseDecimal);

	[Theory]
	[MemberData(nameof(ParseSingle_Tests.Invalid_Float_Input), MemberType = typeof(ParseSingle_Tests))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.ParseDecimal, M.ParseDecimal);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.ParseDecimal, M.ParseDecimal);
}
