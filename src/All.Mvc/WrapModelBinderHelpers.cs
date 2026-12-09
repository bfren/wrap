// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Wrap.Json;

namespace Wrap.Mvc;

/// <summary>
/// Helpers for <see cref="WrapModelBinder{TValue}"/>.
/// </summary>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
internal static class WrapModelBinderHelpers
{
	internal static JsonSerializerOptions Options { get; private set; }

	static WrapModelBinderHelpers()
	{
		Options = new() { NumberHandling = JsonNumberHandling.AllowReadingFromString };
		Options.Converters.Add(new MonadJsonConverterFactory());
		Options.Converters.Add(new JsonStringEnumConverter()); // enums by name or number, as MVC binds them
	}
}
