#!/usr/bin/env bash
# Wrap: Test Apps
# Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

# Publishes this app with native AOT against the packages apps/PackageSmoke/run.sh packed, with every
# IsAotCompatible assembly rooted and warnings as errors, then runs the native executable. ILC compiles
# every method of the rooted assemblies, so it finds trim and AOT problems the analyzers can miss.
#
#   apps/PackageSmoke/run.sh && apps/AotSmoke/run.sh

set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
packages="$here/../PackageSmoke/packages"

# packing takes a while, so reuse the packages PackageSmoke packed: run it first to test a change in src
[ -d "$packages" ] || dotnet pack "$here/../../Wrap.slnx" -c Release -o "$packages" --nologo -v q

rm -rf "$here/.packages" "$here/bin" "$here/obj" "$here/publish"
dotnet publish "$here" -c Release -o "$here/publish" --nologo -v q
"$here/publish/AotSmoke"
