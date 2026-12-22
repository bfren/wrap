// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text.Json;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;

namespace Wrap.Json.ResultJsonClassifier_Tests;

// Apps already store and send this JSON, so its shape must not change (#342)
public class Serialize_Tests
{
	[Fact]
	public void Ok__Writes_Object_With_Value()
	{
		// Arrange
		var value = Rnd.Int;

		// Act
		var result = JsonSerializer.Serialize(R.Wrap(value));
		var web = JsonSerializer.Serialize(R.Wrap(value), JsonSerializerOptions.Web);

		// Assert
		Assert.Equal($$"""{"Value":{{value}}}""", result);
		Assert.Equal($$"""{"value":{{value}}}""", web);
	}

	[Fact]
	public void Failure__Writes_Failure_Object()
	{
		// Arrange
		Result<int> value = R.Fail("Status {Code}", 200);

		// Act
		var result = JsonSerializer.Serialize(value);

		// Assert
		Assert.Equal("""{"Args":[200],"Context":null,"Kind":null,"Level":8,"Message":"Status {Code}"}""", result);
	}

	[Fact]
	public void Ok_Default_Value_With_WhenWritingDefault__Still_Writes_Value()
	{
		// Arrange
		var options = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault };

		// Act
		var result = JsonSerializer.Serialize(R.Wrap(0), options);

		// Assert
		Assert.Equal("""{"Value":0}""", result);
	}

	// a JsonConverter would make the schema 'true', so OpenAPI documents would lose the shape
	[Fact]
	public void Schema__Describes_Both_Cases()
	{
		// Arrange

		// Act
		var result = JsonSerializerOptions.Default.GetJsonSchemaAsNode(typeof(Result<int>));

		// Assert
		Assert.Equal(2, result["anyOf"]!.AsArray().Count);
	}
}
