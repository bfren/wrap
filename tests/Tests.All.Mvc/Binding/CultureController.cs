// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Wrap.Extensions;

namespace Wrap.Mvc.Binding_Tests;

[Route("culture")]
public class CultureController : ControllerBase
{
	[HttpPost("date")]
	[HttpGet("date/{value?}")]
	public string Date(Maybe<DateOnly> value) =>
		Show(value);

	[HttpPost("from-query")]
	public string FromQueryString([FromQuery] Maybe<DateOnly> value) =>
		Show(value);

	[HttpPost("model")]
	public string Model(Model<Maybe<DateOnly>> model) =>
		Show(model.Value);

	[HttpPost("list")]
	public string List([FromForm] ListModel<Maybe<DateOnly>> model) =>
		Show([.. model.Values]);

	[HttpPost("monad")]
	public string Monad([FromForm] TestDate value) =>
		Show(M.Wrap(value.Value));

	[HttpPost("decimal")]
	public string Number([FromForm] Maybe<decimal> value) =>
		value.Match(fNone: () => "-", fSome: x => x.ToString(CultureInfo.InvariantCulture));

	private static string Show(params Maybe<DateOnly>[] values) =>
		string.Join(",", values.Select(x => x.Match(fNone: () => "-", fSome: y => y.ToString("O", CultureInfo.InvariantCulture))));
}

public sealed record class TestDate : Monad<TestDate, DateOnly>;
