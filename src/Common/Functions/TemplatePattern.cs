// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap;

// Also compiled into Generators.csproj, which can't reference Common, so [Failure] checks placeholders exactly as F.Format reads them
internal static class TemplatePattern
{
	// The alignment is what string.Format accepts: optional spaces, and a width below 1,000,000 (#365)
	internal const string Value =
		@"(?<start>\{)+(?<template>[\w\.\[\]@]+)(?: *, *-?[0-9]{1,6} *)?(?<format>:[^}]+)?(?<end>\})+|\{\{|\}\}";
}
