// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Result_Tests;

// both mean a bug in the calling code, so the kind says so (#379)
public class Failure_Kind_Tests
{
	[Fact]
	public void Default_Result__Is_Unexpected() =>
		_ = default(Result<int>).AssertFailure().AssertKind(FailureKind.Unexpected);

	[Fact]
	public void Null_Value__Is_Unexpected()
	{
		// Arrange
		string? value = null;

		// Act
		var r0 = R.Wrap(value!);
		Result<string> r1 = value!;
		Result<string> r2 = new Ok<string>(value!);

		// Assert
		_ = r0.AssertFailure().AssertKind(FailureKind.Unexpected);
		_ = r1.AssertFailure().AssertKind(FailureKind.Unexpected);
		_ = r2.AssertFailure().AssertKind(FailureKind.Unexpected);
	}

	[Fact]
	public void Null_Monad__Is_Unexpected()
	{
		// Arrange
		Monad<string>? monad = null;

		// Act
		Result<string> result = monad!;

		// Assert
		_ = result.AssertFailure().AssertKind(FailureKind.Unexpected);
	}
}
