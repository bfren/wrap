// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Wrap;

public sealed partial class FailureGenerator
{
	private static MethodModel? GetMethod(GeneratorAttributeSyntaxContext ctx)
	{
		if (ctx.TargetSymbol is not IMethodSymbol method)
		{
			return null;
		}

		// Get key values from attribute
		var attr = ctx.Attributes[0];
		var message = GetMessage(attr);
		var logLevel = GetLogLevel(attr);
		// Null when not set, so the kind stays Unspecified
		var failureKind = attr.NamedArguments.FirstOrDefault(a => a.Key == "Kind").Value.Value as string;

		// Check the method and message, and stop if the method cannot be implemented
		var location = attr.ApplicationSyntaxReference?.GetSyntax().GetLocation() ?? method.Locations.FirstOrDefault();
		var diagnostics = FailureDiagnostics.Check(method, message, failureKind, location, out var canGenerate);
		if (!canGenerate)
		{
			return new MethodModel
			{
				Diagnostics = diagnostics
			};
		}

		// Create model
		return new MethodModel
		{
			Namespace = GetNamespace(method.ContainingType.ContainingNamespace),
			ClassName = method.ContainingType.Name,
			ContainingTypes = GetContainingTypes(method.ContainingType),
			Accessibility = SyntaxFacts.GetText(method.DeclaredAccessibility),
			HintName = GetHintName(method),
			MethodName = method.Name,
			Message = message,
			LogLevel = logLevel,
			Kind = failureKind,
			Parameters = method.Parameters.Select(ParameterModel.Create).ToArray(),
			ReturnType = method.ReturnType.ToDisplayString(MethodModel.TypeFormat),
			Diagnostics = diagnostics,
			CanGenerate = true
		};
	}

	private static string GetMessage(AttributeData attr) =>
		attr.ConstructorArguments[0].Value switch
		{
			string x =>
				x,

			_ =>
				string.Empty
		};

	// Null when not set, so R.Fail's default level applies
	private static int? GetLogLevel(AttributeData attr) =>
		(attr.ConstructorArguments.Length > 1) switch
		{
			true when attr.ConstructorArguments[1].Value is int x =>
				x,

			_ =>
				null
		};

	// Empty for the global namespace, which ToDisplayString() calls "<global namespace>"
	private static string GetNamespace(INamespaceSymbol ns) =>
		ns switch
		{
			{ IsGlobalNamespace: true } =>
				string.Empty,

			_ =>
				ns.ToDisplayString()
		};

	// The documentation ID includes the parameter types, so overloads get different files
	private static string GetHintName(IMethodSymbol method) =>
		new string([.. (method.GetDocumentationCommentId() ?? $"M:{method.Name}").Skip(2).Select(c => char.IsLetterOrDigit(c) || c == '.' ? c : '_')]) + ".g.cs";
}
