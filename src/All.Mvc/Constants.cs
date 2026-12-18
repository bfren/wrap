// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Mvc;

/// <summary>
/// Internal constants used by the MVC model binders.
/// </summary>
internal static class C
{
	/// <summary>
	/// Contains the messages for trimming and native AOT warnings.
	/// </summary>
	internal static class Aot
	{
		internal const string Mvc =
			"Wrap's MVC model binders use reflection and System.Text.Json without type information, so they don't support trimming or native AOT.";
	}

	/// <summary>
	/// Name of the hidden form field in which MVC names the inputs it wrote with the invariant culture, such as
	/// <c>type="number"</c>.
	/// </summary>
	internal const string InvariantField =
		"__Invariant";
}
