// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Wrap.Json;

namespace Wrap;

/// <summary>
/// Maybe monad: a union that holds either a <see cref="Some{T}"/> value or <see cref="None"/>.
/// </summary>
/// <remarks>
/// <para>
/// Use pattern matching to read the value - the compiler checks that both cases are handled:
/// </para>
/// <code>
/// var text = maybe switch
/// {
///     Some&lt;int&gt;(var x) => $"Value: {x}",
///     None => "No value"
/// };
/// </code>
/// <para>
/// This is a value type: <c>default(Maybe&lt;T&gt;)</c> is <see cref="None"/>, and a <see cref="Maybe{T}"/>
/// can never be <see langword="null"/>.
/// </para>
/// </remarks>
/// <typeparam name="T">Some value type.</typeparam>
[Union]
// on the type, so it needs no registration and works with native AOT: System.Text.Json's own union handling writes
// {"Value":42}, and can't read it back (#164)
[JsonConverter(typeof(MaybeJsonConverter<>))]
public readonly partial struct Maybe<T> : IEquatable<Maybe<T>>
{
	/// <summary>
	/// Gets <see langword="true"/> always: the union always holds a case, because <see langword="default"/> is <see cref="None"/>.
	/// </summary>
	/// <remarks>
	/// Called by the compiler for <see langword="is"/> patterns and <see langword="switch"/>, so it knows a
	/// <see cref="Maybe{T}"/> is never <see langword="null"/>.
	/// </remarks>
	public bool HasValue =>
		true;

	/// <summary>
	/// The wrapped value - only meaningful when <see cref="isSome"/> is <see langword="true"/>.
	/// </summary>
	// read with '!', not marked [AllowNull]: that would let a Some store null without a warning (#277)
	private readonly T? someValue;

	/// <summary>
	/// Gets the current case, boxed as <see cref="Some{T}"/> or <see cref="None"/>.
	/// </summary>
	/// <remarks>
	/// Called by the compiler for <see langword="is"/> patterns and <see langword="switch"/>, and used by reflection and serialisers.
	/// It allocates on every call - use pattern matching instead.
	/// </remarks>
	public object? Value =>
		isSome switch
		{
			true =>
				new Some<T>(someValue!),

			false =>
				M.None
		};

	/// <summary>
	/// Whether this object is a <see cref="Some{T}"/> (<see langword="true"/>) or <see cref="None"/> (<see langword="false"/>).
	/// </summary>
	private readonly bool isSome;

	/// <summary>
	/// Create a <see cref="Maybe{T}"/> from a <see cref="Some{T}"/> value.
	/// </summary>
	/// <remarks>
	/// If <see cref="Some{T}.Value"/> is <see langword="null"/> the result is <see cref="None"/>,
	/// so a <see cref="Some{T}"/> case never holds <see langword="null"/>.
	/// </remarks>
	/// <param name="some">Some value.</param>
	public Maybe(Some<T> some)
	{
		// keep this null check as an if: in a branch the JIT drops the box for a struct T even in Tier-0 code,
		// but as a bool value ('isSome = x is not null') Tier-0 code boxes T and allocates on every call (#235)
		if (some.Value is not null)
		{
			(someValue, isSome) = (some.Value, true);
		}
	}

	/// <summary>
	/// Create a <see cref="Maybe{T}"/> from a <see cref="None"/> value.
	/// </summary>
	/// <param name="_">None value (discarded).</param>
	public Maybe(None _) { }

	/// <summary>
	/// Wrap this object in a completed task.
	/// </summary>
	/// <returns>A completed task holding this object.</returns>
	public Task<Maybe<T>> AsTask() =>
		Task.FromResult(this);

	/// <summary>
	/// Use the enumerator pattern to get the <typeparamref name="T"/> value.
	/// </summary>
	/// <remarks>
	/// <para>
	/// For example:
	/// </para>
	/// <code>
	/// foreach (var x in maybe)
	/// {
	///     // the loop body runs once if 'maybe' is Some&lt;T&gt; (and 'x' is its value),
	///     // and not at all if 'maybe' is None
	/// }
	/// </code>
	/// </remarks>
	/// <returns>An enumerator with one value if this is a <see cref="Some{T}"/>, otherwise an empty enumerator.</returns>
	public IEnumerator<T> GetEnumerator()
	{
		// keep this a yield iterator: the JIT can then stack-allocate it in an inlined foreach, which a collection prevents
		if (this is Some<T>(var some))
		{
			yield return some;
		}
	}
}
