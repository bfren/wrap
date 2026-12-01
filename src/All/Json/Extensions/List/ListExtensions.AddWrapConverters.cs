// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Wrap.Json;

public static partial class ListExtensions
{
	/// <summary>
	/// Add <see cref="FailureKindJsonConverter"/> and <see cref="MonadJsonConverterFactory"/> to the list of JSON converters.
	/// </summary>
	/// <remarks>
	/// <see cref="Maybe{T}"/> needs no registration: it is marked with <see cref="MaybeJsonConverter{T}"/>. For trimming
	/// or native AOT, skip this method and mark each <see cref="IMonad{TMonad, TValue}"/> type with
	/// <c>[JsonConverter(typeof(MonadJsonConverter&lt;TMonad, TValue&gt;))]</c> instead.
	/// </remarks>
	/// <param name="this">JSON converters, usually <c>JsonSerializerOptions.Converters</c>.</param>
	[RequiresUnreferencedCode(C.Aot.Json)]
	[RequiresDynamicCode(C.Aot.Json)]
	public static void AddWrapConverters(this IList<JsonConverter> @this)
	{
		@this.Add(new FailureKindJsonConverter());
		@this.Add(new MonadJsonConverterFactory());
	}
}
