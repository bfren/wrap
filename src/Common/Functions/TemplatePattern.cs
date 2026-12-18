// Wrap: Functional Monads for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

namespace Wrap;

// Also compiled into Generators.csproj, which can't reference Common, so [Failure] checks placeholders exactly as F.Format reads them
internal static class TemplatePattern
{
	internal const string Value =
		@"(?<start>\{)+(?<template>[\w\.\[\]@]+)(?<format>:[^}]+)?(?<end>\})+|\{\{|\}\}";
}
