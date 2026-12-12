// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseDecimal_Tests : Abstracts.Parse_Tests<decimal>
{
	// decimal.TryParse defaults to NumberStyles.Number, which allows a trailing sign but no exponent
	public static TheoryData<string> Valid_Decimal_Trailing_Sign_Input() =>
		[
			"1-",
			"1.01-"
		];

	public static TheoryData<string> Invalid_Decimal_Input() =>
		[
			"",
			"Invalid",
			"(1)",
			"1.00.1",
			"£1",
			"£1.10"
		];

	public static TheoryData<string> Extreme_Decimal_Input() =>
		[
			decimal.MinValue.ToString(F.DisplayCulture),
			decimal.MaxValue.ToString(F.DisplayCulture)
		];

	[Theory]
	[MemberData(nameof(ParseSingle_Tests.Valid_Float_Input), MemberType = typeof(ParseSingle_Tests))]
	[MemberData(nameof(Valid_Decimal_Trailing_Sign_Input))]
	[MemberData(nameof(Extreme_Decimal_Input))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => decimal.Parse(s, F.DisplayCulture), M.Parse<decimal>, M.Parse<decimal>);

	[Theory]
	[MemberData(nameof(Invalid_Decimal_Input))]
	[MemberData(nameof(ParseSingle_Tests.Valid_Float_Exponential_Input), MemberType = typeof(ParseSingle_Tests))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.Parse<decimal>, M.Parse<decimal>);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.Parse<decimal>, M.Parse<decimal>);
}
