// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Functions_Tests;

public class ParseDateOnly_Tests : Abstracts.Parse_Tests<DateOnly>
{
	[Theory]
	[MemberData(nameof(ParseInput.Valid_DateOnly), MemberType = typeof(ParseInput))]
	public override void Test00_Valid_Input_Returns_Ok_With_Parsed_Value(string input) =>
		Test00(input, s => DateOnly.Parse(s, F.DisplayCulture), R.ParseDateOnly, R.ParseDateOnly);

	[Theory]
	[MemberData(nameof(ParseInput.Invalid_DateOnly), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Valid_DateTime), MemberType = typeof(ParseInput))]
	[MemberData(nameof(ParseInput.Invalid_DateTime), MemberType = typeof(ParseInput))]
	public override void Test01_Invalid_Input_Returns_Failure(string input) =>
		Test01(input, R.ParseDateOnly, R.ParseDateOnly);

	[Fact]
	public override void Test02_Null_Input_Returns_Failure() =>
		Test02(R.ParseDateOnly, R.ParseDateOnly);
}
