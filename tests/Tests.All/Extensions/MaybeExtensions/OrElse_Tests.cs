// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class OrElse_Tests
{
	public class With_None
	{
		[Fact]
		public void Calls_FNone()
		{
			// Arrange
			var input = default(Maybe<string>);
			var fNone = Substitute.For<Func<Maybe<string>>>();

			// Act
			_ = input.OrElse(fNone);

			// Assert
			fNone.Received().Invoke();
		}

		[Fact]
		public void Returns_Some_From_FNone()
		{
			// Arrange
			var input = default(Maybe<string>);
			var value = Rnd.Str;

			// Act
			var result = input.OrElse(() => M.Wrap(value));

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Returns_None_From_FNone()
		{
			// Arrange
			var input = default(Maybe<string>);

			// Act
			var result = input.OrElse(() => M.None);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Some
	{
		[Fact]
		public void Does_Not_Call_FNone()
		{
			// Arrange
			var input = M.Wrap(Rnd.Str);
			var fNone = Substitute.For<Func<Maybe<string>>>();

			// Act
			_ = input.OrElse(fNone);

			// Assert
			fNone.DidNotReceive().Invoke();
		}

		[Fact]
		public void Returns_Original_Value()
		{
			// Arrange
			var value = Rnd.Str;
			var input = M.Wrap(value);

			// Act
			var result = input.OrElse(() => M.Wrap(Rnd.Str));

			// Assert
			result.AssertSome(value);
		}
	}
}
