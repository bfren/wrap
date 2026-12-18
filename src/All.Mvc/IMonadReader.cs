// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;

namespace Wrap.Mvc;

/// <summary>
/// Reads a monad from text, so <see cref="MaybeModelBinder{T}"/> can use a <see cref="MonadModelBinder{TMonad, TValue}"/>
/// without knowing its type arguments.
/// </summary>
internal interface IMonadReader
{
	/// <summary>
	/// Read <paramref name="value"/> and wrap it in the monad.
	/// </summary>
	/// <param name="value">Text to read.</param>
	/// <param name="culture">Culture to parse numbers, dates and times with.</param>
	/// <returns>The monad, boxed, or <see langword="null"/> if <paramref name="value"/> cannot be parsed.</returns>
	object? ReadMonad(string value, CultureInfo culture);
}
