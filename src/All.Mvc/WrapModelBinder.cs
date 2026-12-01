// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Wrap.Extensions;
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

/// <summary>
/// Base class for MVC model binders that read a <typeparamref name="TValue"/> from the request and wrap it in a Wrap type.
/// </summary>
/// <typeparam name="TValue">Wrapped value type.</typeparam>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
public abstract class WrapModelBinder<TValue> : IWrapModelBinder<TValue>
{
	private static object? FNone() =>
		null;

	private static object? FSome<TParse>(TParse value) =>
		value;

	/// <inheritdoc/>
	public abstract object Wrap(TValue value);

	/// <summary>
	/// Bind the model from the request, using <see cref="GetValue(IValueProvider, string)"/>.
	/// </summary>
	/// <remarks>
	/// If binding fails for a value that is present but cannot be parsed, a model state error is added, so
	/// <c>[ApiController]</c> returns 400 Bad Request.
	/// </remarks>
	/// <param name="bindingContext">Model binding context, updated with the model state value, binding result and any error.</param>
	/// <returns>A completed task: binding does no asynchronous work.</returns>
	public virtual Task BindModelAsync(ModelBindingContext bindingContext)
	{
		// Perform bind
		var (valueResult, bindingResult) = GetValue(bindingContext.ValueProvider, bindingContext.ModelName);

		// Set binding values
		bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
		bindingContext.Result = bindingResult;

		if (!bindingResult.IsModelSet && valueResult != ValueProviderResult.None)
		{
			_ = bindingContext.ModelState.TryAddModelError(
				bindingContext.ModelName,
				$"The value '{valueResult.FirstValue}' is not valid."
			);
		}

		// No async work to do
		return Task.CompletedTask;
	}

	/// <summary>
	/// Read, parse and wrap the value named <paramref name="model"/> from <paramref name="provider"/>.
	/// </summary>
	/// <remarks>
	/// Supported primitive types are parsed with the <c>M.Parse*</c> functions; any other type is read from the value
	/// as a JSON string, so its converter must accept one.
	/// </remarks>
	/// <param name="provider">Value provider to read from.</param>
	/// <param name="model">Model name.</param>
	/// <returns>
	/// The raw value provider result and a successful binding result holding the wrapped value; the result returned by
	/// <see cref="Nothing"/> if the value is missing or empty; or the result returned by <see cref="Failed"/> if it
	/// cannot be parsed.
	/// </returns>
	public (ValueProviderResult valueResult, ModelBindingResult bindingResult) GetValue(
		IValueProvider provider,
		string model
	)
	{
		// Get the value from the context
		var result = provider.GetValue(model);
		if (result == ValueProviderResult.None)
		{
			return Nothing();
		}

		// Ensure value is not null
		var value = result.FirstValue;
		if (string.IsNullOrWhiteSpace(value))
		{
			return Nothing();
		}

		try
		{
			// Attempt to parse value and wrap result
			return Parse(value) switch
			{
				TValue x =>
					(result, ModelBindingResult.Success(Wrap(x))),

				// serialise the raw text so quotes and backslashes are escaped, not interpreted
				_ when JsonSerializer.Deserialize<TValue>(JsonSerializer.Serialize(value), WrapModelBinderHelpers.Options) is TValue x =>
					(result, ModelBindingResult.Success(Wrap(x))),

				_ =>
					Failed(result)
			};
		}
		catch
		{
			return Failed(result);
		}
	}

	/// <summary>
	/// Parse <paramref name="value"/> as a <typeparamref name="TValue"/>, if it is a supported primitive type.
	/// </summary>
	/// <param name="value">String value.</param>
	/// <returns>The parsed value, boxed, or <see langword="null"/> if parsing fails or <typeparamref name="TValue"/> is not supported.</returns>
	internal object? Parse(string? value) =>
		default(TValue) switch
		{
			bool =>
				M.ParseBool(value).Match(FNone, FSome),

			byte =>
				M.ParseByte(value).Match(FNone, FSome),

			char =>
				M.ParseChar(value).Match(FNone, FSome),

			DateOnly =>
				M.ParseDateOnly(value).Match(FNone, FSome),

			DateTime =>
				M.ParseDateTime(value).Match(FNone, FSome),

			DateTimeOffset =>
				M.ParseDateTimeOffset(value).Match(FNone, FSome),

			decimal =>
				M.ParseDecimal(value).Match(FNone, FSome),

			double =>
				M.ParseDouble(value).Match(FNone, FSome),

			Guid =>
				M.ParseGuid(value).Match(FNone, FSome),

			short =>
				M.ParseInt16(value).Match(FNone, FSome),

			int =>
				M.ParseInt32(value).Match(FNone, FSome),

			long =>
				M.ParseInt64(value).Match(FNone, FSome),

			Int128 =>
				M.ParseInt128(value).Match(FNone, FSome),

			nint =>
				M.ParseIntPtr(value).Match(FNone, FSome),

			float =>
				M.ParseSingle(value).Match(FNone, FSome),

			TimeOnly =>
				M.ParseTimeOnly(value).Match(FNone, FSome),

			ushort =>
				M.ParseUInt16(value).Match(FNone, FSome),

			uint =>
				M.ParseUInt32(value).Match(FNone, FSome),

			ulong =>
				M.ParseUInt64(value).Match(FNone, FSome),

			UInt128 =>
				M.ParseUInt128(value).Match(FNone, FSome),

			nuint =>
				M.ParseUIntPtr(value).Match(FNone, FSome),

			// returned as it is, so it skips the JSON round trip in GetValue, which would give back the same text;
			// checked by type because default(string) is null, which a 'string' pattern never matches
			_ when typeof(TValue) == typeof(string) =>
				value,

			_ =>
				null
		};

	/// <summary>
	/// Return the result used when a value is present but cannot be parsed: binding fails.
	/// </summary>
	/// <param name="result">The value provider result holding the value that cannot be parsed.</param>
	/// <returns><paramref name="result"/> and a failed binding result.</returns>
	internal virtual (ValueProviderResult valueResult, ModelBindingResult bindingResult) Failed(ValueProviderResult result) =>
		(result, ModelBindingResult.Failed());

	/// <summary>
	/// Return the result used when there is no value.
	/// </summary>
	/// <returns><see cref="ValueProviderResult.None"/> and a failed binding result.</returns>
	internal virtual (ValueProviderResult valueResult, ModelBindingResult bindingResult) Nothing() =>
		(ValueProviderResult.None, ModelBindingResult.Failed());
}
