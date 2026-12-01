// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Runtime.CompilerServices;
using Wrap.Exceptions;
using Wrap.Json;

// Moved to Wrap.Common so Maybe and Result can throw it from Unwrap and Expect.
// The forward keeps code compiled against Wrap 2.0.0, which looks for it in Wrap.dll, working.
[assembly: TypeForwardedTo(typeof(UnsafeUnwrapException))]

// Moved to Wrap.Maybe so Maybe<T> can be marked with its JSON converter, for the same reason.
[assembly: TypeForwardedTo(typeof(MaybeJsonConverter<>))]
[assembly: TypeForwardedTo(typeof(NullMaybeValueException))]
