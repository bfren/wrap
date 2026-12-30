// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Caching.Memory;

namespace Wrap.Caching.WrapCache_Tests;

public class Failure_Kind_Tests
{
	private static WrapCache<string> CreateCache() =>
		new(new MemoryCache(new MemoryCacheOptions()));

	// a null key is a bug in the calling code (#379)
	[Fact]
	public async Task Key_Null__Is_Unexpected()
	{
		// Arrange
		var cache = CreateCache();

		// Act
		var r0 = cache.GetValue<int>(null!);
		var r1 = cache.GetOrCreate(null!, () => Rnd.Int);
		var r2 = await cache.GetOrCreateAsync(null!, () => Task.FromResult(Rnd.Int));

		// Assert
		_ = r0.AssertFailure().AssertKind(FailureKind.Unexpected);
		_ = r1.AssertFailure().AssertKind(FailureKind.Unexpected);
		_ = r2.AssertFailure().AssertKind(FailureKind.Unexpected);
	}

	// so is reading an entry as the wrong type (#379)
	[Fact]
	public async Task Incorrect_Type__Is_Unexpected()
	{
		// Arrange
		var cache = CreateCache();
		var key = Rnd.Str;
		cache.SetValue(key, Rnd.Guid);

		// Act
		var r0 = cache.GetValue<int>(key);
		var r1 = cache.GetOrCreate(key, () => Rnd.Int);
		var r2 = await cache.GetOrCreateAsync(key, () => Task.FromResult(Rnd.Int));

		// Assert
		_ = r0.AssertFailure().AssertKind(FailureKind.Unexpected);
		_ = r1.AssertFailure().AssertKind(FailureKind.Unexpected);
		_ = r2.AssertFailure().AssertKind(FailureKind.Unexpected);
	}

	// not NotFound: an app could send that as a 404 with the key in its message, and a missing cache entry doesn't mean
	// the thing itself is missing (#379)
	[Fact]
	public void Missing_Entry__Is_Unspecified() =>
		_ = CreateCache().GetValue<int>(Rnd.Str).AssertFailure().AssertKind(FailureKind.Unspecified);
}
