// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Logging;

namespace Wrap.Extensions;

public static partial class LoggerExtensions
{
	/// <summary>
	/// Log a failure at its own level, with its exception, message template and arguments,
	/// inside a scope named by its context (if it has one).
	/// </summary>
	/// <remarks>
	/// <para>
	/// When every placeholder is a number that has an argument, such as <c>{1} then {0}</c>, the arguments are passed in the order
	/// the placeholders use them, so the logged text has the same values in the same places as <see cref="Failure.ToString"/>.
	/// </para>
	/// <para>
	/// Anything the logger throws is not caught: use <see cref="TryLog"/> to ignore it.
	/// </para>
	/// </remarks>
	/// <param name="this">Logger.</param>
	/// <param name="failure">Failure to log.</param>
	public static void Log(this ILogger @this, Failure failure)
	{
		var level = failure.Level.ToMsLevel();
		if (!@this.IsEnabled(level))
		{
			return;
		}

		using var _ = failure.Context is string ctx
			? @this.BeginScope(ctx)
			: null;

#pragma warning disable CA1848, CA2254 // template comes from the Failure, by design
		@this.Log(level, failure.Exception, failure.Message, OrderArgs(failure));
#pragma warning restore CA1848, CA2254
	}
}
