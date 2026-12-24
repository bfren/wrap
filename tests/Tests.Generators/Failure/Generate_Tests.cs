// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Logging;

namespace Wrap.Generators.FailureGenerator_Tests;

public class Generate_Tests
{
	[Fact]
	public void Without_Level__Uses_Default_Failure_Level()
	{
		// Arrange

		// Act
		var result = Failures.NoLevel(Rnd.Int);

		// Assert
		Assert.Equal(LogLevel.Warning, result.Level);
	}

	[Fact]
	public void With_Level__Uses_Level()
	{
		// Arrange

		// Act
		var result = Failures.Escaped(Rnd.Str);

		// Assert
		Assert.Equal(LogLevel.Error, result.Level);
	}

	[Fact]
	public void Without_Kind__Uses_Unspecified()
	{
		// Arrange

		// Act
		var result = Failures.NoLevel(Rnd.Int);

		// Assert
		Assert.Equal(FailureKind.Unspecified, result.Kind);
	}

	[Fact]
	public void With_Kind__Uses_Kind()
	{
		// Arrange

		// Act
		var result = Failures.WithKind(Rnd.Int);

		// Assert
		Assert.Equal(FailureKind.NotFound, result.Kind);
	}

	[Fact]
	public void With_Custom_Kind_And_Level__Uses_Both()
	{
		// Arrange

		// Act
		var result = Failures.WithCustomKind();

		// Assert
		Assert.Equal(new FailureKind("Merlin.PayloadTooLarge"), result.Kind);
		Assert.Equal(LogLevel.Information, result.Level);
	}

	[Fact]
	public void Keeps_Message_Template_And_Passes_Args()
	{
		// Arrange
		var userId = Rnd.Int;

		// Act
		var result = Failures.NoLevel(userId);

		// Assert
		Assert.Equal("User {UserId} was not found.", result.Message);
		Assert.Equal([userId], result.Args);
	}

	[Fact]
	public void Message_Ending_In_Question_Or_Exclamation_Mark__Gets_No_Full_Stop()
	{
		// Arrange

		// Act
		var question = Failures.Question(Rnd.Str);
		var exclamation = Failures.Exclamation(Rnd.Int);

		// Assert
		Assert.Equal("Is {Path} locked?", question.Message);
		Assert.Equal("Value {Value} is far too big!", exclamation.Message);
	}

	[Fact]
	public void Message_Ending_In_Full_Stops__Ends_In_One()
	{
		// Arrange

		// Act
		var result = Failures.ExtraStops(Rnd.Int);

		// Assert
		Assert.Equal("Item {Id} was not found.", result.Message);
	}

	[Fact]
	public void Escapes_Quotes_And_Backslashes_In_Message()
	{
		// Arrange

		// Act
		var result = Failures.Escaped(Rnd.Str);

		// Assert
		Assert.Equal("Value \"{Value}\" is not a C:\\ path.", result.Message);
	}

	// F.Format returns a message with no values as it is, so the generator has to unescape the braces (#365)
	[Fact]
	public void No_Values__Unescapes_Braces()
	{
		// Arrange
		const string expected = "Code must match [0-9]{4}.";

		// Act
		var plain = Failures.EscapedBraces();
		var withException = Failures.EscapedBracesWithException(new InvalidOperationException());
		var withNull = Failures.EscapedBracesWithException(null);

		// Assert
		Assert.Equal(expected, plain.ToString());
		Assert.Equal(expected, withException.ToString());
		Assert.Equal(expected, withNull.ToString());
	}

	[Fact]
	public void With_Values__Keeps_Escaped_Braces_In_Template()
	{
		// Arrange

		// Act
		var result = Failures.EscapedBracesWithValue("abc");

		// Assert
		Assert.Equal("Code {Code} must match [0-9]{{4}}.", result.Message);
		Assert.Equal("Code abc must match [0-9]{4}.", result.ToString());
	}

	[Fact]
	public void Sets_Context()
	{
		// Arrange

		// Act
		var result = Failures.InRecordStruct.Nested();

		// Assert
		Assert.Equal("InRecordStruct.Nested()", result.Context);
	}

	[Fact]
	public void In_Interface__Generates_Method()
	{
		// Arrange

		// Act
		var result = Failures.IInInterface.Nested();

		// Assert
		Assert.Equal("In interface.", result.Message);
		Assert.Equal("IInInterface.Nested()", result.Context);
	}

	[Fact]
	public void In_Union__Generates_Method()
	{
		// Arrange

		// Act
		var result = Failures.InUnion.Nested();

		// Assert
		Assert.Equal("In union.", result.Message);
		Assert.Equal("InUnion.Nested()", result.Context);
	}

	[Fact]
	public void Overloads__Each_Get_Their_Own_Message()
	{
		// Arrange

		// Act
		var byId = Failures.Overload(Rnd.Int);
		var byName = Failures.Overload(Rnd.Str);

		// Assert
		Assert.Equal("Item {Id} was not found.", byId.Message);
		Assert.Equal("Item {Name} was not found.", byName.Message);
	}

	[Fact]
	public void Single_Array_Parameter__Is_One_Arg()
	{
		// Arrange
		string[] names = [Rnd.Str, Rnd.Str, Rnd.Str];

		// Act
		var result = Failures.ArrayParameter(names);

		// Assert
		var arg = Assert.Single(result.Args);
		Assert.Same(names, arg);
	}

	[Fact]
	public void Parameters_Named_Message_And_Context__Are_Args()
	{
		// Arrange
		var (message, context) = (Rnd.Str, Rnd.Str);

		// Act
		var result = Failures.ParameterNames(message, context);

		// Assert
		Assert.Equal([message, context], result.Args);
		Assert.Equal("{Message} in {Context}.", result.Message);
		Assert.Equal("Failures.ParameterNames()", result.Context);
	}

	[Fact]
	public void Parameters_Named_With_Keywords__Are_Args()
	{
		// Arrange
		var (@class, @event) = (Rnd.Str, Rnd.Int);

		// Act
		var result = Failures.KeywordParameters(@class, @event);

		// Assert
		Assert.Equal([@class, @event], result.Args);
	}

	[Fact]
	public void Type_And_Method_Named_With_Keywords__Generates_Method()
	{
		// Arrange
		var id = Rnd.Int;

		// Act
		var result = Failures.@event.@lock(id);

		// Assert
		Assert.Equal([id], result.Args);
		Assert.Equal("event.lock()", result.Context);
	}

	[Fact]
	public void In_Generic_Type__Generates_Method()
	{
		// Arrange
		var value = Rnd.Int;

		// Act
		var result = Failures.InGeneric<int>.Bad(value);

		// Assert
		Assert.Equal([value], result.Args);
		Assert.Equal("InGeneric.Bad()", result.Context);
	}

	[Fact]
	public void In_Global_Namespace__Generates_Method()
	{
		// Arrange

		// Act
		var result = GlobalFailures.Global();

		// Assert
		Assert.Equal("Global.", result.Message);
		Assert.Equal("GlobalFailures.Global()", result.Context);
	}

	[Fact]
	public void Exception_Only__Sets_Exception_And_Error_Level()
	{
		// Arrange
		var ex = new InvalidOperationException(Rnd.Str);

		// Act
		var result = Failures.FromException(ex);

		// Assert
		Assert.Equal("From exception.", result.Message);
		Assert.Empty(result.Args);
		Assert.Same(ex, result.Exception);
		Assert.Equal(LogLevel.Error, result.Level);
		Assert.Equal("Failures.FromException()", result.Context);
	}

	[Fact]
	public void Exception_First__Is_Not_An_Arg()
	{
		// Arrange
		var (ex, path) = (new Exception(Rnd.Str), Rnd.Str);

		// Act
		var result = Failures.ExceptionFirst(ex, path);

		// Assert
		Assert.Equal([path], result.Args);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void Exception_Last__Is_Not_An_Arg()
	{
		// Arrange
		var (ex, path) = (new Exception(Rnd.Str), Rnd.Str);

		// Act
		var result = Failures.ExceptionLast(path, ex);

		// Assert
		Assert.Equal([path], result.Args);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void Exception_In_Middle__Is_Not_An_Arg()
	{
		// Arrange
		var (ex, path, attempt) = (new Exception(Rnd.Str), Rnd.Str, Rnd.Int);

		// Act
		var result = Failures.ExceptionInMiddle(path, ex, attempt);

		// Assert
		Assert.Equal([path, attempt], result.Args);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void Derived_Exception__Is_The_Exception()
	{
		// Arrange
		var ex = new InvalidOperationException(Rnd.Str);

		// Act
		var result = Failures.DerivedException(ex);

		// Assert
		Assert.Same(ex, result.Exception);
		Assert.Equal(LogLevel.Error, result.Level);
	}

	[Fact]
	public void Nullable_Exception_Null__Is_A_Message_Failure()
	{
		// Arrange

		// Act
		var result = Failures.NullableException(null);

		// Assert
		Assert.Equal("Nullable exception.", result.Message);
		Assert.Null(result.Exception);
		Assert.Equal(LogLevel.Warning, result.Level);
		Assert.Equal(FailureKind.Unspecified, result.Kind);
	}

	[Fact]
	public void Exception_With_Explicit_Level__Uses_Level()
	{
		// Arrange
		var ex = new Exception(Rnd.Str);

		// Act
		var result = Failures.ExceptionWithLevel(ex);

		// Assert
		Assert.Same(ex, result.Exception);
		Assert.Equal(LogLevel.Information, result.Level);
	}

	[Fact]
	public void Constrained_Type_Parameter__Is_The_Exception()
	{
		// Arrange
		var ex = new ArgumentException(Rnd.Str);

		// Act
		var result = ConstrainedFailures<ArgumentException>.FromConstrained(ex);

		// Assert
		Assert.Same(ex, result.Exception);
		Assert.Equal(LogLevel.Error, result.Level);
	}

	[Fact]
	public void Nullable_Constrained_Type_Parameter__Is_The_Exception()
	{
		// Arrange
		var ex = new ArgumentException(Rnd.Str);

		// Act
		var withException = NullableConstrainedFailures<ArgumentException>.FromNullableConstrained(ex);
		var withNull = NullableConstrainedFailures<ArgumentException?>.FromNullableConstrained(null);

		// Assert
		Assert.Same(ex, withException.Exception);
		Assert.Equal(LogLevel.Error, withException.Level);
		Assert.Null(withNull.Exception);
		Assert.Equal("Nullable constrained exception.", withNull.Message);
	}

	[Fact]
	public void Exception_Failure__Matches_R_Fail_Apart_From_Context()
	{
		// Arrange
		var (ex, path) = (new TimeoutException(Rnd.Str), Rnd.Str);

		// Act
		var generated = Failures.ExceptionFirst(ex, path);
		var manual = R.Fail(ex).WithMessage("Unable to read {Path}.", path);

		// Assert
		Assert.Equal(manual.Message, generated.Message);
		Assert.Equal(manual.Args, generated.Args);
		Assert.Equal(manual.Level, generated.Level);
		Assert.Equal(FailureKind.Timeout, generated.Kind);
		Assert.Same(manual.Exception, generated.Exception);
	}

	[Fact]
	public void Non_Exception_Parameter__Is_Still_An_Arg()
	{
		// Arrange
		var value = Rnd.Str;

		// Act
		var result = Failures.NotAnException(value);

		// Assert
		Assert.Equal([value], result.Args);
		Assert.Null(result.Exception);
		Assert.Equal(LogLevel.Warning, result.Level);
	}
}
