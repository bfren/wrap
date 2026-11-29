// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class OrElseAsync_Tests
{
	private static (Func<Task<Maybe<string>>> fNoneAsync, Func<Maybe<string>> fNoneSync) Setup(Maybe<string> fallback)
	{
		var fNoneAsync = Substitute.For<Func<Task<Maybe<string>>>>();
		fNoneAsync.Invoke().Returns(Task.FromResult(fallback));

		var fNoneSync = Substitute.For<Func<Maybe<string>>>();
		fNoneSync.Invoke().Returns(fallback);

		return (fNoneAsync, fNoneSync);
	}

	public class With_None
	{
		[Fact]
		public async Task Calls_FNone()
		{
			// Arrange
			var input = default(Maybe<string>);
			var (fNoneAsync, fNoneSync) = Setup(M.Wrap(Rnd.Str));

			// Act
			_ = await input.OrElseAsync(fNoneAsync);
			_ = await input.AsTask().OrElseAsync(fNoneSync);
			_ = await input.AsTask().OrElseAsync(fNoneAsync);

			// Assert
			await fNoneAsync.Received(2).Invoke();
			fNoneSync.Received().Invoke();
		}

		[Fact]
		public async Task Returns_Some_From_FNone()
		{
			// Arrange
			var input = default(Maybe<string>);
			var value = Rnd.Str;
			var (fNoneAsync, fNoneSync) = Setup(M.Wrap(value));

			// Act
			var r0 = await input.OrElseAsync(fNoneAsync);
			var r1 = await input.AsTask().OrElseAsync(fNoneSync);
			var r2 = await input.AsTask().OrElseAsync(fNoneAsync);

			// Assert
			r0.AssertSome(value);
			r1.AssertSome(value);
			r2.AssertSome(value);
		}

		[Fact]
		public async Task Returns_None_From_FNone()
		{
			// Arrange
			var input = default(Maybe<string>);
			var (fNoneAsync, fNoneSync) = Setup(M.None);

			// Act
			var r0 = await input.OrElseAsync(fNoneAsync);
			var r1 = await input.AsTask().OrElseAsync(fNoneSync);
			var r2 = await input.AsTask().OrElseAsync(fNoneAsync);

			// Assert
			r0.AssertNone();
			r1.AssertNone();
			r2.AssertNone();
		}
	}

	public class With_Some
	{
		[Fact]
		public async Task Does_Not_Call_FNone()
		{
			// Arrange
			var input = M.Wrap(Rnd.Str);
			var (fNoneAsync, fNoneSync) = Setup(M.Wrap(Rnd.Str));

			// Act
			_ = await input.OrElseAsync(fNoneAsync);
			_ = await input.AsTask().OrElseAsync(fNoneSync);
			_ = await input.AsTask().OrElseAsync(fNoneAsync);

			// Assert
			await fNoneAsync.DidNotReceive().Invoke();
			fNoneSync.DidNotReceive().Invoke();
		}

		[Fact]
		public async Task Returns_Original_Value()
		{
			// Arrange
			var value = Rnd.Str;
			var input = M.Wrap(value);
			var (fNoneAsync, fNoneSync) = Setup(M.Wrap(Rnd.Str));

			// Act
			var r0 = await input.OrElseAsync(fNoneAsync);
			var r1 = await input.AsTask().OrElseAsync(fNoneSync);
			var r2 = await input.AsTask().OrElseAsync(fNoneAsync);

			// Assert
			r0.AssertSome(value);
			r1.AssertSome(value);
			r2.AssertSome(value);
		}
	}
}
