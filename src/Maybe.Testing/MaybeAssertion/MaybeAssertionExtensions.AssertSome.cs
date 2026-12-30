// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Testing;

public static partial class MaybeAssertionExtensions
{
	/// <summary>
	/// Assert that <paramref name="this"/> is <see cref="Some{T}"/> and return the wrapped value.
	/// </summary>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <returns>The <see cref="Some{T}"/> value.</returns>
	public static T AssertSome<T>(this Maybe<T> @this) =>
		Assert.IsType<Some<T>>(@this.Value).Value; // the union's boxed case: @this itself boxes as Maybe<T>

	/// <summary>
	/// Assert that <paramref name="this"/> is <see cref="Some{T}"/> and matches <paramref name="expected"/>.
	/// </summary>
	/// <typeparam name="T">Some value type.</typeparam>
	/// <param name="this">Maybe object.</param>
	/// <param name="expected">Expected value.</param>
	/// <returns>The <see cref="Some{T}"/> value.</returns>
	public static T AssertSome<T>(this Maybe<T> @this, T expected)
	{
		var actual = AssertSome(@this);
		Assert.Equal(expected, actual);
		return actual;
	}
}
