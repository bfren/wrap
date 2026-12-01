// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap;

/// <summary>
/// Internal constants used throughout the Wrap library for error messages and validation.
/// </summary>
internal static class C
{
	internal const string NoneFailureMessage = "Maybe<{Type}> was 'None'.";

	internal const string NullValueFailureMessage = "Null value of type '{Type}'.";

	internal const string TestFalseMessage = "Test returned false.";

	/// <summary>
	/// Contains the messages for trimming and native AOT warnings.
	/// </summary>
	internal static class Aot
	{
		internal const string Json =
			"Wrap's JSON converter factories use reflection, so they don't support trimming or native AOT. Maybe<T> needs no registration, and a monad type can be marked with [JsonConverter(typeof(MonadJsonConverter<TMonad, TValue>))].";
	}

	/// <summary>
	/// Contains error messages for single element retrieval operations.
	/// </summary>
	internal static class GetSingle
	{
		internal const string EmptyList =
			"Cannot get single value from an empty list.";

		internal const string MultipleValues =
			"Cannot get single value from a list with multiple values.";

		internal const string IncorrectType =
			"Cannot get single value of type '{ValueType}' from a list type '{ListType}'.";
	}
}
