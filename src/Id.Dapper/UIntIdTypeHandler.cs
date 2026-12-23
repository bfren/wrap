// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Data;
using System.Globalization;
using Wrap.Ids;

namespace Wrap.Dapper;

/// <summary>
/// Dapper type handler that reads and writes <see cref="UIntId{TId}"/> values.
/// </summary>
/// <remarks>
/// Not for SQL Server, which has no unsigned integer types: <c>SqlParameter</c> throws <see cref="ArgumentException"/>
/// for <see cref="DbType.UInt32"/>. Use <see cref="IntId{TId}"/> or <see cref="LongId{TId}"/> there.
/// </remarks>
/// <typeparam name="T"><see cref="UIntId{TId}"/> implementation type.</typeparam>
public sealed class UIntIdTypeHandler<T>() : IdTypeHandler<T, uint>(DbType.UInt32)
	where T : UIntId<T>, new()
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
			Value = IntegerIdValue.ConvertOr(value, static s => M.Parse<uint>(s, CultureInfo.InvariantCulture), DefaultOrThrow)
		};
}
