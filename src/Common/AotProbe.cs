// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap;

/// <summary>Temporary: proves the AOT smoke publish fails on a trim warning (#296).</summary>
public static class AotProbe
{
	/// <summary>Create an instance of <paramref name="type"/>.</summary>
	/// <param name="type">Type.</param>
	/// <returns>Instance.</returns>
	public static object? Create(Type type) =>
		Activator.CreateInstance(type);
}
