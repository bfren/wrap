// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap.F_Tests;

public class Format_Tests
{
	public class With_Invalid_Format_String
	{
		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public void Returns_Empty_String(string? input)
		{
			// Arrange

			// Act
			var result = F.Format(input!, Rnd.Int);

			// Assert
			Assert.Empty(result);
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public void Returns_Replace(string? input)
		{
			// Arrange
			var value = Rnd.Str;

			// Act
			var result = F.Format(input!, Rnd.Int, value);

			// Assert
			Assert.Equal(value, result);
		}
	}

	public class With_Numbered_Placeholders
	{
		public class With_Single_Value_Source
		{
			[Fact]
			public void Replaces_With_Value()
			{
				// Arrange
				var format = "{0}/";
				var value = Rnd.Guid;

				// Act
				var result = F.Format(format, value, string.Empty);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{value}/"), result);
			}
		}

		public class With_Object_Source
		{
			[Fact]
			public void Returns_Formatted_String_With_Unmatched_Placeholders()
			{
				// Arrange
				const string format = "{0} , {1} , {2}";
				var values = new { zero = Rnd.Int, one = Rnd.Int, two = Rnd.Int };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{values} , {{1}} , {{2}}"), result);
			}
		}

		public class With_Array_Source
		{
			[Fact]
			public void Replaces_With_Ordered_Values()
			{
				// Arrange
				const string format = "{0} , {1} , {2}";
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				var values = new[] { v0, v1, v2 };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{v0} , {v1} , {v2}"), result);
			}

			[Fact]
			public void Replaces_With_Unordered_Values()
			{
				// Arrange
				const string format = "{1} , {0} , {2}";
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				var values = new[] { v0, v1, v2 };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{v1} , {v0} , {v2}"), result);
			}

			[Fact]
			public void Replaces_Multiple_Values()
			{
				// Arrange
				const string format = "{1} , {0} , {2} , {0}";
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				var values = new[] { v0, v1, v2 };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{v1} , {v0} , {v2} , {v0}"), result);
			}

			[Fact]
			public void Replaces_With_Formatted_Values()
			{
				// Arrange
				const string format = "{0:00} , {1:0.00} , {2:0,000.0}";
				var v0 = Rnd.Int;
				var v1 = Rnd.Int;
				var v2 = Rnd.Int;
				var values = new[] { v0, v1, v2 };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{v0:00} , {v1:0.00} , {v2:0,000.0}"), result);
			}
		}
	}

	public class With_Named_Placeholders
	{
		public class With_Single_Value_Source
		{
			[Fact]
			public void Returns_Format()
			{
				// Arrange
				var format = "{bar}/";

				// Act
				var result = F.Format(format, Rnd.Lng, string.Empty);

				// Assert
				Assert.Equal(format, result);
			}
		}

		public class With_Object_Source
		{
			[Fact]
			public void Replaces_With_Values()
			{
				// Arrange
				const string format = "{zero} , {@one} , {two}";
				var zero = Rnd.Int;
				var one = Rnd.Int;
				var two = Rnd.Int;
				var values = new { one, two, zero };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{zero} , {one} , {two}"), result);
			}

			[Fact]
			public void Replaces_With_Formatted_Values()
			{
				// Arrange
				const string format = "{zero:00} , {one:0.00} , {two:0,000.0}";
				var zero = Rnd.Int;
				var one = Rnd.Int;
				var two = Rnd.Int;
				var values = new { one, two, zero };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{zero:00} , {one:0.00} , {two:0,000.0}"), result);
			}

			[Fact]
			public void Replaces_Multiple_Values()
			{
				// Arrange
				const string format = "{two} , {zero} , {@one} , {two} , {one}";
				var zero = Rnd.Int;
				var one = Rnd.Int;
				var two = Rnd.Int;
				var values = new { one, two, zero };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{two} , {zero} , {one} , {two} , {one}"), result);
			}

			[Fact]
			public void Properties_Differ_Only_By_Case__Does_Not_Throw()
			{
				// Arrange
				var lower = Rnd.Str;
				var upper = Rnd.Str;
				var values = new { name = lower, Name = upper };

				// Act
				var result = F.Format("{NAME}", values);

				// Assert
				Assert.Contains(result, new[] { lower, upper });
			}

			[Fact]
			public void Properties_Differ_Only_By_Case__Uses_Exact_Case_Match()
			{
				// Arrange
				var lower = Rnd.Str;
				var upper = Rnd.Str;
				var values = new { name = lower, Name = upper };

				// Act
				var r0 = F.Format("{name}", values);
				var r1 = F.Format("{Name}", values);

				// Assert
				Assert.Equal(lower, r0);
				Assert.Equal(upper, r1);
			}

			[Fact]
			public void Indexer__Leaves_Placeholder()
			{
				// Arrange
				var values = new List<int> { Rnd.Int };

				// Act
				var result = F.Format("{Item}", values);

				// Assert
				Assert.Equal("{Item}", result);
			}

			[Fact]
			public void Getter_Throws__Returns_Format_String()
			{
				// Arrange
				const string format = "{Value}";

				// Act
				var result = F.Format(format, new ThrowingGetter());

				// Assert
				Assert.Equal(format, result);
			}

			public sealed class ThrowingGetter
			{
				public string Value =>
					throw new InvalidOperationException();
			}
		}

		public class With_Array_Source
		{
			[Fact]
			public void Replaces_With_Values()
			{
				// Arrange
				const string format = "{zero} , {one} , {two:0.0}";
				var zero = Rnd.Int;
				var one = Rnd.Str;
				var two = (double)Rnd.Int;
				var values = new object[] { zero, one, two };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{zero} , {one} , {two:0.0}"), result);
			}

			[Fact]
			public void Replaces_With_Formatted_Values()
			{
				// Arrange
				const string format = "{zero:00} , {one:0.00} , {two:0,000.0}";
				var zero = Rnd.Int;
				var one = Rnd.Int;
				var two = Rnd.Int;
				var values = new object[] { zero, one, two };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{zero:00} , {one:0.00} , {two:0,000.0}"), result);
			}
		}
	}

	public class With_Mixed_Placeholders
	{
		public class With_Object_Source
		{
			[Fact]
			public void Returns_Formatted_String_With_Unmatched_Placeholders()
			{
				// Arrange
				const string format = "{zero} , {0} , {1}";
				var zero = Rnd.Int;
				var one = Rnd.Int;
				var two = Rnd.Int;
				var values = new { zero, one, two };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{zero} , {{0}} , {{1}}"), result);
			}

			[Fact]
			public void Number_First__Returns_Formatted_String_With_Unmatched_Placeholders()
			{
				// Arrange
				const string format = "{0} , {zero}";
				var zero = Rnd.Int;
				var values = new { zero };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{{0}} , {zero}"), result);
			}
		}

		public class With_Array_Source
		{
			// A number in a named message is text, as it always was with an object source (#365)
			[Fact]
			public void Name_First__Leaves_Numbers()
			{
				// Arrange
				const string format = "{zero} , {0} , {1}";
				var zero = Rnd.Int;
				var values = new[] { zero, Rnd.Int, Rnd.Int };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{zero} , {{0}} , {{1}}"), result);
			}

			[Fact]
			public void Number_First__Gives_First_Value_To_First_Name()
			{
				// Arrange
				const string format = "{0} , {one} , {1}";
				var one = Rnd.Int;
				var values = new[] { one, Rnd.Int, Rnd.Int };

				// Act
				var result = F.Format(format, values);

				// Assert
				Assert.Equal(string.Create(F.DisplayCulture, $"{{0}} , {one} , {{1}}"), result);
			}
		}
	}
}
