// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Globalization;

namespace Wrap;

public static partial class F
{
	/// <summary>
	/// Skip the placeholder regex when the inputs are empty, or when <see cref="string.Format(IFormatProvider, string, object?[])"/> can do the job (much faster).
	/// </summary>
	/// <typeparam name="T">Source type.</typeparam>
	/// <param name="formatString">String to format.</param>
	/// <param name="source">Array of values, or object whose properties hold the values.</param>
	/// <param name="replaceIfNullOrWhiteSpace">Value to return if <paramref name="formatString"/> is <see langword="null"/> or white space,
	/// or <paramref name="source"/> is <see langword="null"/> or an empty array.</param>
	/// <returns>
	/// The finished string if the inputs are empty or <see cref="string.Format(IFormatProvider, string, object?[])"/> succeeds,
	/// or <see langword="null"/> if <see cref="Format{T}(string, T, string?)"/> should carry on.
	/// </returns>
	internal static string? ShortCircuit<T>(string formatString, T source, string? replaceIfNullOrWhiteSpace)
	{
		if (string.IsNullOrWhiteSpace(formatString))
		{
			return replaceIfNullOrWhiteSpace ?? string.Empty;
		}

		if (source is null)
		{
			return replaceIfNullOrWhiteSpace ?? formatString;
		}
		else if (source is Array arr)
		{
			if (arr.Length == 0)
			{
				return replaceIfNullOrWhiteSpace ?? formatString;
			}

			// Attempt to use string.Format - named templates always make it throw, so skip it for them
			if (!TemplateReader.Read(formatString).Exists(p => p.Kind is TemplatePartKind.Named))
			{
				try
				{
					// CopyTo allocates only the new array, where [.. arr] also allocates an enumerator, but it throws if arr has more than one dimension
					var values = arr.Rank == 1 ? new object?[arr.Length] : [.. arr];
					if (arr.Rank == 1)
					{
						arr.CopyTo(values, 0);
					}

					for (var i = 0; i < values.Length; i++)
					{
						// string.Format writes null as nothing, so give it the placeholder to leave in the text
						values[i] = GetDisplayValue(values[i]) ?? string.Create(CultureInfo.InvariantCulture, $"{{{i}}}");
					}

					return string.Format(DisplayCulture, formatString, values);
				}
				catch (Exception)
				{
					// e.g. '{1}' with one value: return null, so Format fills in the values there are and leaves '{1}' as it is
				}
			}
		}

		return null;
	}
}
