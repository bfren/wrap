// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.ResultExtensions_Tests;

public class GetSingle_Kind_Tests
{
	// asking for the wrong item type is a bug in the calling code (#379)
	[Fact]
	public void Incorrect_Type__Is_Unexpected() =>
		_ = R.Wrap(new[] { Rnd.Int }).GetSingle<int[], string>(null).AssertFailure().AssertKind(FailureKind.Unexpected);

	// only the app knows what an empty list or several values mean (#379)
	[Fact]
	public void Empty_Or_Multiple__Is_Unspecified()
	{
		// Act
		var r0 = R.Wrap(Array.Empty<int>()).GetSingle(x => x.Value<int>());
		var r1 = R.Wrap(new[] { Rnd.Int, Rnd.Int }).GetSingle(x => x.Value<int>());

		// Assert
		_ = r0.AssertFailure().AssertKind(FailureKind.Unspecified);
		_ = r1.AssertFailure().AssertKind(FailureKind.Unspecified);
	}
}
