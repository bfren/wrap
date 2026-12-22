// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wrap.Json.ResultJsonClassifier_Tests;

public partial class Deserialize_Tests
{
	public static TheoryData<JsonSerializerOptions> All_Options =>
		[
			new JsonSerializerOptions(),
			new JsonSerializerOptions(JsonSerializerDefaults.Web),
			new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseUpper },
			new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault },
			new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull },
			new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault, RespectNullableAnnotations = true },
			new JsonSerializerOptions { TypeInfoResolver = Context.Default },
			new JsonSerializerOptions(JsonSerializerDefaults.Web) { TypeInfoResolver = Context.Default }
		];

	[Theory]
	[MemberData(nameof(All_Options), DisableDiscoveryEnumeration = true)]
	public void Ok__Round_Trips(JsonSerializerOptions options)
	{
		// Arrange
		var input = R.Wrap(Rnd.Int);

		// Act
		var result = RoundTrip(input, options);

		// Assert
		Assert.Equal(input, result);
	}

	[Theory]
	[MemberData(nameof(All_Options), DisableDiscoveryEnumeration = true)]
	public void Ok_Default_Value__Round_Trips(JsonSerializerOptions options)
	{
		// Arrange
		var input = R.Wrap(0);

		// Act
		var result = RoundTrip(input, options);

		// Assert
		Assert.Equal(input, result);
	}

	[Theory]
	[MemberData(nameof(All_Options), DisableDiscoveryEnumeration = true)]
	public void Failure_Without_Args__Round_Trips(JsonSerializerOptions options)
	{
		// Arrange
		Result<int> input = R.Fail(Rnd.Str)
			.WithContext(Rnd.Str, Rnd.Str)
			.WithKind(FailureKind.NotFound)
			.WithLevel(Logging.LogLevel.Error);

		// Act
		var result = RoundTrip(input, options);

		// Assert
		Assert.Equal(input, result);
	}

	[Theory]
	[MemberData(nameof(All_Options), DisableDiscoveryEnumeration = true)]
	public void Failure_With_Default_Level__Round_Trips(JsonSerializerOptions options)
	{
		// Arrange
		Result<int> input = R.Fail(Rnd.Str).WithLevel(Logging.LogLevel.Unknown);

		// Act
		var result = RoundTrip(input, options);

		// Assert
		Assert.Equal(input, result);
	}

	[Theory]
	[MemberData(nameof(All_Options), DisableDiscoveryEnumeration = true)]
	public void Default_Failure__Round_Trips(JsonSerializerOptions options)
	{
		// Arrange
		Result<int> input = default(Failure);

		// Act
		var result = RoundTrip(input, options);

		// Assert
		Assert.Equal(input, result);
	}

	[Theory]
	[InlineData("""{"Message":"m","Level":8}""")]
	[InlineData("""{"Message":"m","Level":8,"Args":null}""")]
	public void Failure_With_Missing_Or_Null_Args__Args_Is_Empty(string json)
	{
		// Arrange

		// Act
		var result = JsonSerializer.Deserialize<Result<int>>(json);

		// Assert
		Assert.Empty(Assert.IsType<Failure>(result.Value).Args);
	}

	[Fact]
	public void Failure_With_Args__Args_Are_JsonElement()
	{
		// Arrange
		var arg = Rnd.Int;
		Result<int> input = R.Fail("Order {Id}", arg);

		// Act
		var result = RoundTrip(input, JsonSerializerOptions.Default);

		// Assert
		var failure = Assert.IsType<Failure>(result.Value);
		Assert.Equal(arg, Assert.IsType<JsonElement>(Assert.Single(failure.Args)).GetInt32());
		Assert.NotEqual(input, result);
	}

	[Fact]
	public void Nested_Result_And_Maybe__Round_Trip()
	{
		// Arrange
		var nested = R.Wrap(R.Wrap(Rnd.Int));
		var some = R.Wrap(M.Wrap(Rnd.Int));
		var none = R.Wrap(default(Maybe<int>));

		// Act
		var nestedResult = RoundTrip(nested, JsonSerializerOptions.Default);
		var someResult = RoundTrip(some, JsonSerializerOptions.Default);
		var noneResult = RoundTrip(none, JsonSerializerOptions.Default);

		// Assert
		Assert.Equal(nested, nestedResult);
		Assert.Equal(some, someResult);
		Assert.Equal(none, noneResult);
	}

	[Theory]
	[InlineData("""{"other":{"Value":1},"Value":42}""")]
	[InlineData("""{"Value":42,"other":[1]}""")]
	[InlineData("""{"\u0056alue":42}""")]
	public void Value_Property_Anywhere_In_Object__Reads_Ok(string json)
	{
		// Arrange

		// Act
		var result = JsonSerializer.Deserialize<Result<int>>(json);

		// Assert
		Assert.Equal(R.Wrap(42), result);
	}

	[Fact]
	public void Value_Property_Only_In_Nested_Object__Reads_Failure()
	{
		// Arrange
		var json = """{"other":{"Value":1},"Message":"m","Level":8}""";

		// Act
		var result = JsonSerializer.Deserialize<Result<int>>(json);

		// Assert
		Assert.Equal("m", Assert.IsType<Failure>(result.Value).Message);
	}

	[Fact]
	public void Name_In_Other_Case__Follows_PropertyNameCaseInsensitive()
	{
		// Arrange
		var json = """{"vALUE":42}""";
		var insensitive = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

		// Act
		var result = JsonSerializer.Deserialize<Result<int>>(json, insensitive);
		var exception = Record.Exception(() => JsonSerializer.Deserialize<Result<int>>(json));

		// Assert
		Assert.Equal(R.Wrap(42), result);
		Assert.IsType<JsonException>(exception);
	}

	[Fact]
	public async Task Stream_Read_In_Small_Buffers__Finds_Value_After_Large_Property()
	{
		// Arrange
		var json = $$"""{"other":"{{new string('x', 50_000)}}","Value":42}""";
		using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
		var options = new JsonSerializerOptions { DefaultBufferSize = 16 };

		// Act
		var result = await JsonSerializer.DeserializeAsync<Result<int>>(stream, options, TestContext.Current.CancellationToken);

		// Assert
		Assert.Equal(R.Wrap(42), result);
	}

	// the classifier's reader is not on its last block while more JSON is still to come, and Skip() throws then
	[Fact]
	public async Task Stream_With_More_Json_After_Result__Reads_Every_Result()
	{
		// Arrange
		Result<int>[] input = [.. Enumerable.Range(0, 1_000).Select(i => i % 2 == 0 ? R.Wrap(i) : R.Fail(Rnd.Str))];
		using var stream = new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(input));
		var options = new JsonSerializerOptions { DefaultBufferSize = 16 };

		// Act
		var result = await JsonSerializer.DeserializeAsync<Result<int>[]>(stream, options, TestContext.Current.CancellationToken);

		// Assert
		Assert.Equal(input, result);
	}

	[Theory]
	[InlineData("{}")]
	[InlineData("""{"Message":"m"}""")]
	[InlineData("""{"Value":null}""")]
	[InlineData("""{"Value":"abc"}""")]
	[InlineData("42")]
	[InlineData("true")]
	[InlineData("\"abc\"")]
	[InlineData("[]")]
	[InlineData("")]
	public void Invalid_Json__Throws_JsonException(string json)
	{
		// Arrange

		// Act
		var result = Record.Exception(() => JsonSerializer.Deserialize<Result<int>>(json));

		// Assert
		Assert.IsType<JsonException>(result);
	}

	[Fact]
	public void Invalid_Value__Exception_Has_Path_To_Value()
	{
		// Arrange
		var json = """{"Test":{"Value":"abc"}}""";

		// Act
		var result = Record.Exception(() => JsonSerializer.Deserialize<Wrapper>(json));

		// Assert
		Assert.Equal("$.Test.Value", Assert.IsType<JsonException>(result).Path);
	}

	[Fact]
	public void Null_Ref_Type_Value__Reads_Null_Value_Failure()
	{
		// Arrange

		// Act
		var result = JsonSerializer.Deserialize<Result<string>>("""{"Value":null}""");

		// Assert
		Assert.Equal(new Result<string>(new Ok<string>(null!)), result);
	}

	[Fact]
	public void Json_Null__Reads_Default()
	{
		// Arrange

		// Act
		var result = JsonSerializer.Deserialize<Result<int>>("null");

		// Assert
		Assert.Equal(default, result);
	}

	private static Result<T> RoundTrip<T>(Result<T> value, JsonSerializerOptions options) =>
		JsonSerializer.Deserialize<Result<T>>(JsonSerializer.Serialize(value, options), options);

	public sealed record class Wrapper(Result<int> Test);

	[JsonSerializable(typeof(Result<int>))]
	internal sealed partial class Context : JsonSerializerContext;
}
