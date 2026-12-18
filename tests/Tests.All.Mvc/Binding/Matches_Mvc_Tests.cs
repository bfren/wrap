// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Mvc.Binding_Tests;

/// <summary>
/// Sends the same values to a Wrap type and to the built-in type that means the same, and expects the same answer, so
/// MVC's own binders decide what is right.
/// </summary>
public class Matches_Mvc_Tests(BindingApp app) : IClassFixture<BindingApp>
{
	public static TheoryData<string, string> Values =>
		new()
		{
			{ "parameter", "Other=x" },
			{ "parameter", "value=" },
			{ "parameter", "value=%20" },
			{ "parameter", "value=7" },
			{ "parameter", "value=1&value=2" },
			{ "query", "Other=x" },
			{ "query", "value=" },
			{ "query", "value=7" },
			{ "property", "Other=x" },
			{ "property", "Other=x&Value=" },
			{ "property", "Other=x&Value=7" },
			{ "record", "Other=x" },
			{ "record", "Other=x&Value=" },
			{ "record", "Other=x&Value=7" },
			{ "initialised", "Other=x" },
			{ "initialised", "Other=x&Value=" },
			{ "initialised", "Other=x&Value=7" },
			{ "required", "Other=x" },
			{ "required", "Other=x&Value=" },
			{ "required", "Other=x&Value=7" },
			{ "list", "Other=x" },
			{ "list", "Values[0]=1&Values[1]=2" },
			{ "list", "Values[0]=1&Values[1]=&Values[2]=3" },
			{ "list", "Values[0]=1&Values[2]=3" },
			{ "list", "Values=1&Values=2" },
			{ "list", "Values=1&Values=&Values=3" },
			{ "list", "Values.index=a&Values.index=b&Values[a]=1&Values[b]=2" },
			{ "list", "Values.index=a&Values.index=b&Values[a]=1" },
			{ "array", "Other=x" },
			{ "array", "Values[0]=1&Values[1]=2" },
			{ "array", "Values=1&Values=2" },
			{ "rows", "Values[0].Value=1&Values[1].Value=2" },
			{ "rows", "Values[0].Value=&Values[0].Other=x" },
			{ "rows", "Values[0].Value=1&Values[1].Other=x" },
			{ "dictionary", "Other=x" },
			{ "dictionary", "Values[a]=1&Values[b]=2" },
			{ "dictionary", "Values[0].Key=a&Values[0].Value=1&Values[1].Key=b&Values[1].Value=2" }
		};

	// not for string, which can hold any text
	public static TheoryData<string, string> Invalid_Values =>
		new()
		{
			{ "parameter", "value=bad" },
			{ "query", "value=bad" },
			{ "property", "Other=x&Value=bad" },
			{ "record", "Other=x&Value=bad" },
			{ "list", "Values[0]=1&Values[1]=bad" },
			{ "rows", "Values[0].Value=bad" }
		};

	[Theory]
	[MemberData(nameof(Values))]
	[MemberData(nameof(Invalid_Values))]
	public Task Maybe_Binds_As_Nullable(string shape, string form) =>
		AssertSame("nullable-int", "maybe", shape, form);

	[Theory]
	[MemberData(nameof(Values))]
	[MemberData(nameof(Invalid_Values))]
	public Task Nullable_Id_Binds_As_Nullable(string shape, string form) =>
		AssertSame("nullable-int", "nullable-id", shape, form);

	[Theory]
	[MemberData(nameof(Values))]
	public Task Id_Binds_As_String(string shape, string form) =>
		AssertSame("string", "id", shape, form);

	[Theory]
	[MemberData(nameof(Values))]
	[MemberData(nameof(Invalid_Values))]
	public Task Struct_Monad_Binds_As_Int(string shape, string form) =>
		AssertSame("int", "struct", shape, form);

	[Theory]
	[MemberData(nameof(Values))]
	[MemberData(nameof(Invalid_Values))]
	public Task Custom_Binder_Binds_As_Int(string shape, string form) =>
		AssertSame("int", "custom", shape, form);

	[Theory]
	[InlineData("7")]
	[InlineData("bad")]
	[InlineData(null)]
	public Task Id_In_Header_Binds_As_Nullable(string? value) =>
		AssertSame("nullable-int", "nullable-id", x => app.SendHeaderAsync(x, value));

	[Theory]
	[InlineData("nullable-id", "7")]
	[InlineData("nullable-id", "null")]
	[InlineData("maybe", "7")]
	[InlineData("maybe", "null")]
	public Task Json_Body_Binds_As_Nullable(string type, string json) =>
		AssertSame("nullable-int", type, x => app.SendBodyAsync(x, json));

	private Task AssertSame(string mvcType, string wrapType, string shape, string form) =>
		AssertSame(mvcType, wrapType, x => app.SendAsync(x, shape, form));

	private static async Task AssertSame(string mvcType, string wrapType, Func<string, Task<string>> send)
	{
		// Arrange
		var expected = await send(mvcType);
		Assert.StartsWith("200 ", expected, StringComparison.Ordinal); // two 404s would also be the same

		// Act
		var result = await send(wrapType);

		// Assert
		Assert.Equal(expected, result);
	}
}
