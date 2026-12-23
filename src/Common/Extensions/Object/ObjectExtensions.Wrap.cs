// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Threading.Tasks;

namespace Wrap.Extensions;

public static partial class ObjectExtensions
{
	/// <summary>
	/// Wrap a value in a <see cref="Monad{T}"/>.
	/// </summary>
	/// <typeparam name="T">Value type.</typeparam>
	/// <param name="this">Value to wrap.</param>
	/// <returns>A <see cref="Monad{T}"/> holding <paramref name="this"/>.</returns>
	/// <exception cref="Exceptions.NullMonadValueException"><paramref name="this"/> is <see langword="null"/> and <typeparamref name="T"/> is not a nullable value type.</exception>
	// a Monad<T>, not a Maybe<T> or Result<T>: it converts implicitly to both, and projects that use Wrap rely on
	// that (#146)
	public static Monad<T> Wrap<T>(this T @this) =>
		F.Wrap<Monad<T>, T>(@this);

	/// <inheritdoc cref="Wrap{T}(T)"/>
	/// <returns>A completed task holding a <see cref="Monad{T}"/> with <paramref name="this"/>.</returns>
	public static Task<Monad<T>> WrapAsync<T>(this T @this) =>
		Task.FromResult(Wrap(@this));

	/// <summary>
	/// Await a value and wrap it in a <see cref="Monad{T}"/>.
	/// </summary>
	/// <typeparam name="T">Value type.</typeparam>
	/// <param name="this">Task returning the value to wrap.</param>
	/// <returns>A <see cref="Monad{T}"/> holding the awaited value.</returns>
	/// <exception cref="Exceptions.NullMonadValueException">The awaited value is <see langword="null"/> and <typeparamref name="T"/> is not a nullable value type.</exception>
	public static async Task<Monad<T>> WrapAsync<T>(this Task<T> @this) =>
		Wrap(await @this);
}
