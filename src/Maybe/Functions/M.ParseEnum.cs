// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap;

public static partial class M
{
	/// <summary>
	/// Attempt to parse <paramref name="input"/> as a member of <typeparamref name="T"/>.
	/// </summary>
	/// <remarks>
	/// Accepts a member name, which is case-sensitive, or a number, and ignores white space around it.
	/// Unlike <see cref="Enum.TryParse{TEnum}(string?, out TEnum)"/>, a number that is not a member gives <see cref="Wrap.None"/>.
	/// A comma-separated list such as <c>"Read, Write"</c> is accepted only for a <see cref="FlagsAttribute"/> enum, and only
	/// if the combined value is itself a member. On any other enum it gives <see cref="Wrap.None"/>, even when the values
	/// combine to a member, as <c>"Monday, Tuesday"</c> would to <see cref="DayOfWeek.Wednesday"/>.
	/// </remarks>
	/// <typeparam name="T">Enum type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <returns>The parsed value if it is a member of <typeparamref name="T"/>, otherwise <see cref="Wrap.None"/>.</returns>
	public static Maybe<T> ParseEnum<T>(string? input)
		where T : struct, Enum =>
		ParseEnum<T>(input.AsSpan());

	/// <inheritdoc cref="ParseEnum{T}(string?)"/>
	public static Maybe<T> ParseEnum<T>(ReadOnlySpan<char> input)
		where T : struct, Enum
	{
		// Enum.TryParse ORs a list together, which on a plain enum can land on another member
		if (input.Contains(',') && !typeof(T).IsDefined(typeof(FlagsAttribute), false))
		{
			return None;
		}

		// parse value and ensure it is a defined member of the enum
		return Enum.TryParse<T>(input, out var result) && Enum.IsDefined(result)
			? result
			: None;
	}
}
