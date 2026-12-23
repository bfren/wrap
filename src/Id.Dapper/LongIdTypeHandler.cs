// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Data;
using System.Globalization;
using Wrap.Ids;

namespace Wrap.Dapper;

/// <summary>
/// Dapper type handler that reads and writes <see cref="LongId{TId}"/> values.
/// </summary>
/// <typeparam name="T"><see cref="LongId{TId}"/> implementation type.</typeparam>
public sealed class LongIdTypeHandler<T>() : IdTypeHandler<T, long>(DbType.Int64)
	where T : LongId<T>, new()
{
	/// <summary>
	/// Parse a database value and create a new <typeparamref name="T"/>.
	/// </summary>
	/// <param name="value">Database value.</param>
	/// <returns>A new <typeparamref name="T"/> holding the parsed value, or the default value if <paramref name="value"/> is <see langword="null"/>, <see cref="DBNull"/>, or empty or white-space text.</returns>
	/// <exception cref="OverflowException"><paramref name="value"/> is a number, or text that holds one, that is not whole or does not fit in the ID value type.</exception>
	/// <exception cref="FormatException"><paramref name="value"/> is anything else that is not an ID, such as text that is not a number.</exception>
	public override T Parse(object value) =>
		new()
		{
			Value = IntegerIdValue.ConvertOr(value, static s => M.Parse<long>(s, CultureInfo.InvariantCulture), DefaultOrThrow)
		};
}
