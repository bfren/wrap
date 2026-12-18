// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Wrap.Mvc;

/// <summary>
/// MVC model binder for <see cref="Maybe{T}"/>: an empty value binds as <see cref="None"/>, and a value that cannot be
/// parsed fails binding.
/// </summary>
/// <remarks>
/// A missing value is not bound, as for <c>int?</c>: an action parameter is <see cref="None"/>, and a property keeps its
/// initial value, which is <see cref="None"/> unless you set one.
/// </remarks>
/// <typeparam name="T">Some value type.</typeparam>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
public sealed class MaybeModelBinder<T> : WrapModelBinder<T>
{
	/// <summary>
	/// Return the result used when a value is present but is empty or white space: binding succeeds with <see cref="None"/>.
	/// </summary>
	/// <remarks>
	/// The attempted value is empty, so a form shown again from ModelState leaves the field blank, and sending it
	/// back blank binds as <see cref="None"/> again.
	/// </remarks>
	/// <returns>A value provider result holding an empty string, and a successful binding result holding <see cref="None"/>.</returns>
	internal override (ValueProviderResult valueResult, ModelBindingResult bindingResult) Nothing() =>
		(
			new(string.Empty),
			ModelBindingResult.Success(default(Maybe<T>)) // don't use 'M.None' here to avoid incorrect compiler warnings
		);

	/// <summary>
	/// Wrap a parsed value as a <see cref="Maybe{T}"/>.
	/// </summary>
	/// <param name="value">Value to wrap.</param>
	/// <returns>A boxed <see cref="Maybe{T}"/>: <see cref="Some{T}"/> holding <paramref name="value"/>, or <see cref="None"/> if it is <see langword="null"/>.</returns>
	public override object Wrap(T value) =>
		M.Wrap(value);
}
