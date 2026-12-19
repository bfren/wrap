// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Data;
using System.Globalization;
using Dapper;

namespace Wrap.Dapper;

/// <summary>
/// Base class for Dapper type handlers that read and write <see cref="Id{TId, TValue}"/> values.
/// </summary>
/// <typeparam name="TId">ID implementation type.</typeparam>
/// <typeparam name="TIdValue">ID value type.</typeparam>
// works with Dapper.AOT as it is: a native DbValueHandler<T> would only save a box per value, for a second package and
// a second copy of the parse rules (#196)
public abstract class IdTypeHandler<TId, TIdValue> : SqlMapper.TypeHandler<TId>
	where TId : Id<TId, TIdValue>, new()
	where TIdValue : struct
{
	/// <summary>
	/// The <see cref="DbType"/> of <typeparamref name="TIdValue"/>, set on every parameter.
	/// </summary>
	private readonly DbType dbType;

	/// <summary>
	/// Create a handler that writes parameters with <paramref name="dbType"/>.
	/// </summary>
	/// <param name="dbType">The <see cref="DbType"/> of <typeparamref name="TIdValue"/>, not of <typeparamref name="TId"/>.</param>
	protected IdTypeHandler(DbType dbType) =>
		this.dbType = dbType;

	/// <summary>
	/// Set a parameter to the ID value, with the <see cref="DbType"/> of the ID value type.
	/// </summary>
	/// <param name="parameter">Parameter to set.</param>
	/// <param name="value">ID to write, or <see langword="null"/> to write <see cref="DBNull.Value"/>.</param>
	public override void SetValue(IDbDataParameter parameter, TId? value)
	{
		parameter.DbType = dbType;
		parameter.Value = value switch
		{
			TId id =>
				id.Value,

			_ =>
				DBNull.Value
		};
	}

	/// <summary>
	/// Return the default ID value for a database value that could not be parsed, unless it is a number.
	/// </summary>
	/// <remarks>
	/// A number that could not be parsed is not a whole number that fits in <typeparamref name="TIdValue"/> (for
	/// example a bigint mapped to an int ID, or <c>5.5</c>), so it throws rather than letting real IDs silently become 0.
	/// This includes a number stored as text, such as <c>"3000000000"</c> or <c>"5.5"</c>, read using the
	/// invariant culture whatever the app sets in <see cref="F.DisplayCulture"/>, so <c>"5.5"</c> is never read as 55.
	/// </remarks>
	/// <param name="value">Database value that could not be parsed.</param>
	/// <returns>The default value of <typeparamref name="TIdValue"/>, for <see langword="null"/>, empty or non-numeric input.</returns>
	/// <exception cref="OverflowException"><paramref name="value"/> is a number, or text that holds a finite number.</exception>
	private protected static TIdValue DefaultOrThrow(object? value) =>
		value switch
		{
			sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal =>
				throw new OverflowException(string.Create(CultureInfo.InvariantCulture, $"Value '{value}' is not a whole number that fits in {typeof(TIdValue).Name} for {typeof(TId).Name}.")),

			string s when double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var d) && double.IsFinite(d) =>
				throw new OverflowException(string.Create(CultureInfo.InvariantCulture, $"Value '{value}' is not a whole number that fits in {typeof(TIdValue).Name} for {typeof(TId).Name}.")),

			_ =>
				default
		};
}
