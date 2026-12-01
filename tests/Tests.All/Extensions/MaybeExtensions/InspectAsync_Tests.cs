// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class InspectAsync_Tests
{
	public class With_None
	{
		[Fact]
		public async Task Does_Not_Call_F()
		{
			// Arrange
			var input = default(Maybe<string>);
			var f = Substitute.For<Func<string, Task>>();
			f.Invoke(Arg.Any<string>()).Returns(Task.CompletedTask);

			// Act
			_ = await input.InspectAsync(f);
			_ = await input.AsTask().InspectAsync(x => { });
			_ = await input.AsTask().InspectAsync(f);

			// Assert
			await f.DidNotReceiveWithAnyArgs().Invoke(Arg.Any<string>());
		}

		[Fact]
		public async Task Returns_None()
		{
			// Arrange
			var input = default(Maybe<string>);
			var f = Substitute.For<Func<string, Task>>();
			f.Invoke(Arg.Any<string>()).Returns(Task.CompletedTask);

			// Act
			var r0 = await input.InspectAsync(f);
			var r1 = await input.AsTask().InspectAsync(x => { });
			var r2 = await input.AsTask().InspectAsync(f);

			// Assert
			r0.AssertNone();
			r1.AssertNone();
			r2.AssertNone();
		}
	}

	public class With_Some
	{
		[Fact]
		public async Task Calls_F_With_Value()
		{
			// Arrange
			var value = Rnd.Str;
			var input = M.Wrap(value);
			var f = Substitute.For<Func<string, Task>>();
			f.Invoke(Arg.Any<string>()).Returns(Task.CompletedTask);

			// Act
			_ = await input.InspectAsync(f);
			_ = await input.AsTask().InspectAsync(x => { });
			_ = await input.AsTask().InspectAsync(f);

			// Assert
			await f.Received(2).Invoke(value);
		}

		[Fact]
		public async Task Returns_Original_Value()
		{
			// Arrange
			var value = Rnd.Str;
			var input = M.Wrap(value);
			var f = Substitute.For<Func<string, Task>>();
			f.Invoke(Arg.Any<string>()).Returns(Task.CompletedTask);

			// Act
			var r0 = await input.InspectAsync(f);
			var r1 = await input.AsTask().InspectAsync(x => { });
			var r2 = await input.AsTask().InspectAsync(f);

			// Assert
			r0.AssertSome(value);
			r1.AssertSome(value);
			r2.AssertSome(value);
		}
	}
}
