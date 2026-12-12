// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseUInt64_Tests : Abstracts.Parse_Tests<ulong>
{
	public static TheoryData<string> Extreme_ULong_Input() =>
		[
			ulong.MinValue.ToString(F.DisplayCulture),
			ulong.MaxValue.ToString(F.DisplayCulture)
		];

	[Theory]
	[MemberData(nameof(ParseUInt16_Tests.Valid_Unsigned_Integer_Input), MemberType = typeof(ParseUInt16_Tests))]
	[MemberData(nameof(Extreme_ULong_Input))]
	public override void Test00_Valid_Input_Returns_Parsed_Result(string? input) =>
		Test00(input, s => ulong.Parse(s, F.DisplayCulture), M.Parse<ulong>, M.Parse<ulong>);

	[Theory]
	[MemberData(nameof(ParseUInt16_Tests.Invalid_Unsigned_Integer_Input), MemberType = typeof(ParseUInt16_Tests))]
	public override void Test01_Invalid_Input_Returns_None(string? input) =>
		Test01(input, M.Parse<ulong>, M.Parse<ulong>);

	[Theory]
	[InlineData(null)]
	public override void Test02_Null_Input_Returns_None(string? input) =>
		Test02(input, M.Parse<ulong>, M.Parse<ulong>);
}
