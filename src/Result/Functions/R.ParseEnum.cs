// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;

namespace Wrap;

public static partial class R
{
	/// <summary>
	/// Attempt to parse <paramref name="input"/> as a member of <typeparamref name="T"/>.
	/// </summary>
	/// <remarks>
	/// Accepts a member name, which is case-sensitive, or a number, and ignores white space around it.
	/// Unlike <see cref="Enum.TryParse{TEnum}(string?, out TEnum)"/>, a number that is not a member gives a <see cref="Failure"/>.
	/// A comma-separated list such as <c>"Read, Write"</c> is accepted only for a <see cref="FlagsAttribute"/> enum, and only
	/// if the combined value is itself a member. On any other enum it gives a <see cref="Failure"/>, even when the values
	/// combine to a member, as <c>"Monday, Tuesday"</c> would to <see cref="DayOfWeek.Wednesday"/>.
	/// <para>
	/// The message for a value that is not a member includes the input. If it didn't come from the user, change the
	/// kind with <c>MapFailure</c>, as an app may show the message of an <see cref="FailureKind.Invalid"/> failure to
	/// the client.
	/// </para>
	/// </remarks>
	/// <typeparam name="T">Enum type.</typeparam>
	/// <param name="input">Input value.</param>
	/// <returns>
	/// The parsed value as an <see cref="Ok{T}"/> if it is a member of <typeparamref name="T"/>. Otherwise a
	/// <see cref="Failure"/> of kind <see cref="FailureKind.Invalid"/> with the message
	/// <c>{Enum} cannot contain multiple values.</c> if <paramref name="input"/> is a comma-separated
	/// list and <typeparamref name="T"/> is not a <see cref="FlagsAttribute"/> enum, or
	/// <c>'{Value}' is not defined in {Enum}.</c> if it is not a member.
	/// </returns>
	public static Result<T> ParseEnum<T>(string? input)
		where T : struct, Enum =>
		F.TryParseEnum<T>(input, out var result, out var isList) switch
		{
			true =>
				result,

			false when isList =>
				Fail("{Enum} cannot contain multiple values.", typeof(T).Name)
					.WithKind(FailureKind.Invalid),

			false =>
				Fail("'{Value}' is not defined in {Enum}.", input, typeof(T).Name)
					.WithKind(FailureKind.Invalid)
		};

	/// <inheritdoc cref="ParseEnum{T}(string?)"/>
	public static Result<T> ParseEnum<T>(ReadOnlySpan<char> input)
		where T : struct, Enum =>
		F.TryParseEnum<T>(input, out var result, out var isList) switch
		{
			true =>
				result,

			false when isList =>
				Fail("{Enum} cannot contain multiple values.", typeof(T).Name)
					.WithKind(FailureKind.Invalid),

			false =>
				Fail("'{Value}' is not defined in {Enum}.", input.ToString(), typeof(T).Name)
					.WithKind(FailureKind.Invalid)
		};
}
