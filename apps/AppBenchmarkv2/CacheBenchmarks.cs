// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Caching.Memory;
using Wrap.Caching;

namespace Benchmarks;

// every benchmark is a cache hit, the path to keep cheap (#341)
[MemoryDiagnoser]
public class CacheBenchmarks
{
	private const string Key =
		"key";

	private readonly WrapCache<string> cache =
		new(new MemoryCache(new MemoryCacheOptions()));

	private readonly MemoryCacheEntryOptions options =
		new() { Size = 1 };

	[GlobalSetup]
	public void Setup() =>
		cache.SetValue(Key, "wrap", new());

	[Benchmark]
	public Result<string> GetOrCreateValue() =>
		cache.GetOrCreate(Key, static () => "wrap");

	[Benchmark]
	public Result<string> GetOrCreateValueWithOptions() =>
		cache.GetOrCreate(Key, static () => "wrap", options);

	[Benchmark]
	public Result<string> GetOrCreateResult() =>
		cache.GetOrCreate(Key, static () => R.Wrap("wrap"));

	[Benchmark]
	public Result<string> GetOrCreateResultWithOptions() =>
		cache.GetOrCreate(Key, static () => R.Wrap("wrap"), options);

	[Benchmark]
	public Task<Result<string>> AsyncGetOrCreateValue() =>
		cache.GetOrCreateAsync(Key, static () => Task.FromResult("wrap"));

	[Benchmark]
	public Task<Result<string>> AsyncGetOrCreateResult() =>
		cache.GetOrCreateAsync(Key, static () => R.Wrap("wrap").AsTask());
}
