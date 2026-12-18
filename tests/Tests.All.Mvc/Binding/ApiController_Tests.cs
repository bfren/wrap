// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Mvc.Binding_Tests;

public class ApiController_Tests(BindingApp app) : IClassFixture<BindingApp>
{
	[Theory]
	[InlineData("maybe", "value=7", "200 Some")]
	[InlineData("maybe", "value=", "200 None")]
	[InlineData("maybe", "Other=x", "200 None")]
	[InlineData("maybe", "value=bad", "400")]
	[InlineData("nullable-id", "value=7", "200 ID")]
	[InlineData("nullable-id", "value=", "200 null")]
	[InlineData("nullable-id", "Other=x", "200 null")]
	[InlineData("nullable-id", "value=bad", "400")]
	[InlineData("id", "value=7", "200 ID")]
	[InlineData("id", "value=", "400")]
	[InlineData("id", "Other=x", "400")]
	[InlineData("id", "value=bad", "400")]
	public async Task Returns_400_Only_When_Invalid(string type, string form, string expected)
	{
		// Arrange

		// Act
		var result = await app.SendAsync("api", type, form);

		// Assert
		Assert.Equal(expected, result);
	}
}
