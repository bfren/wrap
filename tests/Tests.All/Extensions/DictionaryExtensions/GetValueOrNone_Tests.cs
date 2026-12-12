// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Dynamic;

namespace Wrap.Extensions.DictionaryExtensions_Tests;

public class GetValueOrNone_Tests
{
	public class With_Key_Not_Found
	{
		[Fact]
		public void Returns_None()
		{
			// Arrange
			var dict = new Dictionary<string, int> { [Rnd.Str] = Rnd.Int };
			var key = Rnd.Str;

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Key_Found
	{
		[Fact]
		public void Returns_Some_With_Value()
		{
			// Arrange
			var key = Rnd.Str;
			var value = Rnd.Int;
			var dict = new Dictionary<string, int> { [key] = value };

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Value_Is_Null__Returns_None()
		{
			// Arrange
			var key = Rnd.Str;
			var dict = new Dictionary<string, string?> { [key] = null };

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Read_Only_Dictionary
	{
		[Fact]
		public void Key_Found__Returns_Some_With_Value()
		{
			// Arrange
			var key = Rnd.Str;
			var value = Rnd.Int;
			IReadOnlyDictionary<string, int> dict = new Dictionary<string, int> { [key] = value };

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Key_Not_Found__Returns_None()
		{
			// Arrange
			IReadOnlyDictionary<string, int> dict = new Dictionary<string, int> { [Rnd.Str] = Rnd.Int };

			// Act
			var result = dict.GetValueOrNone(Rnd.Str);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Frozen_Dictionary
	{
		[Fact]
		public void Key_Found__Returns_Some_With_Value()
		{
			// Arrange
			var key = Rnd.Str;
			var value = Rnd.Int;
			var dict = new Dictionary<string, int> { [key] = value }.ToFrozenDictionary();

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Key_Not_Found__Returns_None()
		{
			// Arrange
			var dict = new Dictionary<string, int> { [Rnd.Str] = Rnd.Int }.ToFrozenDictionary();

			// Act
			var result = dict.GetValueOrNone(Rnd.Str);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Immutable_Dictionary
	{
		[Fact]
		public void Key_Found__Returns_Some_With_Value()
		{
			// Arrange
			var key = Rnd.Str;
			var value = Rnd.Int;
			var dict = ImmutableDictionary<string, int>.Empty.Add(key, value);

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Key_Not_Found__Returns_None()
		{
			// Arrange
			var dict = ImmutableDictionary<string, int>.Empty.Add(Rnd.Str, Rnd.Int);

			// Act
			var result = dict.GetValueOrNone(Rnd.Str);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Writable_Dictionary_Interface
	{
		[Fact]
		public void Key_Found__Returns_Some_With_Value()
		{
			// Arrange
			var key = Rnd.Str;
			var value = Rnd.Int;
			IDictionary<string, int> dict = new Dictionary<string, int> { [key] = value };

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Key_Not_Found__Returns_None()
		{
			// Arrange
			IDictionary<string, int> dict = new Dictionary<string, int> { [Rnd.Str] = Rnd.Int };

			// Act
			var result = dict.GetValueOrNone(Rnd.Str);

			// Assert
			result.AssertNone();
		}
	}

	public class With_Type_That_Is_Only_A_Writable_Dictionary
	{
		[Fact]
		public void Key_Found__Returns_Some_With_Value()
		{
			// Arrange
			var key = Rnd.Str;
			var value = Rnd.Int;
			var dict = new ExpandoObject();
			((IDictionary<string, object?>)dict)[key] = value;

			// Act
			var result = dict.GetValueOrNone(key);

			// Assert
			result.AssertSome(value);
		}

		[Fact]
		public void Key_Not_Found__Returns_None()
		{
			// Arrange
			var dict = new ExpandoObject();

			// Act
			var result = dict.GetValueOrNone(Rnd.Str);

			// Assert
			result.AssertNone();
		}
	}
}
