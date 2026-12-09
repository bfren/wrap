// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;

namespace Wrap.Ids;

/// <summary>
/// Base record for strongly typed IDs with a <see cref="ulong"/> value; a new ID holds the default value.
/// </summary>
/// <typeparam name="TId">ID implementation type.</typeparam>
public abstract record class ULongId<TId>() : Id<TId, ulong>(0UL), IULongId<TId>, ISpanParsable<TId>
	where TId : ULongId<TId>, new()
{
	// ISpanParsable requires static members on the ID type, which is how ASP.NET Core finds them
#pragma warning disable CA1000
	/// <summary>
	/// Parse <paramref name="s"/> as a <typeparamref name="TId"/>.
	/// </summary>
	/// <remarks>
	/// <paramref name="provider"/> is ignored: the value is always read with the invariant culture, so an ID reads
	/// the same whatever culture the app sets in <see cref="F.DisplayCulture"/> (#232). ASP.NET Core calls
	/// <see cref="TryParse(string, IFormatProvider, out TId)"/> to bind an ID from a route or query string.
	/// </remarks>
	/// <param name="s">String to parse.</param>
	/// <param name="provider">Ignored.</param>
	/// <returns>A new <typeparamref name="TId"/> holding the value parsed.</returns>
	/// <exception cref="FormatException"><paramref name="s"/> is not a valid <see cref="ulong"/>.</exception>
	public static TId Parse(string s, IFormatProvider? provider) =>
		IdParser.Parse<TId, ulong>(s);

	/// <inheritdoc cref="Parse(string, IFormatProvider)"/>
	/// <param name="s">Characters to parse.</param>
	/// <param name="provider">Ignored.</param>
	public static TId Parse(ReadOnlySpan<char> s, IFormatProvider? provider) =>
		IdParser.Parse<TId, ulong>(s);

	/// <summary>
	/// Try to parse <paramref name="s"/> as a <typeparamref name="TId"/>.
	/// </summary>
	/// <inheritdoc cref="Parse(string, IFormatProvider)" path="/remarks"/>
	/// <param name="s">String to parse.</param>
	/// <param name="provider">Ignored.</param>
	/// <param name="result">The ID parsed, or <see langword="null"/> if <paramref name="s"/> is not valid.</param>
	/// <returns><see langword="true"/> if <paramref name="s"/> is a valid <see cref="ulong"/>, otherwise <see langword="false"/>.</returns>
	public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out TId result) =>
		IdParser.TryParse<TId, ulong>(s, out result);

	/// <inheritdoc cref="TryParse(string, IFormatProvider, out TId)"/>
	/// <param name="s">Characters to parse.</param>
	/// <param name="provider">Ignored.</param>
	/// <param name="result">The ID parsed, or <see langword="null"/> if <paramref name="s"/> is not valid.</param>
	public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out TId result) =>
		IdParser.TryParse<TId, ulong>(s, out result);
#pragma warning restore CA1000
}
