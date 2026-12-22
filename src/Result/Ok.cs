// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Text;
using System.Text.Json.Serialization;

namespace Wrap;

/// <summary>
/// The 'Ok' case of <see cref="Result{T}"/>, which holds the value of a successful operation (see <seealso cref="Failure"/>).
/// </summary>
/// <remarks>
/// An <see cref="Ok{T}"/> holding <see langword="null"/> becomes a <see cref="Failure"/> when it is
/// converted to <see cref="Result{T}"/>, so <see cref="Value"/> is never <see langword="null"/> when you
/// match it from a <see cref="Result{T}"/>.
/// </remarks>
/// <typeparam name="T">Ok value type.</typeparam>
/// <param name="Value">Ok value.</param>
// JsonConstructor: without it, source-generated code sets Value through its init accessor, which throws
// AmbiguousMatchException. JsonIgnore: a default value such as 0 must be written even with WhenWritingDefault, because an
// object with no Value reads as a Failure (#342)
[method: JsonConstructor]
public readonly record struct Ok<T>(
	[property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] T Value
) : IMonad<T>
{
	// print the value using F.DisplayCulture, not the current culture, as it is text for people
	private bool PrintMembers(StringBuilder builder)
	{
		_ = builder.Append("Value = ").Append(Convert.ToString(Value, F.DisplayCulture));
		return true;
	}
}
