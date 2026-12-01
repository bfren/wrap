// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class Transpose_Tests
{
	[Fact]
	public async Task With_Ok_None_Returns_None()
	{
		// Arrange
		var input = R.Wrap(default(Maybe<int>));

		// Act
		var r0 = input.Transpose();
		var r1 = await input.AsTask().TransposeAsync();

		// Assert
		r0.AssertNone();
		r1.AssertNone();
	}

	[Fact]
	public async Task With_Ok_Some_Returns_Some_Ok()
	{
		// Arrange
		var value = Rnd.Int;
		var input = R.Wrap(M.Wrap(value));

		// Act
		var r0 = input.Transpose();
		var r1 = await input.AsTask().TransposeAsync();

		// Assert
		r0.AssertSome().AssertOk(value);
		r1.AssertSome().AssertOk(value);
	}

	[Fact]
	public async Task With_Failure_Returns_Some_Failure()
	{
		// Arrange
		var message = Rnd.Str;
		var input = R.Fail<Maybe<int>>(message);

		// Act
		var r0 = input.Transpose();
		var r1 = await input.AsTask().TransposeAsync();

		// Assert
		r0.AssertSome().AssertFailure(message);
		r1.AssertSome().AssertFailure(message);
	}
}
