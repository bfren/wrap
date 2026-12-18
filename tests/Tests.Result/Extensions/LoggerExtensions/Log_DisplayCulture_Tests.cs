// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Logging;

namespace Wrap.Extensions.LoggerExtensions_Tests;

// A log message is text for people, so it follows the display culture the app sets (#232)
[Collection(nameof(DisplayCultureCollection))]
public class Log_DisplayCulture_Tests
{
	private sealed class TestLogger : ILogger
	{
		public object? State { get; private set; }

		public string? Message { get; private set; }

		public IDisposable? BeginScope<TState>(TState state) where TState : notnull =>
			null;

		public bool IsEnabled(LogLevel logLevel) =>
			true;

		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
			(State, Message) = (state, formatter(state, exception));
	}

	[Theory]
	[InlineData("{Amount} is too much")]
	[InlineData("{0} is too much")]
	public void Uses_DisplayCulture_For_Text_And_Keeps_Original_Value(string message)
	{
		// Arrange
		using var culture = new DisplayCultureScope();
		var logger = new TestLogger();

		// Act
		logger.Log(R.Fail(message, 1.5m));

		// Assert
		Assert.Equal("1,5 is too much", logger.Message);
		Assert.Equal("1,5 is too much", logger.State?.ToString());
		var state = Assert.IsType<IReadOnlyList<KeyValuePair<string, object?>>>(logger.State, exactMatch: false);
		Assert.Equal(1.5m, state[0].Value);
	}
}
