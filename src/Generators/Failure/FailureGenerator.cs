// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Wrap;

/// <summary>
/// Source generator for Failure objects.
/// </summary>
[Generator]
public sealed partial class FailureGenerator : IIncrementalGenerator
{
	/// <inheritdoc/>
	public void Initialize(IncrementalGeneratorInitializationContext context)
	{
		// Filter to methods decorated with [Failure]
		var methods = context.SyntaxProvider
			.ForAttributeWithMetadataName(
				"Wrap.FailureAttribute",
				predicate: static (node, _) => node is MethodDeclarationSyntax,
				transform: static (ctx, _) => GetMethod(ctx))
			.Where(static m => m is not null);

		context.RegisterSourceOutput(methods, Execute);
	}
}
