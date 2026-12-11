// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Wrap;

public sealed partial class FailureGenerator
{
	// Walk up the ContainingType chain, collecting outermost → innermost
	private static ContainingType[] GetContainingTypes(INamedTypeSymbol? type)
	{
		var containingTypes = new Stack<ContainingType>();
		while (type is not null)
		{
			containingTypes.Push(new(GetTypeName(type), GetTypeKind(type)));
			type = type.ContainingType; // null when we reach the namespace
		}

		return containingTypes.ToArray();
	}

	private static string GetTypeKind(INamedTypeSymbol type)
	{
		// Record and union types are not exposed as TypeKind
		var declarations = type.DeclaringSyntaxReferences
			.Select(r => r.GetSyntax())
			.OfType<TypeDeclarationSyntax>()
			.ToArray();
		var isRecord = declarations.Any(s => s.IsKind(SyntaxKind.RecordDeclaration) || s.IsKind(SyntaxKind.RecordStructDeclaration));
		var isUnion = declarations.Any(s => s.IsKind(SyntaxKind.UnionDeclaration));

		return (type.TypeKind, isRecord) switch
		{
			_ when isUnion =>
				"union",

			(TypeKind.Struct, true) =>
				"record struct",

			(TypeKind.Struct, false) =>
				"struct",

			(_, true) =>
				"record",

			(TypeKind.Interface, _) =>
				"interface",

			_ =>
				"class"
		};
	}

	// Keep the type parameters, otherwise 'partial class Box' declares a new type instead of extending Box<T>
	private static string GetTypeName(INamedTypeSymbol type) =>
		type.TypeParameters.Length switch
		{
			0 =>
				type.Name,

			_ =>
				$"{type.Name}<{string.Join(", ", type.TypeParameters.Select(t => t.Name))}>"
		};
}
