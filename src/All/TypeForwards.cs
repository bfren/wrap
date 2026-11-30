// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Runtime.CompilerServices;
using Wrap.Exceptions;

// moved to Wrap.Common so Maybe and Result can throw it from Unwrap() and Expect();
// the forward keeps code compiled against Wrap 2.0.0, which looks for it in Wrap.dll, working
[assembly: TypeForwardedTo(typeof(UnsafeUnwrapException))]
