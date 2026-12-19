// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace Wrap.Caching;

/// <summary>
/// A simple cache over <see cref="IMemoryCache"/> that returns <see cref="Result{T}"/> objects, so a failure
/// always reaches the caller with its reason.
/// </summary>
/// <remarks>
/// Without options an entry expires one hour after it is stored, however often it is read. Options you pass are used
/// as they are, with nothing from the defaults added, so options with no expiry keep the entry until it is removed.
/// </remarks>
/// <typeparam name="TKey">Key type.</typeparam>
public interface IWrapCache<TKey>
	where TKey : notnull
{
	/// <summary>
	/// Get a cache entry.
	/// </summary>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <returns>
	/// <see cref="Ok{T}"/> with the cached value, or a <see cref="Failure"/> if <paramref name="key"/> is
	/// <see langword="null"/>, there is no entry, or the entry is not a <typeparamref name="TValue"/>.
	/// </returns>
	Result<TValue> GetValue<TValue>(TKey key);

	/// <inheritdoc cref="SetValue{TValue}(TKey, TValue, MemoryCacheEntryOptions)"/>
	void SetValue<TValue>(TKey key, TValue value);

	/// <summary>
	/// Create or replace a cache entry.
	/// </summary>
	/// <remarks>
	/// Without options the entry expires one hour after it is stored, and has a <see cref="MemoryCacheEntryOptions.Size"/>
	/// of 1, so a <c>MemoryCacheOptions.SizeLimit</c> on the <see cref="IMemoryCache"/> works as a maximum number of entries.
	/// If that limit leaves no room for the entry, it is not stored and nothing is thrown.
	/// </remarks>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <param name="value">Entry value.</param>
	/// <param name="options">Entry options, which must set <see cref="MemoryCacheEntryOptions.Size"/> if the <see cref="IMemoryCache"/> has a <c>MemoryCacheOptions.SizeLimit</c>.</param>
	/// <exception cref="ArgumentNullException"><paramref name="key"/> or <paramref name="value"/> is <see langword="null"/>.</exception>
	/// <exception cref="InvalidOperationException">The <see cref="IMemoryCache"/> has a <c>MemoryCacheOptions.SizeLimit</c> and <paramref name="options"/> does not set <see cref="MemoryCacheEntryOptions.Size"/>.</exception>
	void SetValue<TValue>(TKey key, TValue value, MemoryCacheEntryOptions options);

	/// <inheritdoc cref="SetValueAsync{TValue}(TKey, Func{Task{TValue}}, MemoryCacheEntryOptions)"/>
	Task SetValueAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory);

	/// <summary>
	/// Create or replace a cache entry with the value returned by <paramref name="valueFactory"/>.
	/// </summary>
	/// <remarks>
	/// Without options the entry expires one hour after it is stored, and has a <see cref="MemoryCacheEntryOptions.Size"/>
	/// of 1, so a <c>MemoryCacheOptions.SizeLimit</c> on the <see cref="IMemoryCache"/> works as a maximum number of entries.
	/// If that limit leaves no room for the entry, it is not stored and nothing is thrown.
	/// </remarks>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <param name="valueFactory">Entry value factory.</param>
	/// <param name="options">Entry options, which must set <see cref="MemoryCacheEntryOptions.Size"/> if the <see cref="IMemoryCache"/> has a <c>MemoryCacheOptions.SizeLimit</c>.</param>
	/// <exception cref="ArgumentNullException"><paramref name="key"/>, <paramref name="valueFactory"/> or the value it returns is <see langword="null"/>. Nothing is stored, so any existing entry is kept.</exception>
	/// <exception cref="InvalidOperationException">The <see cref="IMemoryCache"/> has a <c>MemoryCacheOptions.SizeLimit</c> and <paramref name="options"/> does not set <see cref="MemoryCacheEntryOptions.Size"/>.</exception>
	Task SetValueAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory, MemoryCacheEntryOptions options);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Result<TValue> GetOrCreate<TValue>(TKey key, Func<TValue> valueFactory);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Result<TValue> GetOrCreate<TValue>(TKey key, Func<TValue> valueFactory, MemoryCacheEntryOptions options);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Result<TValue> GetOrCreate<TValue>(TKey key, Func<Result<TValue>> valueFactory);

	/// <summary>
	/// Get a cache entry, or create it with <paramref name="valueFactory"/> if there isn't one.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A <see cref="Failure"/> from <paramref name="valueFactory"/> is returned as it is and nothing is stored,
	/// so the next call runs <paramref name="valueFactory"/> again.
	/// </para>
	/// <para>
	/// There is no locking: if calls for a missing key arrive together, each one runs
	/// <paramref name="valueFactory"/> and the last value stored wins. That suits factories that only read,
	/// for example a database query.
	/// </para>
	/// <para>
	/// Without options the entry expires one hour after it is stored, and has a <see cref="MemoryCacheEntryOptions.Size"/>
	/// of 1, so a <c>MemoryCacheOptions.SizeLimit</c> on the <see cref="IMemoryCache"/> works as a maximum number of entries.
	/// If that limit leaves no room for the entry, the value is returned but not stored, so the next call runs
	/// <paramref name="valueFactory"/> again.
	/// </para>
	/// </remarks>
	/// <typeparam name="TValue">Value type.</typeparam>
	/// <param name="key">Entry key.</param>
	/// <param name="valueFactory">Entry value factory.</param>
	/// <param name="options">Entry options, which must set <see cref="MemoryCacheEntryOptions.Size"/> if the <see cref="IMemoryCache"/> has a <c>MemoryCacheOptions.SizeLimit</c>.</param>
	/// <returns>
	/// <see cref="Ok{T}"/> with the cached or created value, or a <see cref="Failure"/> if <paramref name="key"/> is
	/// <see langword="null"/>, the entry is not a <typeparamref name="TValue"/>, <paramref name="valueFactory"/>
	/// fails, throws or returns <see langword="null"/>, or storing the value throws (for example because
	/// <paramref name="options"/> does not set a size the <see cref="IMemoryCache"/> requires).
	/// </returns>
	Result<TValue> GetOrCreate<TValue>(TKey key, Func<Result<TValue>> valueFactory, MemoryCacheEntryOptions options);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<TValue>> valueFactory, MemoryCacheEntryOptions options);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<Result<TValue>>> valueFactory);

	/// <inheritdoc cref="GetOrCreate{TValue}(TKey, Func{Result{TValue}}, MemoryCacheEntryOptions)"/>
	Task<Result<TValue>> GetOrCreateAsync<TValue>(TKey key, Func<Task<Result<TValue>>> valueFactory, MemoryCacheEntryOptions options);

	/// <summary>
	/// Remove a cache entry.
	/// </summary>
	/// <param name="key">Entry key.</param>
	/// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
	void RemoveValue(TKey key);
}
