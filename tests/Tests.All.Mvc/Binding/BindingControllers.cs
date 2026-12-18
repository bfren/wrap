// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Wrap.Extensions;
using Wrap.Ids;

namespace Wrap.Mvc.Binding_Tests;

/// <summary>
/// One action for each place a value can be bound. Each controller below binds the same forms to a different type.
/// </summary>
/// <typeparam name="T">Type to bind.</typeparam>
public abstract class BindingController<T> : ControllerBase
{
	[HttpPost("property")]
	public string Property([FromForm] Model<T> model) =>
		Show(model.Value);

	[HttpPost("record")]
	public string Record([FromForm] RecordModel<T> model) =>
		Show(model.Value);

	[HttpPost("required")]
	public string Required([FromForm] RequiredModel<T> model) =>
		Show(model.Value);

	[HttpPost("list")]
	public string List([FromForm] ListModel<T> model) =>
		ShowAll(model.Values);

	[HttpPost("array")]
	public string Array([FromForm] ArrayModel<T> model) =>
		ShowAll(model.Values);

	[HttpPost("rows")]
	public string Rows([FromForm] ListModel<Model<T>> model) =>
		ShowAll(model.Values.Select(x => x.Value));

	[HttpPost("dictionary")]
	public string Dictionary([FromForm] DictionaryModel<T> model) =>
		Show(string.Join(",", model.Values.OrderBy(x => x.Key).Select(x => $"{x.Key}={Text(x.Value)}")));

	// null and None both show as '-', as they mean the same here
	protected string Show(object? value) =>
		$"[{Text(value)}] {(ModelState.IsValid ? "valid" : "invalid")}";

	private string ShowAll(IEnumerable<T> values) =>
		Show(string.Join(",", values.Select(x => Text(x))));

	private static string Text(object? value) =>
		value switch
		{
			null =>
				"-",

			Maybe<int> x =>
				x.Match(fNone: () => "-", fSome: y => Text(y)),

			IMonad x =>
				Text(x.Value),

			Custom x =>
				Text(x.Value),

			_ =>
				Convert.ToString(value, CultureInfo.InvariantCulture)!
		};
}

// These actions are on each controller because MVC needs the real type to know whether null is allowed

[Route("nullable-int")]
public class NullableIntController : BindingController<int?>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] int? value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] int? value) =>
		Show(value);

	[HttpGet("header")]
	public string Header([FromHeader(Name = "X-Value")] int? value) =>
		Show(value);

	[HttpPost("body")]
	public string Body([FromBody] int? value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] NullableIntModel model) =>
		Show(model.Value);
}

[Route("string")]
public class StringController : BindingController<string>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] string value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] string value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] StringModel model) =>
		Show(model.Value);
}

[Route("maybe")]
public class MaybeController : BindingController<Maybe<int>>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] Maybe<int> value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] Maybe<int> value) =>
		Show(value);

	[HttpPost("body")]
	public string Body([FromBody] Maybe<int> value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] MaybeModel model) =>
		Show(model.Value);
}

[Route("nullable-id")]
public class NullableIdController : BindingController<TestId?>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] TestId? value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] TestId? value) =>
		Show(value);

	[HttpGet("header")]
	public string Header([FromHeader(Name = "X-Value")] TestId? value) =>
		Show(value);

	[HttpPost("body")]
	public string Body([FromBody] TestId? value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] NullableIdModel model) =>
		Show(model.Value);
}

[Route("id")]
public class IdController : BindingController<TestId>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] TestId value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] TestId value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] IdModel model) =>
		Show(model.Value);
}

[Route("int")]
public class IntController : BindingController<int>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] int value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] int value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] IntModel model) =>
		Show(model.Value);
}

[Route("struct")]
public class StructController : BindingController<TestStruct>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] TestStruct value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] TestStruct value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] StructModel model) =>
		Show(model.Value);
}

[Route("custom")]
public class CustomController : BindingController<Custom>
{
	[HttpPost("parameter")]
	public string Parameter([FromForm] Custom value) =>
		Show(value);

	[HttpGet("query")]
	public string Query([FromQuery] Custom value) =>
		Show(value);

	[HttpPost("initialised")]
	public string Initialised([FromForm] CustomModel model) =>
		Show(model.Value);
}

/// <summary>
/// <c>[ApiController]</c> returns a 400 when ModelState is invalid, without running the action.
/// </summary>
[ApiController]
[Route("api")]
public class ApiBindingController : ControllerBase
{
	[HttpPost("maybe")]
	public string Maybe([FromForm] Maybe<int> value) =>
		value.Match(fNone: () => "None", fSome: _ => "Some");

	[HttpPost("nullable-id")]
	public string NullableId([FromForm] TestId? value) =>
		value is null ? "null" : "ID";

	[HttpPost("id")]
	public string Id([FromForm] TestId value) =>
		value is null ? "null" : "ID";
}

public sealed record class TestId : IntId<TestId>;

public readonly record struct TestStruct(int Value) : IMonad<TestStruct, int>;

public readonly record struct Custom(int Value);

/// <summary>
/// A binder of the app's own, which can't override the internal members of <see cref="WrapModelBinder{TValue}"/>.
/// </summary>
public sealed class CustomBinder : WrapModelBinder<int>
{
	public override object Wrap(int value) =>
		new Custom(value);
}

public sealed class CustomBinderProvider : IModelBinderProvider
{
	public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
		context.Metadata.ModelType == typeof(Custom) ? new CustomBinder() : null;
}

// Other is posted when Value is missing, as MVC doesn't create a model that has no values at all

public class Model<T>
{
	public string? Other { get; set; }

	public T Value { get; set; } = default!;
}

public record class RecordModel<T>(string? Other, T Value);

public class RequiredModel<T>
{
	public string? Other { get; set; }

	[BindRequired]
	public T Value { get; set; } = default!;
}

public class ListModel<T>
{
	public string? Other { get; set; }

	public List<T> Values { get; init; } = [];
}

public class ArrayModel<T>
{
	public string? Other { get; set; }

	public T[] Values { get; set; } = [];
}

public class DictionaryModel<T>
{
	public string? Other { get; set; }

	public Dictionary<string, T> Values { get; init; } = [];
}

public class NullableIntModel
{
	public string? Other { get; set; }

	public int? Value { get; set; } = 5;
}

public class StringModel
{
	public string? Other { get; set; }

	public string Value { get; set; } = "5";
}

public class MaybeModel
{
	public string? Other { get; set; }

	public Maybe<int> Value { get; set; } = 5;
}

public class NullableIdModel
{
	public string? Other { get; set; }

	public TestId? Value { get; set; } = TestId.Wrap(5);
}

public class IdModel
{
	public string? Other { get; set; }

	public TestId Value { get; set; } = TestId.Wrap(5);
}

public class IntModel
{
	public string? Other { get; set; }

	public int Value { get; set; } =
		5;
}

public class StructModel
{
	public string? Other { get; set; }

	public TestStruct Value { get; set; } =
		new(5);
}

public class CustomModel
{
	public string? Other { get; set; }

	public Custom Value { get; set; } =
		new(5);
}
