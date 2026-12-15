// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Abstracts;

public abstract class Parse_Tests<T>
{
	public delegate Result<T> ParseSpan(ReadOnlySpan<char> input);

	public delegate Result<T> ParseString(string? input);

	public abstract void Test00_Valid_Input_Returns_Ok_With_Parsed_Value(string input);

	protected static void Test00(string input, Func<string, T> parse, ParseSpan parseSpan, ParseString parseString)
	{
		// Arrange
		var expected = parse(input);

		// Act
		var r0 = parseSpan(input.AsSpan());
		var r1 = parseString(input);

		// Assert
		r0.AssertOk(expected);
		r1.AssertOk(expected);
	}

	public abstract void Test01_Invalid_Input_Returns_Failure(string input);

	protected static void Test01(string input, ParseSpan parseSpan, ParseString parseString)
	{
		// Arrange

		// Act
		var r0 = parseSpan(input.AsSpan());
		var r1 = parseString(input);

		// Assert
		_ = r0.AssertFailure("'{Value}' is not a valid {Type}.", input, typeof(T).Name);
		_ = r1.AssertFailure("'{Value}' is not a valid {Type}.", input, typeof(T).Name);
	}

	public abstract void Test02_Null_Input_Returns_Failure();

	protected static void Test02(ParseSpan parseSpan, ParseString parseString)
	{
		// Arrange
		string? input = null;

		// Act
		var r0 = parseSpan(input.AsSpan());
		var r1 = parseString(input);

		// Assert
		_ = r0.AssertFailure("'{Value}' is not a valid {Type}.", string.Empty, typeof(T).Name);
		_ = r1.AssertFailure("'{Value}' is not a valid {Type}.", null, typeof(T).Name);
	}
}
