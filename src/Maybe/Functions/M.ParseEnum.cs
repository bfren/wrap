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
	/// Unlike <see cref="Enum.TryParse{TEnum}(string?, out TEnum)"/>, a number that is not a member gives <see cref="Wrap.None"/>,
	/// and so does a combination of <see cref="FlagsAttribute"/> members such as <c>"Read, Write"</c> that is not itself a member.
	/// </remarks>
	/// <typeparam name="T">Enum type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <returns>The parsed value if it is a member of <typeparamref name="T"/>, otherwise <see cref="Wrap.None"/>.</returns>
	public static Maybe<T> ParseEnum<T>(string? input)
		where T : struct, Enum =>
		Enum.TryParse<T>(input, out var result) && Enum.IsDefined(result)
			? result
			: None;

	/// <inheritdoc cref="ParseEnum{T}(string?)"/>
	public static Maybe<T> ParseEnum<T>(ReadOnlySpan<char> input)
		where T : struct, Enum =>
		Enum.TryParse<T>(input, out var result) && Enum.IsDefined(result)
			? result
			: None;
}
