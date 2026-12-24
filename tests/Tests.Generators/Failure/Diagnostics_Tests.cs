// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Wrap.Generators.FailureGenerator_Tests;

public class Diagnostics_Tests
{
	private static string[] GetDiagnosticIds(string method)
	{
		_ = CSharpGeneratorDriver.Create(new FailureGenerator())
			.RunGeneratorsAndUpdateCompilation(CreateCompilation(method), out _, out var diagnostics, TestContext.Current.CancellationToken);

		return [.. diagnostics.Select(d => d.Id)];
	}

	internal static CSharpCompilation CreateCompilation(string method)
	{
		var source = $$"""
			using Wrap;
			using Wrap.Logging;

			namespace Test;

			public static partial class Failures
			{
				{{method}}
			}
			""";

		var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
			.Split(Path.PathSeparator)
			.Append(typeof(Failure).Assembly.Location)
			.Append(typeof(F).Assembly.Location)
			.Distinct()
			.Select(p => MetadataReference.CreateFromFile(p));

		return CSharpCompilation.Create(
			"Test",
			[CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)],
			references,
			new(OutputKind.DynamicallyLinkedLibrary)
		);
	}

	[Theory]
	[InlineData("""[Failure("User {UserId} was not found")] public static partial Failure F(int userId);""")]
	[InlineData("""[Failure("User {@user.Name} has {Count:N0} items", LogLevel.Error)] public static partial Failure F(object user, int count);""")]
	[InlineData("""[Failure("Values {1} and {0}")] public static partial Failure F(int a, int b);""")]
	[InlineData("""[Failure("Total {Total,8} for {Name,-8:X}")] public static partial Failure F(int total, string name);""")]
	[InlineData("""[Failure("Values {1,8} and {0}")] public static partial Failure F(int a, int b);""")]
	[InlineData("""[Failure("Values {0}, {1} and {0}")] public static partial Failure F(int a, int b);""")]
	[InlineData("""[Failure("{Value} must match [a-z]{{1,3}}")] public static partial Failure F(string value);""")]
	[InlineData("""[Failure("{Value} must match [a-z]{1,3}")] public static partial Failure F(string value);""")]
	[InlineData("""[Failure("{Value} must match [0-9]{4}")] public static partial Failure F(string value);""")]
	[InlineData("""[Failure("Unbalanced {{{A}}")] public static partial Failure F(int a);""")]
	[InlineData("""[Failure("{UserId} sent {Body: {Id}}")] public static partial Failure F(int userId, int id);""")]
	[InlineData("""[Failure("Literal {{braces}} only")] public static partial Failure F();""")]
	[InlineData("""[Failure("From exception.")] public static partial Failure F(System.Exception ex);""")]
	[InlineData("""[Failure("From exception.")] public static partial Failure F(System.InvalidOperationException ex);""")]
	[InlineData("""[Failure("From exception.")] public static partial Failure F(System.Exception? ex);""")]
	[InlineData("""[Failure("Read {Path}.")] public static partial Failure F(System.Exception ex, string path);""")]
	[InlineData("""[Failure("Read {Path}.")] public static partial Failure F(string path, System.Exception ex);""")]
	[InlineData("""[Failure("Not found", Kind = nameof(FailureKind.NotFound))] public static partial Failure F();""")]
	[InlineData("""[Failure("Not found", Kind = null)] public static partial Failure F();""")]
	public void Valid_Method__Reports_Nothing(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Empty(result);
	}

	[Theory]
	[InlineData("""[Failure("Not static")] public partial Failure F();""")]
	[InlineData("""[Failure("Not partial")] public static Failure F() => default;""")]
	[InlineData("""[Failure("Wrong return type")] public static partial string F();""")]
	public void Invalid_Method__Reports_WRAP001(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Equal(["WRAP001"], result);
	}

	[Theory]
	[InlineData("""[Failure("Value {Value}")] public static partial Failure F<T>(T value);""")]
	[InlineData("""[Failure("Items {Items}")] public static partial Failure F(params object[] items);""")]
	[InlineData("""[Failure("Value {Value}")] public static partial Failure F(in int value);""")]
	[InlineData("""[Failure("Value {Value}")] public static partial Failure F(ref int value);""")]
	[InlineData("""[Failure("Value {Value}")] public static partial Failure F(out int value);""")]
	[InlineData("""[Failure("Value {Value}")] public static partial Failure F(ref readonly int value);""")]
	[InlineData("""[Failure("Value {Value}")] public static partial Failure F(this int value);""")]
	public void Unsupported_Method__Reports_WRAP005(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Equal(["WRAP005"], result);
	}

	[Theory]
	[InlineData("""file static partial class Local { [Failure("Local")] public static partial Failure F(); }""")]
	[InlineData("""file static partial class Local { public static partial class Inner { [Failure("Inner")] public static partial Failure F(); } }""")]
	public void In_File_Local_Type__Reports_WRAP005(string type)
	{
		// Arrange
		var compilation = CreateCompilation(string.Empty)
			.AddSyntaxTrees(CSharpSyntaxTree.ParseText($"using Wrap; namespace Test; {type}", cancellationToken: TestContext.Current.CancellationToken));

		// Act
		_ = CSharpGeneratorDriver.Create(new FailureGenerator())
			.RunGeneratorsAndUpdateCompilation(compilation, out _, out var diagnostics, TestContext.Current.CancellationToken);

		// Assert
		Assert.Equal(["WRAP005"], diagnostics.Select(d => d.Id));
	}

	[Theory]
	[InlineData("""[Failure("Two exceptions")] public static partial Failure F(System.Exception first, System.Exception second);""")]
	[InlineData("""[Failure("Two exceptions {Path}")] public static partial Failure F(System.Exception first, string path, System.ArgumentException second);""")]
	public void Two_Exceptions__Reports_WRAP007(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Equal(["WRAP007"], result);
	}

	[Theory]
	[InlineData("""[Failure("")] public static partial Failure F();""")]
	[InlineData("""[Failure("  ")] public static partial Failure F();""")]
	public void Empty_Message__Reports_WRAP002(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Equal(["WRAP002"], result);
	}

	[Theory]
	[InlineData("""[Failure("Not found", Kind = "")] public static partial Failure F();""")]
	[InlineData("""[Failure("Not found", Kind = "  ")] public static partial Failure F();""")]
	public void Empty_Kind__Reports_WRAP006(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Equal(["WRAP006"], result);
	}

	[Theory]
	[InlineData("""[Failure("User {UserId} was not found")] public static partial Failure F();""")]
	[InlineData("""[Failure("User was not found")] public static partial Failure F(int userId);""")]
	[InlineData("""[Failure("User {UserId} {Extra}")] public static partial Failure F(int userId);""")]
	[InlineData("""[Failure("Value {1}")] public static partial Failure F(int a);""")]
	[InlineData("""[Failure("Value {1}")] public static partial Failure F(int a, int b);""")]
	[InlineData("""[Failure("Values {0} and {2}")] public static partial Failure F(int a, int b, int c);""")]
	[InlineData("""[Failure("Values {0} and {2}")] public static partial Failure F(int a, int b);""")]
	[InlineData("""[Failure("Value {0} is over {99999999999}")] public static partial Failure F(int a);""")]
	[InlineData("""[Failure("Escaped {{UserId}}")] public static partial Failure F(int userId);""")]
	[InlineData("""[Failure("Invalid {user-id}")] public static partial Failure F(int userId);""")]
	[InlineData("""[Failure("{A} then {0}")] public static partial Failure F(int a, int b);""")]
	[InlineData("""[Failure("Failed {Ex}")] public static partial Failure F(System.Exception ex);""")]
	public void Placeholder_Count_Mismatch__Reports_WRAP003(string method)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Contains("WRAP003", result);
	}

	[Theory]
	[InlineData("""[Failure("User {UsrId} was not found")] public static partial Failure F(int userId);""", 1)]
	[InlineData("""[Failure("{B} then {A}")] public static partial Failure F(int a, int b);""", 2)]
	public void Placeholder_Name_Mismatch__Reports_WRAP004(string method, int expected)
	{
		// Arrange

		// Act
		var result = GetDiagnosticIds(method);

		// Assert
		Assert.Equal(Enumerable.Repeat("WRAP004", expected), result);
	}
}
