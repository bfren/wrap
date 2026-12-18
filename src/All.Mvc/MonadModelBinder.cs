// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Wrap.Mvc;

/// <summary>
/// MVC model binder for single-case monads such as strongly typed IDs (<see cref="IMonad{TMonad, TValue}"/>).
/// </summary>
/// <typeparam name="TMonad">Monad type.</typeparam>
/// <typeparam name="TValue">Value type.</typeparam>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
public sealed class MonadModelBinder<TMonad, TValue> : WrapModelBinder<TValue>
	where TMonad : IMonad<TMonad, TValue>, new()
{
	/// <summary>
	/// Return the result used when a value is present but is empty or white space: binding succeeds with
	/// <see langword="null"/>, as for <c>string</c> and <c>int?</c>.
	/// </summary>
	/// <remarks>
	/// MVC then adds its own required error if the parameter or property does not allow <see langword="null"/>.
	/// </remarks>
	/// <returns>A value provider result holding an empty string, and a successful binding result holding <see langword="null"/>.</returns>
	internal override (ValueProviderResult valueResult, ModelBindingResult bindingResult) Nothing() =>
		// not a failed result, as MVC stops reading a list at the first item that isn't set
		(
			new(string.Empty),
			ModelBindingResult.Success(default(TMonad))
		);

	/// <summary>
	/// Wrap a parsed value in a new <typeparamref name="TMonad"/>.
	/// </summary>
	/// <param name="value">Value to wrap.</param>
	/// <returns>A new <typeparamref name="TMonad"/> holding <paramref name="value"/>.</returns>
	/// <exception cref="Exceptions.NullMonadValueException"><paramref name="value"/> is <see langword="null"/> and <typeparamref name="TValue"/> is not a nullable value type.</exception>
	public override object Wrap(TValue value) =>
		F.Wrap<TMonad, TValue>(value);
}
