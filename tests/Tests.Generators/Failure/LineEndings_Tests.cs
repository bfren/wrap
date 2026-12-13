// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.CodeAnalysis.CSharp;

namespace Wrap.Generators.FailureGenerator_Tests;

public class LineEndings_Tests
{
	[Fact]
	public void Generated_Source__Uses_Only_LF()
	{
		// Arrange
		// a nested type, an exception, a level and a kind, so every line the generator writes is included
		var compilation = Diagnostics_Tests.CreateCompilation(
			"""
			public static partial class Nested
			{
				[Failure("Unable to read {Path}", LogLevel.Error, Kind = "Test.Unreadable")]
				public static partial Failure F(System.Exception ex, string path);
			}
			"""
		);

		// Act
		var trees = CSharpGeneratorDriver.Create(new FailureGenerator())
			.RunGenerators(compilation, TestContext.Current.CancellationToken)
			.GetRunResult()
			.GeneratedTrees;

		// Assert
		var source = Assert.Single(trees).GetText(TestContext.Current.CancellationToken).ToString();
		Assert.Contains("partial class @Nested\n", source);
		Assert.Contains("Level = ", source);
		Assert.Contains("Kind = ", source);
		Assert.DoesNotContain('\r', source);
	}
}
