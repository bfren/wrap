// Wrap: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using Microsoft.Extensions.Caching.Memory;

namespace Wrap.Caching.WrapCache_Tests;

// the calling function is passed to CreateFailure by name: a [CallerMemberName] would give a helper such as Find (#277)
public class Context_Tests
{
	private static WrapCache<string> Create() =>
		new(new MemoryCache(new MemoryCacheOptions()));

	[Fact]
	public void GetValue__Key_Null__Context_Is_GetValue()
	{
		// Arrange
		var cache = Create();

		// Act
		var result = cache.GetValue<string>(null!);

		// Assert
		Assert.Equal("WrapCache.GetValue()", result.AssertFailure().Context);
	}

	[Fact]
	public void GetValue__Incorrect_Type__Context_Is_GetValue()
	{
		// Arrange
		var cache = Create();
		var key = Rnd.Str;
		cache.SetValue(key, Rnd.Guid);

		// Act
		var result = cache.GetValue<int>(key);

		// Assert
		Assert.Equal("WrapCache.GetValue()", result.AssertFailure().Context);
	}

	[Fact]
	public void GetValue__Not_Found__Context_Is_GetValue()
	{
		// Arrange
		var cache = Create();

		// Act
		var result = cache.GetValue<string>(Rnd.Str);

		// Assert
		Assert.Equal("WrapCache.GetValue()", result.AssertFailure().Context);
	}

	[Fact]
	public void GetOrCreate__Key_Null__Context_Is_GetOrCreate()
	{
		// Arrange
		var cache = Create();

		// Act
		var result = cache.GetOrCreate(null!, () => Rnd.Str);

		// Assert
		Assert.Equal("WrapCache.GetOrCreate()", result.AssertFailure().Context);
	}

	[Fact]
	public void GetOrCreate__Incorrect_Type__Context_Is_GetOrCreate()
	{
		// Arrange
		var cache = Create();
		var key = Rnd.Str;
		cache.SetValue(key, Rnd.Guid);

		// Act
		var result = cache.GetOrCreate(key, () => Rnd.Int);

		// Assert
		Assert.Equal("WrapCache.GetOrCreate()", result.AssertFailure().Context);
	}

	[Fact]
	public void GetOrCreate__Factory_Throws__Context_Is_GetOrCreate()
	{
		// Arrange
		var cache = Create();
		static int f() => throw new InvalidOperationException();

		// Act
		var result = cache.GetOrCreate(Rnd.Str, f);

		// Assert
		Assert.Equal("WrapCache.GetOrCreate()", result.AssertFailure().Context);
	}

	[Fact]
	public async Task GetOrCreateAsync__Key_Null__Context_Is_GetOrCreateAsync()
	{
		// Arrange
		var cache = Create();

		// Act
		var result = await cache.GetOrCreateAsync(null!, () => Task.FromResult(Rnd.Str));

		// Assert
		Assert.Equal("WrapCache.GetOrCreateAsync()", result.AssertFailure().Context);
	}

	[Fact]
	public async Task GetOrCreateAsync__Incorrect_Type__Context_Is_GetOrCreateAsync()
	{
		// Arrange
		var cache = Create();
		var key = Rnd.Str;
		cache.SetValue(key, Rnd.Guid);

		// Act
		var result = await cache.GetOrCreateAsync(key, () => Task.FromResult(Rnd.Int));

		// Assert
		Assert.Equal("WrapCache.GetOrCreateAsync()", result.AssertFailure().Context);
	}

	[Fact]
	public async Task GetOrCreateAsync__Factory_Throws__Context_Is_GetOrCreateAsync()
	{
		// Arrange
		var cache = Create();
		static Task<int> f() => throw new InvalidOperationException();

		// Act
		var result = await cache.GetOrCreateAsync(Rnd.Str, f);

		// Assert
		Assert.Equal("WrapCache.GetOrCreateAsync()", result.AssertFailure().Context);
	}
}
