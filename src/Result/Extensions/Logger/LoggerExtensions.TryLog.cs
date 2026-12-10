// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using Microsoft.Extensions.Logging;

namespace Wrap.Extensions;

public static partial class LoggerExtensions
{
	/// <summary>
	/// Log a failure, ignoring anything the logger throws.
	/// </summary>
	/// <remarks>
	/// Use this where a broken logger must not stop other work. Whatever the logger throws is discarded, so nothing
	/// records that logging failed: the logger is the only place it could have gone. Only what is thrown during the
	/// call is caught: a provider that formats the message later, for example on a background thread, does so outside
	/// this method.
	/// </remarks>
	/// <param name="this">Logger.</param>
	/// <param name="failure">Failure to log.</param>
	public static void TryLog(this ILogger @this, Failure failure)
	{
		try
		{
			Log(@this, failure);
		}
		catch (Exception)
		{
			// nothing to do: the logger is the only place to report logging failures, and it failed
		}
	}
}
