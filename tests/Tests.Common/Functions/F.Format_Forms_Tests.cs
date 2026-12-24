// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.F_Tests;

/// <summary>
/// One row per input form F.Format accepts, so a change to any one form shows its effect on all the others.
/// Expected values follow string.Format for numbered placeholders and Serilog message templates for named ones.
/// A message is either numbered or named: a number in a named message is text, whatever the source.
/// </summary>
public class Format_Forms_Tests
{
	[Theory]
	// numbered - matched by index
	[InlineData("{0} and {1}", "a and b", new object[] { "a", "b" })]
	[InlineData("{1} and {0}", "b and a", new object[] { "a", "b" })]
	[InlineData("{0} and {0}", "a and a", new object[] { "a", "b" })]
	[InlineData("{0} and {5}", "a and {5}", new object[] { "a" })]
	[InlineData("n={0:00}", "n=05", new object[] { 5 })]
	// named - matched by position
	[InlineData("{A} and {B}", "a and b", new object[] { "a", "b" })]
	[InlineData("{@A} and {B}", "a and b", new object[] { "a", "b" })]
	[InlineData("{A} and {B}", "a and {B}", new object[] { "a" })]
	[InlineData("n={A:00}", "n=05", new object[] { 5 })]
	// a null argument leaves its placeholder, and never reads a property of the argument array
	[InlineData("{A} has {Length}", "a has {Length}", new object?[] { "a", null })]
	[InlineData("{0} and {1}", "a and {1}", new object?[] { "a", null })]
	[InlineData("{0} and {5}", "{0} and {5}", new object?[] { null })]
	[InlineData("{1:000} of {0:000}", "007 of {0}", new object?[] { null, 7 })]
	// a list is written as its items
	[InlineData("{A} and {B}", "[1, 2] and b", new object?[] { new[] { 1, 2 }, "b" })]
	[InlineData("{0} and {1}", "[1, 2] and b", new object?[] { new[] { 1, 2 }, "b" })]
	[InlineData("{0} and {5}", "[1, 2] and {5}", new object?[] { new[] { 1, 2 } })]
	[InlineData("{A}", "[a, b]", new object?[] { new[] { "a", null, "b" } })]
	[InlineData("{A} and {B}", "[] and b", new object?[] { new int[0], "b" })]
	[InlineData("{0} and {1}", "[] and b", new object?[] { new int[0], "b" })]
	[InlineData("{A}", "[]", new object?[] { new string?[] { null } })]
	// alignment pads the value, and the next placeholder still gets its own value (#365)
	[InlineData("Total {Total,8} for {Name}", "Total       42 for Ann", new object[] { 42, "Ann" })]
	[InlineData("{A,3}|{B,-3}|", "  a|b  |", new object[] { "a", "b" })]
	[InlineData("{0,3}|{1,-3}|", "  a|b  |", new object[] { "a", "b" })]
	[InlineData("{A,8:0.00}|", "    1.50|", new object[] { 1.5 })]
	[InlineData("{A,2}|", "abc|", new object[] { "abc" })]
	[InlineData("{@A,3}|", "  a|", new object[] { "a" })]
	[InlineData("{A , -3 }|", "a  |", new object[] { "a" })]
	[InlineData("{0 , -3 }|", "a  |", new object[] { "a" })]
	[InlineData("{A,8}|{B}", "  [1, 2]|b", new object?[] { new[] { 1, 2 }, "b" })]
	[InlineData("{{A,3}} {{{B,3}}}", "{A,3} {  b}", new object[] { "b" })]
	// a placeholder with no value keeps its alignment
	[InlineData("{A,3} and {B}", "{A,3} and b", new object?[] { null, "b" })]
	[InlineData("{0,8}/{1}", "{0,8}/b", new object?[] { null, "b" })]
	[InlineData("{A} and {B,3}", "a and {B,3}", new object[] { "a" })]
	[InlineData("{0,3} and {5,3}", "  a and {5,3}", new object[] { "a" })]
	// a number in a named message is text and takes no value, so a regex is kept as it is (#365)
	[InlineData("{A} matches [a-z]{1,3} not {B}", "a matches [a-z]{1,3} not b", new object[] { "a", "b" })]
	[InlineData("{A} must match [0-9]{4} but was {B}", "a must match [0-9]{4} but was b", new object[] { "a", "b" })]
	[InlineData("[0-9]{4} is not {A}", "[0-9]{4} is not a", new object[] { "a", "b" })]
	[InlineData("{A} {@0:00} {{0}} {{{0}}}", "a {@0:00} {0} {{0}}", new object[] { "a", "b" })]
	// forms string.Format accepts, which numbered placeholders have always taken
	[InlineData("{0 }|{0:}|{00}", "a|a|a", new object[] { "a" })]
	[InlineData("{A }|{A:}|", "a|b|", new object[] { "a", "b" })]
	[InlineData("{0}}}|{{{0}", "a}|{a", new object[] { "a" })]
	// string.Format allows a width below 1,000,000, so anything longer is not an alignment
	[InlineData("{A,1000000} and {B}", "{A,1000000} and a", new object[] { "a", "b" })]
	// a hyphen or space is not valid in a name, so the braces are text and take no value (#365)
	[InlineData("{first-name} is not {Age}", "{first-name} is not 42", new object[] { 42 })]
	[InlineData("{first name} is not {Age}", "{first name} is not 42", new object[] { 42 })]
	[InlineData("{Name, please} is not {Age}", "{Name, please} is not 42", new object[] { 42 })]
	// escaped braces print one brace and take no argument
	[InlineData("{{0}}", "{0}", new object[] { 42 })]
	[InlineData("{{literal}} and {A}", "{literal} and 42", new object[] { 42 })]
	[InlineData("{{{A}}}", "{42}", new object[] { 42 })]
	// braces that are not placeholders are printed as they are
	[InlineData("rule {max=5} for {A}", "rule {max=5} for 42", new object[] { 42 })]
	[InlineData("rule {max=5} for {0}", "rule {max=5} for 42", new object[] { 42 })]
	[InlineData("a { b {A}", "a { b 42", new object[] { 42 })]
	[InlineData("a } b {A}", "a } b 42", new object[] { 42 })]
	[InlineData("{{ and }} around {A}", "{ and } around 42", new object[] { 42 })]
	[InlineData("{A:x{}|", "{A:x{}|", new object[] { "a" })]
	// braces are read from left to right, as string.Format does, so one that is left over is text (#365)
	[InlineData("{{Id:{0}}}", "{Id:5}", new object[] { 5 })]
	[InlineData("{{Id: {0}, Name: {1}}}", "{Id: 5, Name: x}", new object[] { 5, "x" })]
	[InlineData("{{Id:{A}}}", "{Id:5}", new object[] { 5 })]
	[InlineData("{A} sent {Body: {B}}", "42 sent {Body: x}", new object[] { 42, "x" })]
	[InlineData("{\"id\":{Id}}", "{\"id\":5}", new object[] { 5 })]
	[InlineData("{{{A}} and {B}", "{42} and 43", new object[] { 42, 43 })]
	[InlineData("{{A} and {B}", "{A} and 42", new object[] { 42 })]
	// two closing braces are always one escaped brace, even with none opened
	[InlineData("{A {B {Id}}}", "{A {B 5}", new object[] { 5 })]
	// a number too big for an index is still a number, so it doesn't make the message named (#365)
	[InlineData("{0} is over {99999999999}", "5 is over {99999999999}", new object[] { 5 })]
	[InlineData("{0} is over {2147483647}", "5 is over {2147483647}", new object[] { 5 })]
	[InlineData("{A} is over {99999999999}", "5 is over {99999999999}", new object[] { 5, 6 })]
	[InlineData("{1st} then {2nd}", "a then b", new object[] { "a", "b" })]
	// unsupported or invalid input returns the format string unchanged
	[InlineData("{A,3:Q}|", "{A,3:Q}|", new object[] { 5 })]
	[InlineData("n={A:Q}", "n={A:Q}", new object[] { 5 })]
	public void Array_Source(string format, string expected, object?[] args)
	{
		// Arrange

		// Act
		var result = F.Format(format, args);

		// Assert
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData("{Name} has {Count}", "n has 5")]
	[InlineData("{name} has {count}", "n has 5")]
	[InlineData("n={Count:000}", "n=005")]
	[InlineData("{Missing} and {Name}", "{Missing} and n")]
	[InlineData("{Name,3}|{Count,-3:00}|", "  n|05 |")]
	[InlineData("{Missing,3} and {Name}", "{Missing,3} and n")]
	[InlineData("{0}", "thing")]
	[InlineData("{{Name}} is {Name}", "{Name} is n")]
	[InlineData("{a=1} {Name}", "{a=1} n")]
	[InlineData("{0} {4:00} {Name}", "{0} {4:00} n")]
	[InlineData("{1}", "{1}")]
	public void Object_Source(string format, string expected)
	{
		// Arrange
		var source = new Thing("n", 5);

		// Act
		var result = F.Format(format, source);

		// Assert
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData("{0}/", "42/")]
	[InlineData("{0} {1}", "42 {1}")]
	[InlineData("{0,4}|{1,4}", "  42|{1,4}")]
	[InlineData("{bar}/", "{bar}/")]
	[InlineData("{{0}} {0}", "{0} 42")]
	public void Single_Value_Source(string format, string expected)
	{
		// Arrange

		// Act
		var result = F.Format(format, 42);

		// Assert
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData("{Name} has {Counts}", "{Name} has [1, 2]")]
	[InlineData("{Missing}", "{Missing}")]
	public void Object_Source_With_Null_And_List(string format, string expected)
	{
		// Arrange
		var source = new { Name = (string?)null, Counts = new List<int> { 1, 2 } };

		// Act
		var result = F.Format(format, source);

		// Assert
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Array_Source__Is_Not_Changed()
	{
		// Arrange
		var list = new List<int> { 1, 2 };
		var args = new object?[] { list, null };

		// Act
		var result = F.Format("{0} and {1}", args);

		// Assert
		Assert.Equal("[1, 2] and {1}", result);
		Assert.Same(list, args[0]);
		Assert.Null(args[1]);
	}

	// Array.CopyTo throws for an array with more than one dimension (#319)
	[Fact]
	public void Multi_Dimensional_Array_Source__Uses_Values_Row_By_Row()
	{
		// Arrange
		var source = new[,] { { 1, 2 }, { 3, 4 } };

		// Act
		var numbered = F.Format("{0}, {1}, {2} and {3}", source);
		var named = F.Format("{A}, {B}, {C} and {D}", source);

		// Assert
		Assert.Equal("1, 2, 3 and 4", numbered);
		Assert.Equal("1, 2, 3 and 4", named);
	}

	[Theory]
	[InlineData("{0} is bad")]
	[InlineData("{A} is bad")]
	public void List_Throws_When_Read__Returns_Format_String(string format)
	{
		// Arrange
		var list = Enumerable.Range(0, 1).Select<int, int>(_ => throw new InvalidOperationException());

		// Act
		var result = F.Format(format, new object[] { list });

		// Assert
		Assert.Equal(format, result);
	}

	[Fact]
	public void List_Source()
	{
		// Arrange
		var source = new List<int> { 1, 2 };

		// Act
		var result = F.Format("{0}", source);

		// Assert
		Assert.Equal("[1, 2]", result);
	}

	public sealed record class Thing(string Name, int Count)
	{
		public override string ToString() =>
			"thing";
	}
}
