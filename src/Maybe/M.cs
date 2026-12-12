// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap;

/// <summary>
/// Pure functions for interacting with <see cref="Maybe{T}"/> types.
/// </summary>
public static partial class M
{
	/// <summary>
	/// Number styles used to parse floating-point numbers in the MVC model binders.
	/// </summary>
	internal const NumberStyles FloatNumberStyles =
		NumberStyles.Float | NumberStyles.AllowThousands;

	/// <summary>
	/// Number styles used to parse integers in the MVC model binders.
	/// </summary>
	internal const NumberStyles IntegerNumberStyles =
		NumberStyles.Integer;
}
