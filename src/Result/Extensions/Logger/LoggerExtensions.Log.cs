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
	/// The text is the same as <see cref="Failure.ToString"/>, so numbers and dates use <see cref="F.DisplayCulture"/>. The template
	/// and the original values are passed with it for structured logging. A logger that builds its own text from those may write it differently.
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

		@this.Log(level, default, new LogState(failure), failure.Exception, static (state, _) => state.ToString());
	}
}
