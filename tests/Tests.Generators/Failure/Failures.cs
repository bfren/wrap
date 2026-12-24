// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Wrap.Logging;

namespace Wrap.Generators.FailureGenerator_Tests;

public static partial class Failures
{
	[Failure("User {UserId} was not found")]
	public static partial Failure NoLevel(int userId);

	[Failure("Value \"{Value}\" is not a C:\\ path", LogLevel.Error)]
	internal static partial Failure Escaped(string value);

	[Failure("Item {Id} was not found")]
	public static partial Failure Overload(int id);

	[Failure("Order {OrderId} was not found", Kind = nameof(FailureKind.NotFound))]
	public static partial Failure WithKind(int orderId);

	[Failure("Payload is too large", LogLevel.Information, Kind = "Merlin.PayloadTooLarge")]
	public static partial Failure WithCustomKind();

	[Failure("Item {Name} was not found")]
	public static partial Failure Overload(string name);

	[Failure("Names {Names} were not found")]
	public static partial Failure ArrayParameter(string[] names);

	[Failure("{Message} in {Context}")]
	public static partial Failure ParameterNames(string message, string context);

	[Failure("Is {Path} locked?")]
	public static partial Failure Question(string path);

	[Failure("Value {Value} is far too big!")]
	public static partial Failure Exclamation(int value);

	[Failure("Code must match [0-9]{{4}}")]
	public static partial Failure EscapedBraces();

	[Failure("Code must match [0-9]{{4}}")]
	public static partial Failure EscapedBracesWithException(Exception? ex);

	[Failure("Code {Code} must match [0-9]{{4}}")]
	public static partial Failure EscapedBracesWithValue(string code);

	[Failure("Item {Id} was not found..")]
	public static partial Failure ExtraStops(int id);

	[Failure("{Class} raised {Event}")]
	public static partial Failure KeywordParameters(string @class, int @event);

	// lower case because only keywords need '@': the generator must keep it on type and method names
#pragma warning disable IDE1006, CA1716 // Naming Styles, and names that match keywords
	public partial class @event
	{
		[Failure("Locked {Id}")]
		public static partial Failure @lock(int id);
	}
#pragma warning restore IDE1006, CA1716

	public partial interface IInInterface
	{
		[Failure("In interface")]
		public static partial Failure Nested();
	}

	public readonly partial union InUnion(int, string)
	{
		[Failure("In union")]
		public static partial Failure Nested();
	}

	public partial record struct InRecordStruct
	{
		[Failure("Nested")]
		public static partial Failure Nested();
	}

	public partial class InGeneric<T>
		where T : struct
	{
		[Failure("Bad {Value}")]
		public static partial Failure Bad(T value);
	}

	[Failure("From exception.")]
	public static partial Failure FromException(Exception ex);

	[Failure("Unable to read {Path}.")]
	public static partial Failure ExceptionFirst(Exception ex, string path);

	[Failure("Unable to read {Path}.")]
	public static partial Failure ExceptionLast(string path, Exception ex);

	[Failure("Unable to read {Path} on attempt {Attempt}.")]
	public static partial Failure ExceptionInMiddle(string path, Exception ex, int attempt);

	[Failure("Derived exception.")]
	public static partial Failure DerivedException(InvalidOperationException ex);

	[Failure("Nullable exception.")]
	public static partial Failure NullableException(Exception? ex);

	[Failure("Explicit level.", LogLevel.Information)]
	public static partial Failure ExceptionWithLevel(Exception ex);

	[Failure("Not an exception {Value}")]
	public static partial Failure NotAnException(string value);
}

public static partial class ConstrainedFailures<T>
	where T : Exception
{
	[Failure("Constrained exception.")]
	public static partial Failure FromConstrained(T ex);
}

// a nullable constraint made the generated R.Fail call fail with CS8631, so this class doesn't compile if that comes back
public static partial class NullableConstrainedFailures<T>
	where T : Exception?
{
	[Failure("Nullable constrained exception.")]
	public static partial Failure FromNullableConstrained(T ex);
}
