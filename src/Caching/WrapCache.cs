// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Wrap.Caching;

/// <inheritdoc cref="IWrapCache{TKey}"/>
/// <param name="cache">Memory cache that stores the entries.</param>
// shortcut: no locking - calls for a missing key that arrive together each run their value factory and the last
// value stored wins; fine for factories that only read (e.g. database queries), add per-key de-duplication if one must run once
public sealed class WrapCache<TKey>(IMemoryCache cache) : IWrapCache<TKey>
	where TKey : notnull
{
	internal IMemoryCache Cache { get; private init; } =
		cache;

	// one shared instance, as the overloads without options read it on every call, hits included; safe to share because
	// it is never given out or changed, and each entry copies its values (#341)
	private static readonly MemoryCacheEntryOptions DefaultOptions =
		new()
		{
			Size = 1,
			// not sliding, which would keep a key that is read every few minutes forever (#198)
			AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
		};

	/// <inheritdoc/>
	public Result<TValue> GetValue<TValue>(TKey key) =>
		Find<TValue>(key, nameof(GetValue)) switch
		{
			Some<Result<TValue>>(var x) =>
				x,

			None =>
				CreateFailure<TValue>(
					nameof(GetValue),
					FailureKind.Unspecified,
					"Cache entry '{Key}' not found.",
					key
				)
		};

	/// <inheritdoc/>
	public void SetValue<TValue>(TKey key, TValue value) =>
		SetValue(key, value, DefaultOptions);

	/// <inheritdoc/>
	public void SetValue<TValue>(TKey key, TValue value, MemoryCacheEntryOptions options)
	{
		ArgumentNullException.ThrowIfNull(key);
		ArgumentNullException.ThrowIfNull(value);

		_ = Cache.Set(key, value, options);
	}

	/// <inheritdoc/>
	public Task SetValueAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory) =>
		SetValueAsync(key, valueFactory, DefaultOptions);

	/// <inheritdoc/>
	public async Task SetValueAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory, MemoryCacheEntryOptions options)
	{
		ArgumentNullException.ThrowIfNull(key);
		ArgumentNullException.ThrowIfNull(valueFactory);

		var value = await valueFactory();
		ArgumentNullException.ThrowIfNull(value);

		_ = Cache.Set(key, value, options);
	}

	/// <inheritdoc/>
	public Result<TValue> GetOrCreate<TValue>(TKey key, Func<TValue> valueFactory) =>
		GetOrCreate(key, valueFactory, DefaultOptions);

	/// <inheritdoc/>
	public Result<TValue> GetOrCreate<TValue>(TKey key, Func<TValue> valueFactory, MemoryCacheEntryOptions options) =>
		FindOrCreate(key, valueFactory, static f => R.Wrap(f()), options);

	/// <inheritdoc/>
	public Result<TValue> GetOrCreate<TValue>(TKey key, Func<Result<TValue>> valueFactory) =>
		GetOrCreate(key, valueFactory, DefaultOptions);

	/// <inheritdoc/>
	public Result<TValue> GetOrCreate<TValue>(TKey key, Func<Result<TValue>> valueFactory, MemoryCacheEntryOptions options) =>
		FindOrCreate(key, valueFactory, static f => f(), options);

	/// <inheritdoc/>
	public Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory) =>
		GetOrCreateAsync(key, valueFactory, DefaultOptions);

	/// <inheritdoc/>
	public Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory, MemoryCacheEntryOptions options) =>
		FindOrCreateAsync(key, valueFactory, static async f => R.Wrap(await f()), options);

	/// <inheritdoc/>
	public Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<Result<TValue>>> valueFactory) =>
		GetOrCreateAsync(key, valueFactory, DefaultOptions);

	/// <inheritdoc/>
	public Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<Result<TValue>>> valueFactory, MemoryCacheEntryOptions options) =>
		FindOrCreateAsync(key, valueFactory, static f => f(), options);

	/// <inheritdoc/>
	public void RemoveValue(TKey key)
	{
		ArgumentNullException.ThrowIfNull(key);

		Cache.Remove(key);
	}

	/// <summary>
	/// Look up a cache entry.
	/// </summary>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <param name="function">Calling function, used as the failure context.</param>
	/// <returns>
	/// <see cref="None"/> if there is no entry (or it holds <see langword="null"/>), otherwise <see cref="Some{T}"/>
	/// holding the value, or a <see cref="Failure"/> if <paramref name="key"/> is <see langword="null"/> or the entry is
	/// not a <typeparamref name="TValue"/>.
	/// </returns>
	private Maybe<Result<TValue>> Find<TValue>(TKey key, string function)
	{
		if (key is null)
		{
			return CreateFailure<TValue>(
				function,
				FailureKind.Unexpected,
				"Key cannot be null."
			);
		}

		if (!Cache.TryGetValue(key, out var value) || value is null)
		{
			return M.None;
		}

		return value switch
		{
			TValue x =>
				R.Wrap(x),

			_ =>
				CreateFailure<TValue>(
					function,
					FailureKind.Unexpected,
					"Requested cache entry '{Key}' is of type '{IncorrectType}' not the requested type '{RequestedType}'.",
					key,
					value.GetType().Name,
					typeof(TValue).Name
				)
		};
	}

	/// <summary>
	/// Get a cache entry, or create it by running a value factory if there isn't one.
	/// </summary>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <typeparam name="TFactory">Value factory type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <param name="valueFactory">Entry value factory, given to <paramref name="run"/>.</param>
	/// <param name="run">Runs <paramref name="valueFactory"/> and returns a <see cref="Result{T}"/>.</param>
	/// <param name="options">Entry options.</param>
	/// <returns>
	/// <see cref="Ok{T}"/> with the cached or created value, or a <see cref="Failure"/> if the lookup fails,
	/// <paramref name="valueFactory"/> fails, throws or returns <see langword="null"/>, or storing the value throws.
	/// </returns>
	// the factory is passed separately so that run can be static: a lambda that captures it allocates a closure on
	// every call, hits included (#341)
	private Result<TValue> FindOrCreate<TValue, TFactory>(
		TKey key, TFactory valueFactory, Func<TFactory, Result<TValue>> run, MemoryCacheEntryOptions options
	)
	{
		// Return the value if it exists, or the failure if the lookup failed
		if (Find<TValue>(key, nameof(GetOrCreate)) is Some<Result<TValue>>(var existing))
		{
			return existing;
		}

		try
		{
			return Store(key, run(valueFactory), options);
		}
		catch (Exception ex)
		{
			return R.Fail(ex)
				.WithMessage("Error creating cache value.")
				.WithContext(nameof(WrapCache<>), nameof(GetOrCreate));
		}
	}

	/// <inheritdoc cref="FindOrCreate{TValue, TFactory}(TKey, TFactory, Func{TFactory, Result{TValue}}, MemoryCacheEntryOptions)"/>
	// nearly the same as FindOrCreate, because sharing one body would mean blocking on async code (#121)
	private async Task<Result<TValue>> FindOrCreateAsync<TValue, TFactory>(
		TKey key, TFactory valueFactory, Func<TFactory, Task<Result<TValue>>> run, MemoryCacheEntryOptions options
	)
	{
		// Return the value if it exists, or the failure if the lookup failed
		if (Find<TValue>(key, nameof(GetOrCreateAsync)) is Some<Result<TValue>>(var existing))
		{
			return existing;
		}

		try
		{
			return Store(key, await run(valueFactory), options);
		}
		catch (Exception ex)
		{
			return R.Fail(ex)
				.WithMessage("Error creating cache value.")
				.WithContext(nameof(WrapCache<>), nameof(GetOrCreateAsync));
		}
	}

	/// <summary>
	/// Store the value returned by a value factory.
	/// </summary>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <param name="value">Value returned by the value factory.</param>
	/// <param name="options">Entry options.</param>
	/// <returns>The stored value, or <paramref name="value"/> unchanged (and nothing stored) if it is a <see cref="Failure"/>.</returns>
	private Result<TValue> Store<TValue>(TKey key, Result<TValue> value, MemoryCacheEntryOptions options) =>
		value switch
		{
			Ok<TValue>(var x) =>
				Cache.Set(key, x, options),

			// _, not `Failure x`: a Failure arm makes the JIT set up a 40-byte Failure local on every call, even on the Ok path (see R.Match)
			_ =>
				value
		};

	/// <summary>
	/// Create a failed <see cref="Result{T}"/> with the cache as its context.
	/// </summary>
	/// <typeparam name="T">Ok value type.</typeparam>
	/// <param name="function">Calling function.</param>
	/// <param name="kind">Failure kind.</param>
	/// <param name="message">Failure message.</param>
	/// <param name="args">Failure message arguments.</param>
	/// <returns>A <see cref="Result{T}"/> holding the failure.</returns>
	private static Result<T> CreateFailure<T>(string function, FailureKind kind, string message, params object?[] args) =>
		R.Fail(message, args)
			.WithContext(nameof(WrapCache<>), function)
			.WithKind(kind);
}
