// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Data;
using System.Globalization;
using Wrap.Ids;

namespace Wrap.Dapper;

/// <summary>
/// Dapper type handler that reads and writes <see cref="GuidId{TId}"/> values.
/// </summary>
/// <typeparam name="T"><see cref="GuidId{TId}"/> implementation type.</typeparam>
public sealed class GuidIdTypeHandler<T>() : IdTypeHandler<T, Guid>(DbType.Guid)
	where T : GuidId<T>, new()
{
	/// <summary>
	/// Parse a database value and create a new <typeparamref name="T"/>.
	/// </summary>
	/// <remarks>
	/// A <see cref="Guid"/> is used as it is. A 16-byte array (returned by some providers, for example
	/// Microsoft.Data.Sqlite) is read in <see cref="Guid.ToByteArray()"/> order. Anything else is parsed
	/// from its string form.
	/// </remarks>
	/// <param name="value">Database value.</param>
	/// <returns>A new <typeparamref name="T"/> holding the parsed value, or the default value if <paramref name="value"/> is <see langword="null"/>, <see cref="DBNull"/>, or empty or white-space text.</returns>
	/// <exception cref="OverflowException"><paramref name="value"/> is a number, or text that holds one, that cannot be stored in the ID value type.</exception>
	/// <exception cref="FormatException"><paramref name="value"/> is anything else that is not an ID, such as other text or a byte array that is not 16 bytes long.</exception>
	public override T Parse(object value) =>
		new()
		{
			Value = value switch
			{
				Guid x =>
					x,

				// some providers (e.g. Microsoft.Data.Sqlite) return Guid columns as raw bytes, which have no string form to parse
				// shortcut: assumes Guid.ToByteArray() byte order - RFC 4122-ordered bytes (MySQL UUID_TO_BIN, Oracle SYS_GUID) read as a different Guid
				byte[] { Length: 16 } bytes =>
					new Guid(bytes),

				_ =>
					M.Parse<Guid>(Convert.ToString(value, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) switch
					{
						Some<Guid>(var x) =>
							x,

						None =>
							DefaultOrThrow(value)
					}
			}
		};
}
