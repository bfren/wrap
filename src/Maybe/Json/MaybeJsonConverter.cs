// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Wrap.Exceptions;

namespace Wrap.Json;

/// <summary>
/// Convert <see cref="Maybe{T}"/> values to and from JSON: <see cref="Some{T}"/> as its value, <see cref="None"/> as JSON <c>null</c>.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="JsonIgnoreCondition.WhenWritingNull"/> does not skip a <see cref="None"/> property, because
/// <see cref="Maybe{T}"/> is a struct and is never <see langword="null"/> itself. Use
/// <see cref="JsonIgnoreCondition.WhenWritingDefault"/> instead: <c>default(Maybe&lt;T&gt;)</c> is <see cref="None"/>,
/// so it skips <see cref="None"/> and still writes <c>Some(0)</c>. Set it on the property with
/// <c>[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]</c>, or as the default option, which also skips
/// other default values such as <c>0</c> and <see langword="false"/>.
/// </para>
/// <para>
/// <see cref="Maybe{T}"/> is marked with this converter, so it is used without being registered. It reads and writes
/// <typeparamref name="T"/> through <see cref="JsonSerializerOptions.GetTypeInfo{T}"/>, so with source generation
/// <typeparamref name="T"/> must be in your <see cref="JsonSerializerContext"/>, and it supports trimming and native AOT.
/// </para>
/// </remarks>
/// <typeparam name="T">Some value type.</typeparam>
public sealed class MaybeJsonConverter<T> : JsonConverter<Maybe<T>>
{
	/// <summary>
	/// Gets <see langword="true"/>, so JSON <c>null</c> is passed to <see cref="Read"/> and becomes <see cref="None"/>.
	/// </summary>
	public override bool HandleNull =>
		true;

	/// <summary>
	/// Read a JSON value as a <see cref="Maybe{T}"/>.
	/// </summary>
	/// <param name="reader">JSON reader.</param>
	/// <param name="typeToConvert">Type to convert (<see cref="Maybe{T}"/>).</param>
	/// <param name="options">Serialiser options.</param>
	/// <returns><see cref="None"/> for JSON <c>null</c>, otherwise <see cref="Some{T}"/> holding the value read.</returns>
	/// <exception cref="JsonException">The JSON is not a valid <typeparamref name="T"/>. The serialiser's original error is the inner exception.</exception>
	/// <exception cref="NullMaybeValueException">The input has no JSON tokens, or the value reads as <see langword="null"/>.</exception>
	public override Maybe<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		// JSON null is None
		if (reader.TokenType == JsonTokenType.Null)
		{
			return M.None;
		}

		try
		{
			return JsonSerializer.Deserialize(ref reader, options.GetTypeInfo<T>()) switch
			{
				T x =>
					x,

				_ =>
					throw new NullMaybeValueException()
			};
		}
		catch (Exception e)
		{
			// Empty input has no exception type of its own, so match the serialiser's message: it means no value, not
			// invalid JSON. Checking for JsonTokenType.None first wouldn't work, because a reader passed in directly
			// starts there even when it holds valid JSON (#121)
			if (e.Message.StartsWith("The input does not contain any JSON tokens.", StringComparison.OrdinalIgnoreCase))
			{
				throw new NullMaybeValueException();
			}

			// The nested read gives the error the path $, which the outer read would keep: with no path or message, it adds the real path to its own message
			if (e is JsonException)
			{
				throw new JsonException(null, e);
			}

			// Throw original exception
			throw;
		}
	}

	/// <summary>
	/// Write the value of a <see cref="Some{T}"/>, or JSON <c>null</c> for <see cref="None"/> (so it reads back as <see cref="None"/>).
	/// </summary>
	/// <param name="writer">JSON writer.</param>
	/// <param name="value">Maybe object to write.</param>
	/// <param name="options">Serialiser options.</param>
	public override void Write(Utf8JsonWriter writer, Maybe<T> value, JsonSerializerOptions options)
	{
		switch (value)
		{
			case Some<T>(var x):
				JsonSerializer.Serialize(writer, x, options.GetTypeInfo<T>());
				break;

			case None:
				writer.WriteNullValue();
				break;

			// IDE0010 does not treat the union cases as complete, so it needs this arm
			default:
				break;
		}
	}
}
