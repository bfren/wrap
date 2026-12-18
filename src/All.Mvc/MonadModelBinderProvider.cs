// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Wrap.Exceptions;

namespace Wrap.Mvc;

/// <summary>
/// MVC model binder provider that creates a <see cref="MonadModelBinder{TMonad, TValue}"/> for
/// <see cref="IMonad{TMonad, TValue}"/> properties, such as strongly typed IDs.
/// </summary>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
public sealed class MonadModelBinderProvider : IModelBinderProvider
{
	/// <summary>
	/// Create a model binder if the model type implements <see cref="IMonad{TMonad, TValue}"/> once and is not read from
	/// the request body or a header.
	/// </summary>
	/// <remarks>
	/// MVC's own binders read the body, as JSON, and headers. They read a typed ID from a header, but not a monad that
	/// cannot be parsed from a <c>string</c>.
	/// </remarks>
	/// <param name="context">Model binder provider context.</param>
	/// <returns>A <see cref="MonadModelBinder{TMonad, TValue}"/>, or <see langword="null"/> if the model type is not a single-case monad or is read from the body or a header, so MVC tries the next provider.</returns>
	/// <exception cref="ModelBinderException">The binder could not be created.</exception>
	public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
		// Wrap's binders see only form, route and query values
		context.BindingInfo?.BindingSource is { } x && (x == BindingSource.Body || x == BindingSource.Header)
			? null
			: GetBinder(context.Metadata.ModelType);

	internal IModelBinder? GetBinder(Type modelType)
	{
		// If this type isn't an ID, return null so MVC can move on to try the next model binder
		var (monadType, valueType) = F.GetMonadTypes(modelType, typeof(IMonad<,>));
		if (monadType is null || valueType is null)
		{
			return null;
		}

		var genericType = typeof(MonadModelBinder<,>).MakeGenericType(monadType, valueType);
		return Activator.CreateInstance(genericType) switch
		{
			IModelBinder x =>
				x,

			_ =>
				throw new ModelBinderException($"Unable to create {typeof(MonadModelBinder<,>)} for type {monadType.Name}.")
		};
	}
}
