// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Internal;

namespace Wrap.Caching.WrapCache_Tests;

public class DefaultExpiry_Tests
{
	private static (WrapCache<string> cache, FakeClock clock) CreateCache()
	{
		var clock = new FakeClock();
		return (new(new MemoryCache(new MemoryCacheOptions { Clock = clock })), clock);
	}

	[Fact]
	public void GetOrCreate__Without_Options__Keeps_Entry_For_One_Hour()
	{
		// Arrange
		var (cache, clock) = CreateCache();
		var (key, v0, v1) = (Rnd.Str, Rnd.Str, Rnd.Str);
		_ = cache.GetOrCreate(key, () => v0);

		// Act
		clock.UtcNow += TimeSpan.FromMinutes(59);
		var result = cache.GetOrCreate(key, () => v1);

		// Assert
		result.AssertOk(v0);
	}

	[Fact]
	public void GetOrCreate__Without_Options__Creates_Entry_Again_After_One_Hour()
	{
		// Arrange
		var (cache, clock) = CreateCache();
		var (key, v0, v1) = (Rnd.Str, Rnd.Str, Rnd.Str);
		_ = cache.GetOrCreate(key, () => v0);

		// Act
		clock.UtcNow += TimeSpan.FromHours(1) + TimeSpan.FromSeconds(1);
		var result = cache.GetOrCreate(key, () => v1);

		// Assert
		result.AssertOk(v1);
	}

	[Fact]
	public void SetValue__Without_Options__Removes_Entry_After_One_Hour()
	{
		// Arrange
		var (cache, clock) = CreateCache();
		var key = Rnd.Str;
		cache.SetValue(key, Rnd.Str);

		// Act
		clock.UtcNow += TimeSpan.FromHours(1) + TimeSpan.FromSeconds(1);
		var result = cache.GetValue<string>(key);

		// Assert
		_ = result.AssertFailure();
	}

	[Fact]
	public void GetOrCreate__With_Options__Uses_Only_Those_Options()
	{
		// Arrange
		var (cache, clock) = CreateCache();
		var (key, v0, v1) = (Rnd.Str, Rnd.Str, Rnd.Str);
		_ = cache.GetOrCreate(key, () => v0, new() { Size = 1 });

		// Act
		clock.UtcNow += TimeSpan.FromDays(1);
		var result = cache.GetOrCreate(key, () => v1);

		// Assert
		result.AssertOk(v0);
	}

	private sealed class FakeClock : ISystemClock
	{
		public DateTimeOffset UtcNow { get; set; } =
			DateTimeOffset.UtcNow;
	}
}
