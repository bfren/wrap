// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Attempt to parse <paramref name="value"/> as a member of <typeparamref name="T"/>, with the rules shared by
	/// <c>M.ParseEnum</c> and <c>R.ParseEnum</c>.
	/// </summary>
	/// <remarks>
	/// Accepts a member name, which is case-sensitive, or a number, and ignores white space around it. A number must be a
	/// member. A comma-separated list is accepted only for a <see cref="FlagsAttribute"/> enum, and only if the combined
	/// value is itself a member: on any other enum <see cref="Enum.TryParse{TEnum}(ReadOnlySpan{char}, out TEnum)"/> would
	/// OR the list together, which can land on another member.
	/// </remarks>
	/// <typeparam name="T">Enum type.</typeparam>
	/// <param name="value">Input value.</param>
	/// <param name="result">The parsed member, if parsing succeeds.</param>
	/// <param name="isList">
	/// <see langword="true"/> if parsing failed because <paramref name="value"/> is a list and <typeparamref name="T"/> is not
	/// a <see cref="FlagsAttribute"/> enum.
	/// </param>
	/// <returns><see langword="true"/> if <paramref name="value"/> is a member of <typeparamref name="T"/>.</returns>
	internal static bool TryParseEnum<T>(ReadOnlySpan<char> value, out T result, out bool isList)
		where T : struct, Enum
	{
		if (value.Contains(',') && !typeof(T).IsDefined(typeof(FlagsAttribute), false))
		{
			result = default;
			isList = true;
			return false;
		}

		isList = false;
		return Enum.TryParse(value, out result) && Enum.IsDefined(result);
	}
}
