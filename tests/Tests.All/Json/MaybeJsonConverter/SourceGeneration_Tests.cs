// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wrap.Json.MaybeJsonConverter_Tests;

public partial class SourceGeneration_Tests
{
	[Fact]
	public void Without_Registered_Converters_Writes_And_Reads_Maybe()
	{
		// Arrange
		var value = new Holder(Rnd.Int, M.None, Code.Wrap(Rnd.Str));

		// Act
		var json = JsonSerializer.Serialize(value, JsonSerializerOptions.Default);
		var result = JsonSerializer.Deserialize<Holder>(json, JsonSerializerOptions.Default);

		// Assert
		Assert.Equal($"{{\"Some\":{value.Some.Unwrap()},\"None\":null,\"Code\":\"{value.Code.Value}\"}}", json);
		Assert.Equal(value, result);
	}

	[Fact]
	public void With_Source_Generated_Context_Writes_And_Reads_Maybe_And_Marked_Monad()
	{
		// Arrange
		var value = new Holder(Rnd.Int, M.None, Code.Wrap(Rnd.Str));
		var options = new JsonSerializerOptions { TypeInfoResolver = Context.Default };

		// Act
		var json = JsonSerializer.Serialize(value, options);
		var result = JsonSerializer.Deserialize<Holder>(json, options);

		// Assert
		Assert.Equal($"{{\"Some\":{value.Some.Unwrap()},\"None\":null,\"Code\":\"{value.Code.Value}\"}}", json);
		Assert.Equal(value, result);
	}

	public sealed record class Holder(Maybe<int> Some, Maybe<string> None, Code Code);

	[JsonConverter(typeof(MonadJsonConverter<Code, string>))]
	public sealed record class Code() : Monad<Code, string>(Rnd.Str);

	[JsonSerializable(typeof(Holder))]
	[JsonSerializable(typeof(int))]
	[JsonSerializable(typeof(string))]
	internal sealed partial class Context : JsonSerializerContext;
}
