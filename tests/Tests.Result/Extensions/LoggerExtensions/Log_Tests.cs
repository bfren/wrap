// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Logging;
using WrapLevel = Wrap.Logging.LogLevel;

namespace Wrap.Extensions.LoggerExtensions_Tests;

public class Log_Tests
{
	/// <summary>
	/// Records what is logged, and the scopes open when each entry is written.
	/// </summary>
	private sealed class TestLogger(LogLevel minimum = LogLevel.Trace) : ILogger
	{
		public sealed record class Entry(
			LogLevel Level,
			Exception? Exception,
			string Message,
			IReadOnlyList<KeyValuePair<string, object?>> State,
			IReadOnlyList<object> Scopes
		);

		private readonly List<object> open = [];

		public List<Entry> Entries { get; } = [];

		public List<object> Scopes { get; } = [];

		public bool IsEnabled(LogLevel logLevel) =>
			logLevel >= minimum;

		public IDisposable BeginScope<TState>(TState state) where TState : notnull
		{
			Scopes.Add(state);
			open.Add(state);
			return new Scope(() => open.Remove(state));
		}

		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
			Entries.Add(new(
				logLevel,
				exception,
				formatter(state, exception),
				state as IReadOnlyList<KeyValuePair<string, object?>> ?? [],
				[.. open]
			));

		private sealed class Scope(Action dispose) : IDisposable
		{
			public void Dispose() => dispose();
		}
	}

	public class Level
	{
		[Theory]
		[InlineData(WrapLevel.Verbose, LogLevel.Trace)]
		[InlineData(WrapLevel.Information, LogLevel.Information)]
		[InlineData(WrapLevel.Error, LogLevel.Error)]
		[InlineData(WrapLevel.Fatal, LogLevel.Critical)]
		public void Logs_At_Mapped_Level(WrapLevel level, LogLevel expected)
		{
			// Arrange
			var logger = new TestLogger();
			var failure = R.Fail(Rnd.Str).WithLevel(level);

			// Act
			logger.Log(failure);

			// Assert
			Assert.Equal(expected, Assert.Single(logger.Entries).Level);
		}

		[Fact]
		public void Skips_Disabled_Level()
		{
			// Arrange
			var logger = new TestLogger(LogLevel.Error);
			var failure = R.Fail(Rnd.Str).WithLevel(WrapLevel.Information).WithContext(Rnd.Str, Rnd.Str);

			// Act
			logger.Log(failure);

			// Assert
			Assert.Empty(logger.Entries);
			Assert.Empty(logger.Scopes);
		}

		[Fact]
		public void Logs_Enabled_Level()
		{
			// Arrange
			var logger = new TestLogger(LogLevel.Error);
			var failure = R.Fail(Rnd.Str).WithLevel(WrapLevel.Fatal);

			// Act
			logger.Log(failure);

			// Assert
			Assert.Single(logger.Entries);
		}
	}

	public class Message
	{
		[Fact]
		public void Logs_Message()
		{
			// Arrange
			var logger = new TestLogger();
			var message = Rnd.Str;

			// Act
			logger.Log(R.Fail(message));

			// Assert
			Assert.Equal(message, Assert.Single(logger.Entries).Message);
		}

		[Fact]
		public void Formats_Template_With_Args()
		{
			// Arrange
			var logger = new TestLogger();
			var name = Rnd.Str;
			var number = Rnd.Int;

			// Act
			logger.Log(R.Fail("Value {Name} is not {Number}.", name, number));

			// Assert
			var entry = Assert.Single(logger.Entries);
			Assert.Equal($"Value {name} is not {number}.", entry.Message);
		}

		[Fact]
		public void Passes_Args_As_Structured_Values()
		{
			// Arrange
			var logger = new TestLogger();
			var name = Rnd.Str;
			var number = Rnd.Int;

			// Act
			logger.Log(R.Fail("Value {Name} is not {Number}.", name, number));

			// Assert
			var state = Assert.Single(logger.Entries).State;
			Assert.Contains(new("Name", name), state);
			Assert.Contains(new("Number", number), state);
			Assert.Contains(new("{OriginalFormat}", "Value {Name} is not {Number}."), state);
		}
	}

	public class Placeholders
	{
		[Theory]
		[InlineData("{0} then {1}", "a then b")]
		[InlineData("{1} then {0}", "b then a")]
		[InlineData("{0} is not {0}", "a is not a")]
		[InlineData("{1}, {0}, {1}", "b, a, b")]
		[InlineData("only {1}", "only b")]
		[InlineData("{{0}} {1}", "{0} b")]
		[InlineData("{{{1}}} {0}", "{b} a")]
		[InlineData("{1,3}|{0,-3}|", "  b|a  |")]
		[InlineData("{First,3}|{Second,-3}|", "  a|b  |")]
		[InlineData("{@1} then {@0}", "b then a")]
		[InlineData("{0} then {2}", "a then {2}")]
		[InlineData("{1} then {Name}", "{1} then a")]
		[InlineData("{Name} must match [0-9]{4} but was {Value}", "a must match [0-9]{4} but was b")]
		[InlineData("{max=5} {0}", "{max=5} a")]
		public void Logs_Same_Text_As_ToString(string message, string expected)
		{
			// Arrange
			var logger = new TestLogger();
			var failure = R.Fail(message, "a", "b");

			// Act
			logger.Log(failure);

			// Assert
			Assert.Equal(expected, failure.ToString());
			Assert.Equal(expected, Assert.Single(logger.Entries).Message);
		}

		[Theory]
		[InlineData("{Ids} and {Name}", "[1, 2] and {Name}")]
		[InlineData("{0} and {1}", "[1, 2] and {1}")]
		public void Logs_Lists_And_Nulls(string message, string expected)
		{
			// Arrange
			var logger = new TestLogger();
			var ids = new List<int> { 1, 2 };
			var failure = R.Fail(message, ids, null);

			// Act
			logger.Log(failure);

			// Assert
			var entry = Assert.Single(logger.Entries);
			Assert.Equal(expected, failure.ToString());
			Assert.Equal(expected, entry.Message);
			Assert.Same(ids, entry.State[0].Value);
			Assert.Null(entry.State[1].Value);
		}

		[Fact]
		public void Too_Few_Args__Does_Not_Throw()
		{
			// Arrange
			var logger = new TestLogger();

			// Act
			logger.Log(R.Fail("{0} {1}", "a"));

			// Assert
			Assert.Equal("a {1}", Assert.Single(logger.Entries).Message);
		}

		[Fact]
		public void Default_Culture__Writes_Date_Day_First()
		{
			// Arrange
			var logger = new TestLogger();

			// Act
			logger.Log(R.Fail("{Date}", new DateOnly(2026, 4, 3)));

			// Assert
			Assert.Equal("03/04/2026", Assert.Single(logger.Entries).Message);
		}

		// An aligned placeholder used to be left out, and a named one after it then took its value.
		// A stray brace must not lose the values either (#365)
		[Theory]
		[InlineData("{Total,8} for {Name}", "Total", "Name")]
		[InlineData("{0,8} for {1}", "0", "1")]
		[InlineData("{UserId} sent {Body: {Id}}", "UserId", "Id")]
		public void Passes_Each_Arg_Under_Its_Own_Name(string message, string first, string second)
		{
			// Arrange
			var logger = new TestLogger();
			var (total, name) = (Rnd.Int, Rnd.Str);

			// Act
			logger.Log(R.Fail(message, total, name));

			// Assert
			var state = Assert.Single(logger.Entries).State;
			Assert.Contains(new(first, total), state);
			Assert.Contains(new(second, name), state);
		}

		[Fact]
		public void Number_In_Named_Message__Is_Not_Passed()
		{
			// Arrange
			var logger = new TestLogger();
			var (field, value) = (Rnd.Str, Rnd.Str);

			// Act
			logger.Log(R.Fail("{Field} must match [0-9]{4} but was {Value}", field, value));

			// Assert
			var state = Assert.Single(logger.Entries).State;
			Assert.Equal(["Field", "Value", "{OriginalFormat}"], state.Select(x => x.Key));
			Assert.Equal([field, value], state.Take(2).Select(x => x.Value));
		}

		[Fact]
		public void Keeps_Format()
		{
			// Arrange
			var logger = new TestLogger();
			var failure = R.Fail("{1:0.00} of {0:000}", 7, 1.5);

			// Act
			logger.Log(failure);

			// Assert
			Assert.Equal("1.50 of 007", failure.ToString());
			Assert.Equal("1.50 of 007", Assert.Single(logger.Entries).Message);
		}

		[Fact]
		public void Passes_Args_Under_Their_Own_Numbers()
		{
			// Arrange
			var logger = new TestLogger();
			var (first, second) = (Rnd.Str, Rnd.Int);

			// Act
			logger.Log(R.Fail("{1} then {0}", first, second));

			// Assert
			var state = Assert.Single(logger.Entries).State;
			Assert.Contains(new("0", first), state);
			Assert.Contains(new("1", second), state);
			Assert.Contains(new("{OriginalFormat}", "{1} then {0}"), state);
		}
	}

	public class Default_Failure
	{
		[Fact]
		public void Does_Not_Throw()
		{
			// Arrange
			var logger = new TestLogger();

			// Act
			logger.Log(default(Failure));
			logger.Log(default(Failure).WithArgs(Rnd.Str));

			// Assert
			Assert.Equal(2, logger.Entries.Count);
		}
	}

	public class Exceptions
	{
		[Fact]
		public void Passes_Exception()
		{
			// Arrange
			var logger = new TestLogger();
			var exception = new InvalidOperationException(Rnd.Str);

			// Act
			logger.Log(new Failure(exception));

			// Assert
			Assert.Same(exception, Assert.Single(logger.Entries).Exception);
		}

		[Fact]
		public void Passes_Null_Without_Exception()
		{
			// Arrange
			var logger = new TestLogger();

			// Act
			logger.Log(R.Fail(Rnd.Str));

			// Assert
			Assert.Null(Assert.Single(logger.Entries).Exception);
		}
	}

	public class Scopes
	{
		[Fact]
		public void Logs_Inside_Scope_Named_By_Context()
		{
			// Arrange
			var logger = new TestLogger();
			var failure = R.Fail(Rnd.Str).WithContext(Rnd.Str, Rnd.Str);

			// Act
			logger.Log(failure);

			// Assert
			Assert.NotNull(failure.Context);
			var entry = Assert.Single(logger.Entries);
			Assert.Equal(failure.Context, Assert.Single(entry.Scopes));
		}

		[Fact]
		public void Closes_Scope_After_Logging()
		{
			// Arrange
			var logger = new TestLogger();
			var failure = R.Fail(Rnd.Str).WithContext(Rnd.Str, Rnd.Str);

			// Act
			logger.Log(failure);
			logger.Log(R.Fail(Rnd.Str));

			// Assert
			Assert.Empty(logger.Entries[1].Scopes);
		}

		[Fact]
		public void Does_Not_Begin_Scope_Without_Context()
		{
			// Arrange
			var logger = new TestLogger();

			// Act
			logger.Log(R.Fail(Rnd.Str));

			// Assert
			Assert.Empty(logger.Scopes);
		}
	}
}
