// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.CodeAnalysis;

namespace Wrap;

/// <summary>
/// Compile-time checks for methods marked with [Failure].
/// </summary>
internal static partial class FailureDiagnostics
{
	private const string Category =
		"Wrap.Failure";

	/// <summary>
	/// The method is not <c>static partial</c> or does not return Wrap.Failure.
	/// </summary>
	internal static readonly DiagnosticDescriptor InvalidMethod =
		new(
			"WRAP001",
			"Invalid Failure method",
			"Method '{0}' must be static partial and return Wrap.Failure to use [Failure]",
			Category,
			DiagnosticSeverity.Error,
			isEnabledByDefault: true
		);

	/// <summary>
	/// The message is empty.
	/// </summary>
	internal static readonly DiagnosticDescriptor EmptyMessage =
		new(
			"WRAP002",
			"Empty Failure message",
			"The [Failure] message for '{0}' must not be empty",
			Category,
			DiagnosticSeverity.Error,
			isEnabledByDefault: true
		);

	/// <summary>
	/// A parameter has no placeholder, or a placeholder has no parameter.
	/// </summary>
	internal static readonly DiagnosticDescriptor PlaceholderCount =
		new(
			"WRAP003",
			"Placeholders do not match parameters",
			"The [Failure] message for '{0}' has {1} placeholder(s) for {2} parameter(s): each needs one, and numbers start at 0",
			Category,
			DiagnosticSeverity.Error,
			isEnabledByDefault: true
		);

	/// <summary>
	/// A named placeholder does not match the parameter at the same position.
	/// </summary>
	internal static readonly DiagnosticDescriptor PlaceholderName =
		new(
			"WRAP004",
			"Placeholder does not match parameter",
			"Placeholder '{{{0}}}' will be filled from parameter '{1}', because placeholders are filled in parameter order",
			Category,
			DiagnosticSeverity.Warning,
			isEnabledByDefault: true
		);

	/// <summary>
	/// The method uses a feature the generator cannot implement.
	/// </summary>
	internal static readonly DiagnosticDescriptor UnsupportedMethod =
		new(
			"WRAP005",
			"Unsupported Failure method",
			"Method '{0}' cannot use [Failure] because it has {1}",
			Category,
			DiagnosticSeverity.Error,
			isEnabledByDefault: true
		);

	/// <summary>
	/// The kind is set but empty.
	/// </summary>
	internal static readonly DiagnosticDescriptor EmptyKind =
		new(
			"WRAP006",
			"Empty Failure kind",
			"The [Failure] kind for '{0}' must not be empty - leave it out to use FailureKind.Unspecified",
			Category,
			DiagnosticSeverity.Error,
			isEnabledByDefault: true
		);

	/// <summary>
	/// The method has more than one exception parameter, but a Failure holds only one exception.
	/// </summary>
	internal static readonly DiagnosticDescriptor MultipleExceptions =
		new(
			"WRAP007",
			"Multiple Failure exceptions",
			"Method '{0}' has more than one Exception parameter; a Failure holds one exception",
			Category,
			DiagnosticSeverity.Error,
			isEnabledByDefault: true
		);
}
