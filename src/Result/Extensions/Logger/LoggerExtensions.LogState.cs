// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Generic;

namespace Wrap.Extensions;

public static partial class LoggerExtensions
{
	/// <summary>
	/// What <see cref="Log"/> gives the logger: the values by name, the template, and the finished text.
	/// </summary>
	/// <remarks>
	/// The logger's own formatting fills numbered placeholders by position, throws if there are too few arguments,
	/// and ignores <see cref="F.DisplayCulture"/>.
	/// </remarks>
	private sealed class LogState : List<KeyValuePair<string, object?>>
	{
		private readonly string text;

		/// <summary>
		/// Create from a failure.
		/// </summary>
		/// <param name="failure">Failure to log.</param>
		public LogState(Failure failure)
		{
			text = failure.ToString();

			// Message and Args are null in default(Failure)
			AddRange(F.GetNamedValues(failure.Message ?? string.Empty, failure.Args ?? []));

			// The name loggers look for to find the template
			Add(new("{OriginalFormat}", failure.Message));
		}

		/// <summary>
		/// Get the text to log.
		/// </summary>
		/// <returns>The same text as <see cref="Failure.ToString"/>.</returns>
		public override string ToString() =>
			text;
	}
}
