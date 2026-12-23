// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Dapper;

namespace Abstracts;

public abstract class Parse_Tests<TId, TIdValue, TIdTypeHandler>
	where TId : Id<TId, TIdValue>, new()
	where TIdValue : struct
	where TIdTypeHandler : IdTypeHandler<TId, TIdValue>, new()
{
	public static TheoryData<object> Null_Or_Empty_Data =>
		[
			null!,
			DBNull.Value,
			"",
			" " // a fixed-width text column pads an empty value with spaces
		];

	public abstract void Test00_Null_Or_Empty_Input__Returns_Default(object input);

	protected static void Test00(object input, TIdValue defaultValue)
	{
		// Arrange
		var handler = new TIdTypeHandler();

		// Act
		var result = handler.Parse(input);

		// Assert
		Assert.Equal(defaultValue, result?.Value);
	}

	public static TheoryData<object> Not_An_Id_Data =>
		[
			"something wrong here",
			"NaN",
			"1e400", // too big for a double, so it isn't known to be a number
			true,
			DateTime.UnixEpoch,
			Array.Empty<byte>(),
			new byte[15],
			new byte[17]
		];

	// the default ID would hide a mapping mistake, and could match or write the wrong row (#351)
	[Theory]
	[MemberData(nameof(Not_An_Id_Data))]
	public void Not_An_Id__Throws_FormatException(object input)
	{
		// Arrange
		var handler = new TIdTypeHandler();

		// Act
		var result = Record.Exception(() => handler.Parse(input));

		// Assert
		var ex = Assert.IsType<FormatException>(result);
		Assert.Contains($"is not a valid {typeof(TIdValue).Name} for {typeof(TId).Name}", ex.Message);
	}

	public abstract void Test01_Valid_Input__Returns_Id(object input, TIdValue? expected);

	protected static void Test01(object input, Func<string, TIdValue> getExpected)
	{
		// Arrange
		var handler = new TIdTypeHandler();
		var expected = getExpected(input.ToString()!);

		// Act
		var result = handler.Parse(input);

		// Assert
		Assert.Equal(expected, result?.Value);
	}
}
