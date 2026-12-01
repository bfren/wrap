// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.MaybeExtensions_Tests;

public class Transpose_Tests
{
	[Fact]
	public async Task With_None_Returns_Ok_None()
	{
		// Arrange
		var input = default(Maybe<Result<int>>);

		// Act
		var r0 = input.Transpose();
		var r1 = await input.AsTask().TransposeAsync();

		// Assert
		r0.AssertOk().AssertNone();
		r1.AssertOk().AssertNone();
	}

	[Fact]
	public async Task With_Some_Ok_Returns_Ok_Some()
	{
		// Arrange
		var value = Rnd.Int;
		var input = M.Wrap(R.Wrap(value));

		// Act
		var r0 = input.Transpose();
		var r1 = await input.AsTask().TransposeAsync();

		// Assert
		r0.AssertOk().AssertSome(value);
		r1.AssertOk().AssertSome(value);
	}

	[Fact]
	public async Task With_Some_Failure_Returns_Failure()
	{
		// Arrange
		var message = Rnd.Str;
		var input = M.Wrap(R.Fail<int>(message));

		// Act
		var r0 = input.Transpose();
		var r1 = await input.AsTask().TransposeAsync();

		// Assert
		r0.AssertFailure(message);
		r1.AssertFailure(message);
	}
}
