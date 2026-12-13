// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Get the implementation and value types if <paramref name="type"/> implements <paramref name="genericType"/> once.
	/// </summary>
	/// <param name="type">Type to check.</param>
	/// <param name="genericType">Generic interface type definition with two type arguments, for example <see cref="IMonad{TMonad, TValue}"/>.</param>
	/// <returns>
	/// The monad implementation and value types, or two <see langword="null"/> values if <paramref name="type"/>
	/// does not implement <paramref name="genericType"/> or implements it more than once.
	/// </returns>
	internal static (Type? monadType, Type? valueType) GetMonadTypes([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type, Type genericType) =>
		GetGenericTypeArguments(type, genericType) switch
		{
			[var monadType, var valueType] =>
				(monadType, valueType),

			// no arguments: type doesn't implement genericType; more than two: it implements it more than once, which is not supported
			_ =>
				(null, null)
		};
}
