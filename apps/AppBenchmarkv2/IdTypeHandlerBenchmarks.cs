// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;
using Wrap.Dapper;
using Wrap.Ids;

namespace Benchmarks;

[MemoryDiagnoser]
public class IdTypeHandlerBenchmarks
{
	private readonly GuidIdTypeHandler<BenchmarkId> handler =
		new();

	private readonly object guid =
		Guid.NewGuid();

	[Benchmark]
	public BenchmarkId ParseGuid() =>
		handler.Parse(guid);

	public sealed record class BenchmarkId : GuidId<BenchmarkId>;
}
