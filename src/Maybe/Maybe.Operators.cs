// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap;

public readonly partial struct Maybe<T>
{
	/// <summary>
	/// Wrap <paramref name="value"/> as a <see cref="Maybe{T}"/> - see <see cref="M.Wrap{T}(T)"/>.
	/// </summary>
	/// <param name="value">Value to wrap.</param>
	/// <returns><see cref="Some{T}"/> if <paramref name="value"/> is not <see langword="null"/>, otherwise <see cref="None"/>.</returns>
	public static implicit operator Maybe<T>(T? value) =>
		M.Wrap(value);

	/// <summary>
	/// Unwrap <paramref name="obj"/> and wrap its value as a <see cref="Maybe{T}"/> - see <see cref="M.Wrap{T}(T)"/>.
	/// </summary>
	/// <param name="obj">Monad to convert.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the value of <paramref name="obj"/>, or <see cref="None"/> if <paramref name="obj"/> is <see langword="null"/>.
	/// </returns>
	public static implicit operator Maybe<T>(Monad<T>? obj) =>
		obj switch
		{
			Monad<T> =>
				M.Wrap(obj.Value),

			_ =>
				M.None
		};

	// the union already converts its cases, but when a case also converts to T, such as when T is object, the compiler
	// picks the T operator instead and wraps the case as a value: an operator for each case is more specific, so it wins
	// (bfren/wrap#375)

	/// <summary>
	/// Convert <paramref name="some"/> to a <see cref="Maybe{T}"/>.
	/// </summary>
	/// <param name="some">Some value.</param>
	/// <returns>
	/// <see cref="Some{T}"/> holding the value of <paramref name="some"/>, or <see cref="None"/>
	/// if that value is <see langword="null"/>.
	/// </returns>
	public static implicit operator Maybe<T>(Some<T> some) =>
		new(some);

	/// <summary>
	/// Convert <paramref name="none"/> to a <see cref="Maybe{T}"/>.
	/// </summary>
	/// <param name="none">None value.</param>
	/// <returns><see cref="None"/>.</returns>
	public static implicit operator Maybe<T>(None none) =>
		new(none);
}
