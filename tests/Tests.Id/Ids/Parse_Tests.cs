// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Ids.Parse_Tests;

public class TryParse_Tests
{
	[Fact]
	public void IntId_With_Valid_Value__Returns_Id()
	{
		var ok = IntTestId.TryParse("-42", null, out var id);

		Assert.True(ok);
		Assert.Equal(-42, id!.Value);
	}

	[Fact]
	public void UIntId_With_Valid_Value__Returns_Id()
	{
		var ok = UIntTestId.TryParse("42", null, out var id);

		Assert.True(ok);
		Assert.Equal(42u, id!.Value);
	}

	[Fact]
	public void LongId_With_Valid_Value__Returns_Id()
	{
		var ok = LongTestId.TryParse("9000000000", null, out var id);

		Assert.True(ok);
		Assert.Equal(9_000_000_000L, id!.Value);
	}

	[Fact]
	public void ULongId_With_Valid_Value__Returns_Id()
	{
		var ok = ULongTestId.TryParse("18000000000000000000", null, out var id);

		Assert.True(ok);
		Assert.Equal(18_000_000_000_000_000_000UL, id!.Value);
	}

	[Fact]
	public void GuidId_With_Valid_Value__Returns_Id()
	{
		var value = Rnd.Guid;

		var ok = GuidTestId.TryParse(value.ToString(), null, out var id);

		Assert.True(ok);
		Assert.Equal(value, id!.Value);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("abc")]
	[InlineData("1.5")]
	[InlineData("3000000000")]
	public void IntId_With_Invalid_Value__Returns_False(string? input)
	{
		var ok = IntTestId.TryParse(input, null, out var id);

		Assert.False(ok);
		Assert.Null(id);
	}

	[Theory]
	[InlineData("-1")]
	[InlineData("abc")]
	public void UIntId_With_Invalid_Value__Returns_False(string input) =>
		Assert.False(UIntTestId.TryParse(input, null, out _));

	[Theory]
	[InlineData("")]
	[InlineData("not-a-guid")]
	public void GuidId_With_Invalid_Value__Returns_False(string input) =>
		Assert.False(GuidTestId.TryParse(input, null, out _));

	[Fact]
	public void With_Span__Parses_Slice()
	{
		var ok = LongTestId.TryParse("id=42;".AsSpan(3, 2), null, out var id);

		Assert.True(ok);
		Assert.Equal(42L, id!.Value);
	}

	[Fact]
	public void With_Invalid_Span__Returns_False()
	{
		var ok = GuidTestId.TryParse("x".AsSpan(), null, out var id);

		Assert.False(ok);
		Assert.Null(id);
	}

	[Fact]
	public void Ignores_Provider__Uses_InvariantCulture()
	{
		// a culture whose negative sign is not '-' would reject this if the provider were used
		var provider = new System.Globalization.CultureInfo("en-GB") { NumberFormat = { NegativeSign = "~" } };

		var ok = IntTestId.TryParse("-7", provider, out var id);

		Assert.True(ok);
		Assert.Equal(-7, id!.Value);
	}
}

public class Parse_Tests
{
	[Fact]
	public void With_Valid_Value__Returns_Id() =>
		Assert.Equal(42, IntTestId.Parse("42", null).Value);

	[Fact]
	public void With_Valid_Span__Returns_Id() =>
		Assert.Equal(7u, UIntTestId.Parse("[7]".AsSpan(1, 1), null).Value);

	[Fact]
	public void With_Invalid_Span__Throws_FormatException()
	{
		var result = Record.Exception(() => UIntTestId.Parse("-7".AsSpan(), null));

		var ex = Assert.IsType<FormatException>(result);
		Assert.Equal("'-7' is not a valid UIntTestId.", ex.Message);
	}

	[Fact]
	public void With_Invalid_Value__Throws_FormatException()
	{
		var result = Record.Exception(() => IntTestId.Parse("abc", null));

		var ex = Assert.IsType<FormatException>(result);
		Assert.Equal("'abc' is not a valid IntTestId.", ex.Message);
	}
}

public sealed record class IntTestId : IntId<IntTestId>;
public sealed record class UIntTestId : UIntId<UIntTestId>;
public sealed record class LongTestId : LongId<LongTestId>;
public sealed record class ULongTestId : ULongId<ULongTestId>;
public sealed record class GuidTestId : GuidId<GuidTestId>;
