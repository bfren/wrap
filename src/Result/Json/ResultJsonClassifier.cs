// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wrap.Json;

/// <summary>
/// Tell System.Text.Json whether a JSON object is the <see cref="Ok{T}"/> or the <see cref="Failure"/> case of a <see cref="Result{T}"/>.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Result{T}"/> is marked with this classifier, so you don't need to register it. It is public so a
/// source-generated <see cref="JsonSerializerContext"/> can create it, and it supports trimming and native AOT.
/// </para>
/// <para>
/// It is only used for reading. An object with a <c>Value</c> property is an <see cref="Ok{T}"/>, and any other object is a
/// <see cref="Failure"/>, which has no property of that name.
/// </para>
/// </remarks>
// a classifier, not a JsonConverter: System.Text.Json still writes both cases, and its JSON schema still describes them (#342)
public sealed class ResultJsonClassifier : JsonTypeClassifierFactory
{
	/// <summary>
	/// Check whether the type being read is a <see cref="Result{T}"/>.
	/// </summary>
	/// <param name="context">The type being read, and its cases.</param>
	/// <returns><see langword="true"/> for any <see cref="Result{T}"/>, otherwise <see langword="false"/>.</returns>
	public override bool CanClassify(JsonTypeClassifierContext context) =>
		context.DeclaringType.IsGenericType && context.DeclaringType.GetGenericTypeDefinition() == typeof(Result<>);

	/// <summary>
	/// Create the function that chooses the case for each JSON value read.
	/// </summary>
	/// <remarks>
	/// The function looks for the name that <see cref="JsonSerializerOptions.PropertyNamingPolicy"/> gives <c>Value</c>, and
	/// ignores its case when <see cref="JsonSerializerOptions.PropertyNameCaseInsensitive"/> is <see langword="true"/>.
	/// </remarks>
	/// <param name="context">The type being read, and its cases.</param>
	/// <param name="options">Serialiser options.</param>
	/// <returns>
	/// A function that returns the type of the <see cref="Ok{T}"/> case for an object with a <c>Value</c> property,
	/// <see cref="Failure"/> for any other object, and <see langword="null"/> for JSON that isn't an object, which makes the
	/// serialiser throw a <see cref="JsonException"/>.
	/// </returns>
	public override JsonTypeClassifier CreateJsonClassifier(JsonTypeClassifierContext context, JsonSerializerOptions options)
	{
		var okType = context.UnionCases.Single(c => c.CaseType != typeof(Failure)).CaseType;
		var valueName = options.PropertyNamingPolicy?.ConvertName(nameof(Ok<>.Value)) ?? nameof(Ok<>.Value);
		var ignoreCase = options.PropertyNameCaseInsensitive;

		return (ref reader) =>
			reader.TokenType switch
			{
				JsonTokenType.StartObject =>
					HasProperty(ref reader, valueName, ignoreCase) ? okType : typeof(Failure),

				_ =>
					null
			};
	}

	/// <summary>
	/// Check whether the object <paramref name="reader"/> is at the start of has a property called <paramref name="name"/>.
	/// </summary>
	/// <param name="reader">JSON reader, at the start of an object.</param>
	/// <param name="name">Property name.</param>
	/// <param name="ignoreCase">Whether to ignore the case of <paramref name="name"/>.</param>
	/// <returns><see langword="true"/> if the object itself, not an object inside it, has the property.</returns>
	private static bool HasProperty(ref Utf8JsonReader reader, string name, bool ignoreCase)
	{
		while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
		{
			// ValueTextEquals doesn't allocate a string, so try it first
			if (reader.ValueTextEquals(name)
				|| (ignoreCase && string.Equals(reader.GetString(), name, StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}

			// not Skip, which throws when reading a stream that has more JSON to come. The serialiser has already buffered
			// the whole object, so this always succeeds
			_ = reader.TrySkip();
		}

		return false;
	}
}
