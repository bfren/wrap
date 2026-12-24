// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap;

/// <summary>
/// What a <see cref="TemplatePart"/> is.
/// </summary>
internal enum TemplatePartKind
{
	/// <summary>Text to write as it is.</summary>
	Text,

	/// <summary>A placeholder with a name, filled by position from an array or by property name from an object.</summary>
	Named,

	/// <summary>A placeholder with a number, filled by that index.</summary>
	Numbered
}
