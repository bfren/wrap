// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Wrap.Exceptions;

namespace Wrap.Mvc;

/// <summary>
/// MVC model binder provider that creates a <see cref="MaybeModelBinder{T}"/> for <see cref="Maybe{T}"/> properties.
/// </summary>
[RequiresUnreferencedCode(C.Aot.Mvc)]
[RequiresDynamicCode(C.Aot.Mvc)]
public sealed class MaybeModelBinderProvider : IModelBinderProvider
{
	/// <summary>
	/// Create a model binder if the model type is <see cref="Maybe{T}"/> and is not read from the request body, which MVC's
	/// own binder reads as JSON.
	/// </summary>
	/// <remarks>
	/// Reading a <see cref="Maybe{T}"/> from a header is not supported: it is always <see cref="None"/>.
	/// </remarks>
	/// <param name="context">Model binder provider context.</param>
	/// <returns>A <see cref="MaybeModelBinder{T}"/>, or <see langword="null"/> if the model type is not <see cref="Maybe{T}"/> or is read from the body, so MVC tries the next provider.</returns>
	/// <exception cref="ModelBinderException">The binder could not be created.</exception>
	public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
		// Wrap's binders see only form, route and query values
		context.BindingInfo?.BindingSource == BindingSource.Body
			? null
			: GetBinder(context.Metadata.ModelType);

	internal IModelBinder? GetBinder(Type modelType)
	{
		// If this type isn't Maybe<T>, return null so MVC can move on to try the next model binder
		if (!modelType.IsGenericType || modelType.GetGenericTypeDefinition() != typeof(Maybe<>))
		{
			return null;
		}

		var wrappedType = modelType.GetGenericArguments()[0];
		var binderType = typeof(MaybeModelBinder<>).MakeGenericType(wrappedType);

		return Activator.CreateInstance(binderType) switch
		{
			IModelBinder x =>
				x,

			_ =>
				throw new ModelBinderException($"Unable to create {typeof(MaybeModelBinder<>)} for type {modelType.Name}.")
		};
	}
}
