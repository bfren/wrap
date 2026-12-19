// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Wrap;

public static partial class F
{
	// reads the static type T, not the runtime type, so the trimmer keeps the properties without apps registering
	// their types (#121)
	private static class PropertyCache<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>
	{
		private static readonly ConcurrentDictionary<string, PropertyInfo?> Cache =
			new();

		// Matching the name here rather than with BindingFlags.IgnoreCase, which the trim analyzer can't follow
		// and which throws when two properties differ only by case, so an exact-case match wins
		internal static PropertyInfo? GetProperty(string name) =>
			Cache.GetOrAdd(name, static n =>
			{
				// Indexers and write-only properties have no value to read without arguments
				var properties = Array.FindAll(
					typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance),
					p => p.CanRead && p.GetIndexParameters().Length == 0
				);

				return Array.Find(properties, p => p.Name == n)
					?? Array.Find(properties, p => string.Equals(p.Name, n, StringComparison.OrdinalIgnoreCase));
			});
	}
}
