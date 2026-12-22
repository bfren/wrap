// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Ids;

namespace Wrap.Dapper.GuidIdTypeHandler_Tests;

public class Parse_Tests : Abstracts.Parse_Tests<Parse_Tests.TestGuidId, Guid, GuidIdTypeHandler<Parse_Tests.TestGuidId>>
{
	[Theory]
	[MemberData(nameof(Null_Or_Empty_Or_Invalid_Data))]
	public override void Test00_Null_Or_Empty_Or_Invalid_Input__Returns_Default(object input) =>
		Test00(input, Guid.Empty);

	[Theory]
	[InlineData("5da27e31-6f74-4256-a654-1075641324fe", null)]
	[InlineData(" 56f1fcf2-1fa4-4da4-9fc7-636afaf017f7 ", null)]
	[InlineData("582f6388075c4092a02e92842d9165a1", null)]
	[InlineData("12345678123456781234567812345678", null)] // only digits, but a valid Guid, so it must not throw
#pragma warning disable xUnit1026 // Theory methods should use all of their parameters
	public override void Test01_Valid_Input__Returns_Id(object input, Guid? expected) =>
		Test01(input, Guid.Parse);
#pragma warning restore xUnit1026 // Theory methods should use all of their parameters

	[Fact]
	public void Test02_Sixteen_Bytes__Returns_Id()
	{
		// Arrange
		var handler = new GuidIdTypeHandler<TestGuidId>();
		var value = Rnd.Guid;

		// Act
		var result = handler.Parse(value.ToByteArray());

		// Assert
		Assert.Equal(value, result.Value);
	}

	[Theory]
	[InlineData("12345")]
	[InlineData("42.5")]
	public void Test03_Numeric_Text__Throws_OverflowException(string input)
	{
		// Arrange
		var handler = new GuidIdTypeHandler<TestGuidId>();

		// Act
		var result = Record.Exception(() => handler.Parse(input));

		// Assert
		Assert.IsType<OverflowException>(result);
	}

	[Fact]
	public void Test04_Guid__Returns_Id()
	{
		// Arrange
		var handler = new GuidIdTypeHandler<TestGuidId>();
		var value = Rnd.Guid;

		// Act
		var r0 = handler.Parse(value);
		var r1 = handler.Parse(Guid.Empty);

		// Assert
		Assert.Equal(value, r0.Value);
		Assert.Equal(Guid.Empty, r1.Value);
	}

	[Fact]
	public void Test05_Guid__Allocates_Only_The_Id()
	{
		// Arrange
		var handler = new GuidIdTypeHandler<TestGuidId>();
		var value = Rnd.Guid;
		object boxed = value;

		// Act
		var expected = Measure(() => new TestGuidId { Value = value });
		var result = Measure(() => handler.Parse(boxed));

		// Assert - the handler runs once for every row, so it must not go through text (#341)
		Assert.Equal(expected, result);

		static long Measure(Func<TestGuidId> act)
		{
			// the first call allocates one-off objects
			_ = act();

			var before = GC.GetAllocatedBytesForCurrentThread();
			_ = act();
			return GC.GetAllocatedBytesForCurrentThread() - before;
		}
	}

	public sealed record class TestGuidId : GuidId<TestGuidId>;
}
