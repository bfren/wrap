// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.Extensions.EnumerableExtensions_Tests;

public class AggregateOrNone_Tests
{
	public class With_Empty_List
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var list = Array.Empty<int>();

			// Act
			var result = list.AggregateOrNone((a, b) => a + b);

			// Assert
			result.AssertNone();
		}

		[Fact]
		public void Does_Not_Call_F()
		{
			// Arrange
			var list = Array.Empty<int>();
			var f = Substitute.For<Func<int, int, int>>();

			// Act
			_ = list.AggregateOrNone(f);

			// Assert
			f.DidNotReceiveWithAnyArgs().Invoke(default, default);
		}
	}

	public class With_Single_Value
	{
		[Fact]
		public void Returns_Value__Does_Not_Call_F()
		{
			// Arrange
			var value = Rnd.Int;
			var list = new[] { value };
			var f = Substitute.For<Func<int, int, int>>();

			// Act
			var result = list.AggregateOrNone(f);

			// Assert
			result.AssertSome(value);
			f.DidNotReceiveWithAnyArgs().Invoke(default, default);
		}
	}

	public class With_Values
	{
		[Fact]
		public void Combines_Values_From_First_To_Last()
		{
			// Arrange
			var list = new[] { Rnd.Str, Rnd.Str, Rnd.Str, Rnd.Str };

			// Act
			var result = list.AggregateOrNone((a, b) => a + b);

			// Assert
			result.AssertSome(string.Concat(list));
		}

		[Fact]
		public void Reads_List_Once()
		{
			// Arrange
			var list = Substitute.For<IEnumerable<int>>();
			list.GetEnumerator().Returns(_ => ((IEnumerable<int>)[1, 2, 3]).GetEnumerator());

			// Act
			var result = list.AggregateOrNone((a, b) => a + b);

			// Assert
			result.AssertSome(6);
			list.Received(1).GetEnumerator();
		}
	}

	public class With_Null_First_Value
	{
		[Fact]
		public void Passes_Null_To_F_With_Next_Value()
		{
			// Arrange
			var v0 = Rnd.Str;
			var v1 = Rnd.Str;
			var list = new[] { null, v0 };
			var f = Substitute.For<Func<string?, string?, string?>>();
			f.Invoke(null, v0).Returns(v1);

			// Act
			var result = list.AggregateOrNone(f);

			// Assert
			result.AssertSome(v1);
			f.Received(1).Invoke(null, v0);
		}

		[Fact]
		public void Only_Value__Returns_None()
		{
			// Arrange
			var list = new string?[] { null };

			// Act
			var result = list.AggregateOrNone((a, b) => a + b);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Null_Later_Value
	{
		[Fact]
		public void Passes_Null_To_F()
		{
			// Arrange
			var v0 = Rnd.Str;
			var list = new[] { v0, null };
			var f = Substitute.For<Func<string?, string?, string?>>();
			f.Invoke(v0, null).Returns(v0);

			// Act
			var result = list.AggregateOrNone(f);

			// Assert
			result.AssertSome(v0);
			f.Received(1).Invoke(v0, null);
		}

		[Fact]
		public void Does_Not_Start_Again__Returns_None_As_Linq_Returns_Null()
		{
			// Arrange
			var list = new int?[] { Rnd.Int, null, Rnd.Int };

			// Act
			var result = list.AggregateOrNone((a, b) => a + b);

			// Assert
			Assert.Null(list.Aggregate((a, b) => a + b));
			result.AssertNone();
		}
	}

	public class When_F_Returns_Null
	{
		[Fact]
		public void Passes_Null_To_F_With_Next_Value()
		{
			// Arrange
			var v0 = Rnd.Str;
			var v1 = Rnd.Str;
			var v2 = Rnd.Str;
			var v3 = Rnd.Str;
			var list = new string?[] { v0, v1, v2 };
			var f = Substitute.For<Func<string?, string?, string?>>();
			f.Invoke(v0, v1).Returns((string?)null);
			f.Invoke(null, v2).Returns(v3);

			// Act
			var result = list.AggregateOrNone(f);

			// Assert
			result.AssertSome(v3);
			f.Received(1).Invoke(null, v2);
		}

		[Fact]
		public void For_Last_Value__Returns_None()
		{
			// Arrange
			var list = new string?[] { Rnd.Str, Rnd.Str };

			// Act
			var result = list.AggregateOrNone((_, _) => null);

			// Assert
			result.AssertNone();
		}
	}
}
