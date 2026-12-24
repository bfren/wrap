// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Wrap;

internal static partial class FailureDiagnostics
{
	/// <summary>
	/// Check a [Failure] method and its message.
	/// </summary>
	/// <param name="method">Method symbol.</param>
	/// <param name="message">Failure message.</param>
	/// <param name="kind">Failure kind name, or <see langword="null"/> if not set.</param>
	/// <param name="location">Location of the attribute, used for message diagnostics.</param>
	/// <param name="canGenerate">False if the method cannot be implemented, so no source should be generated.</param>
	/// <returns>Diagnostics to report (empty if there are no problems).</returns>
	internal static Diagnostic[] Check(IMethodSymbol method, string message, string? kind, Location? location, out bool canGenerate)
	{
		// Generated code would not compile, so report and stop
		if (!method.IsStatic || !method.IsPartialDefinition || method.ReturnType.ToDisplayString() != "Wrap.Failure")
		{
			canGenerate = false;
			return [Diagnostic.Create(InvalidMethod, method.Locations.FirstOrDefault(), method.Name)];
		}

		// Generic methods would need every constraint copied exactly, the generated half of an extension method would need
		// this as well, and params would spread into the Failure args
		var unsupported = method switch
		{
			{ IsGenericMethod: true } =>
				"type parameters",

			{ IsExtensionMethod: true } =>
				"a this parameter",

			_ when method.Parameters.Any(p => p.IsParams) =>
				"a params parameter",

			_ when method.Parameters.Any(p => p.RefKind != RefKind.None) =>
				"a ref, out or in parameter",

			// The generated file cannot reopen a type that only its own file can see
			_ when IsInFileLocalType(method.ContainingType) =>
				"a file-local containing type",

			_ =>
				null
		};

		if (unsupported is not null)
		{
			canGenerate = false;
			return [Diagnostic.Create(UnsupportedMethod, method.Locations.FirstOrDefault(), method.Name, unsupported)];
		}

		// A Failure holds one exception, so a second one would have nowhere to go
		var exceptions = method.Parameters.Count(p => ParameterModel.IsExceptionType(p.Type));
		if (exceptions > 1)
		{
			canGenerate = false;
			return [Diagnostic.Create(MultipleExceptions, method.Locations.FirstOrDefault(), method.Name)];
		}

		canGenerate = true;
		if (string.IsNullOrWhiteSpace(message))
		{
			return [Diagnostic.Create(EmptyMessage, location, method.Name)];
		}

		// Exception parameters are not placeholder values, so only the others are checked against the message
		var parameters = method.Parameters.Where(p => !ParameterModel.IsExceptionType(p.Type)).ToArray();

		var diagnostics = new List<Diagnostic>();
		if (kind is not null && string.IsNullOrWhiteSpace(kind))
		{
			diagnostics.Add(Diagnostic.Create(EmptyKind, location, method.Name));
		}

		// F.Format fills numbered placeholders by index and named ones in order, and a message has only one of the two
		var placeholders = TemplateReader.Read(message).Where(p => p.Kind is not TemplatePartKind.Text).ToArray();
		var indexes = placeholders.Select(p => p.Index).Distinct().ToArray();
		var (used, needed) = (indexes.Length, parameters.Length);

		// Each parameter needs a placeholder, so a gap such as '{0} and {2}' is a mistake: a value would never be seen
		if (used != needed || indexes.Any(i => i >= needed))
		{
			diagnostics.Add(Diagnostic.Create(PlaceholderCount, location, method.Name, used, needed));
		}

		// Names are only labels to F.Format, so a mismatch means the values will be in the wrong place
		var named = placeholders.Where(p => p.Kind is TemplatePartKind.Named && p.Index < parameters.Length);
		foreach (var placeholder in named)
		{
			var name = placeholder.GetName(message).TrimStart('@').ToString();
			var parameter = parameters[placeholder.Index].Name;
			if (!string.Equals(name.Split('.', '[')[0], parameter, StringComparison.OrdinalIgnoreCase))
			{
				diagnostics.Add(Diagnostic.Create(PlaceholderName, location, name, parameter));
			}
		}

		return [.. diagnostics];
	}

	/// <summary>
	/// Check whether a type, or any type it is nested in, is declared <c>file</c>.
	/// </summary>
	/// <param name="type">Containing type, or <see langword="null"/> once the namespace is reached.</param>
	/// <returns><see langword="true"/> if <paramref name="type"/> or one of its containing types is file-local.</returns>
	private static bool IsInFileLocalType(INamedTypeSymbol? type) =>
		type is not null && (type.IsFileLocal || IsInFileLocalType(type.ContainingType));
}
