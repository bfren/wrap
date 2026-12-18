// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Wrap.Mvc;

/// <summary>
/// Base class for MVC model binders that read a <typeparamref name="TValue"/> from the request and wrap it in a Wrap type.
/// </summary>
/// <typeparam name="TValue">Wrapped value type.</typeparam>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
public abstract partial class WrapModelBinder<TValue> : IWrapModelBinder<TValue>
{
	/// <summary>
	/// Whether <typeparamref name="TValue"/> is one of the primitive types <see cref="Parse"/> reads, so text it rejects
	/// is not read again as JSON, which would accept text such as <c>"1e10"</c> for a <see langword="decimal"/>.
	/// </summary>
	private static readonly bool IsParsedType =
		default(TValue) is bool or char or Guid or DateOnly or DateTime or DateTimeOffset or TimeOnly
			or decimal or double or float or Half
			or byte or short or int or long or Int128 or nint or ushort or uint or ulong or UInt128 or nuint;

	/// <summary>
	/// The enum type when <typeparamref name="TValue"/> is an enum or a nullable enum, otherwise <see langword="null"/>.
	/// </summary>
	private static readonly Type? EnumType =
		(Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue)) switch
		{
			{ } t when t.IsEnum =>
				t,

			_ =>
				null
		};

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
	/// <c>[ApiController]</c> returns 400 Bad Request. If the value is missing, nothing is set, as in MVC's own binders,
	/// so a property keeps its initial value.
	/// </remarks>
	/// <param name="bindingContext">Model binding context, updated with the model state value, binding result and any error, unless the value is missing.</param>
	/// <returns>A completed task: binding does no asynchronous work.</returns>
	public virtual Task BindModelAsync(ModelBindingContext bindingContext)
	{
		var (valueResult, bindingResult) = GetValue(bindingContext.ValueProvider, bindingContext.ModelName);

		// MVC never validates an entry for a missing value, so adding one would make ModelState invalid
		if (valueResult == ValueProviderResult.None)
		{
			return Task.CompletedTask;
		}

		bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
		bindingContext.Result = bindingResult;

		if (!bindingResult.IsModelSet)
		{
			_ = bindingContext.ModelState.TryAddModelError(
				bindingContext.ModelName,
				$"The value '{valueResult.FirstValue}' is not valid."
			);
		}

		return Task.CompletedTask;
	}

	/// <summary>
	/// Read, parse and wrap the value named <paramref name="model"/> from <paramref name="provider"/>.
	/// </summary>
	/// <remarks>
	/// Supported primitive types are parsed as the <c>M.Parse</c> functions parse them, using
	/// <see cref="F.DisplayCulture"/> for a form value and <see cref="CultureInfo.InvariantCulture"/> for a route or
	/// query value, or for a form value MVC marked as invariant, as <c>&lt;input asp-for&gt;</c> does for number and date
	/// inputs. An enum must be a member name (ignoring case) or a member's number, as in <c>M.ParseEnum</c>. A
	/// <see cref="Maybe{T}"/> of a monad other than a typed ID is read as the monad is. Any other type is read from the
	/// value as a JSON string, so its converter must accept one.
	/// </remarks>
	/// <param name="provider">Value provider to read from.</param>
	/// <param name="model">Model name.</param>
	/// <returns>
	/// The raw value provider result and a successful binding result holding the wrapped value;
	/// <see cref="ValueProviderResult.None"/> and a failed binding result if the value is missing; the result returned by
	/// <see cref="Nothing"/> if it is empty or white space; or the result returned by <see cref="Failed"/> if it cannot be
	/// parsed.
	/// </returns>
	public (ValueProviderResult valueResult, ModelBindingResult bindingResult) GetValue(
		IValueProvider provider,
		string model
	)
	{
		var result = provider.GetValue(model);
		if (result == ValueProviderResult.None)
		{
			return (ValueProviderResult.None, ModelBindingResult.Failed());
		}

		var value = result.FirstValue;
		if (string.IsNullOrWhiteSpace(value))
		{
			return Nothing();
		}

		try
		{
			return Read(value, GetCulture(provider, model, result)) switch
			{
				TValue x =>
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
	/// Read <paramref name="value"/> as a <typeparamref name="TValue"/>: with <see cref="Parse"/> if it is a supported
	/// primitive type or an enum, otherwise as a JSON string.
	/// </summary>
	/// <param name="value">Text to read.</param>
	/// <param name="culture">Culture to parse numbers, dates and times with. JSON ignores it.</param>
	/// <returns>The value, boxed, or <see langword="null"/> if it cannot be parsed or its JSON converter returns <see langword="null"/>.</returns>
	/// <exception cref="JsonException">The JSON converter for <typeparamref name="TValue"/> cannot read the text.</exception>
	internal virtual object? Read(string value, CultureInfo culture) =>
		Parse(value, culture) switch
		{
			TValue x =>
				x,

			// serialise the raw text so quotes and backslashes are escaped, not interpreted
			// enums skip this, as JsonStringEnumConverter accepts any number and ORs a list of names
			_ when EnumType is null && !IsParsedType =>
				JsonSerializer.Deserialize<TValue>(JsonSerializer.Serialize(value), WrapModelBinderHelpers.Options),

			_ =>
				null
		};

	/// <summary>
	/// Choose the culture to read <paramref name="result"/> with: <see cref="CultureInfo.InvariantCulture"/> if ASP.NET
	/// Core gave it that culture, as it does for route and query values, otherwise <see cref="F.DisplayCulture"/>, as for
	/// form values (#232).
	/// </summary>
	/// <remarks>
	/// With <c>InvariantGlobalization</c> every form value has the invariant culture too, so the form is checked as well
	/// (#305).
	/// </remarks>
	/// <param name="provider">Value provider <paramref name="result"/> came from.</param>
	/// <param name="model">Model name.</param>
	/// <param name="result">The value provider result.</param>
	/// <returns>The culture to parse the value with.</returns>
	internal static CultureInfo GetCulture(IValueProvider provider, string model, ValueProviderResult result) =>
		// compared by reference, as ASP.NET Core passes CultureInfo.InvariantCulture itself
		result.Culture == CultureInfo.InvariantCulture && !IsTypedInForm(provider, model, result)
			? CultureInfo.InvariantCulture
			: F.DisplayCulture;

	/// <summary>
	/// Check whether <paramref name="result"/> came from the form, and MVC did not mark it as invariant.
	/// </summary>
	/// <param name="provider">Value provider to read from.</param>
	/// <param name="model">Model name.</param>
	/// <param name="result">The value provider result.</param>
	/// <returns><see langword="true"/> if the value is form text to read with <see cref="F.DisplayCulture"/>; <see langword="false"/> if it is not from the form, or MVC wrote it with the invariant culture.</returns>
	private static bool IsTypedInForm(IValueProvider provider, string model, ValueProviderResult result) =>
		provider is IBindingSourceValueProvider p
			&& p.Filter(BindingSource.Form) is { } form
			// the name is not enough: the query can hold a value with the same name, and MVC may have picked that one
			&& form.GetValue(model) is var field
			&& field.Culture == result.Culture
			&& field.Values.Contains(result.FirstValue)
			&& !form.GetValue(C.InvariantField).Values.Contains(model, StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// Return the result used when a value is present but cannot be parsed: binding fails.
	/// </summary>
	/// <param name="result">The value provider result holding the value that cannot be parsed.</param>
	/// <returns><paramref name="result"/> and a failed binding result.</returns>
	internal virtual (ValueProviderResult valueResult, ModelBindingResult bindingResult) Failed(ValueProviderResult result) =>
		(result, ModelBindingResult.Failed());

	/// <summary>
	/// Return the result used when a value is present but is empty or white space.
	/// </summary>
	/// <returns>A value provider result holding an empty string, and a failed binding result.</returns>
	internal virtual (ValueProviderResult valueResult, ModelBindingResult bindingResult) Nothing() =>
		// not ValueProviderResult.None, which means missing, so BindModelAsync would add no error
		(new(string.Empty), ModelBindingResult.Failed());
}
