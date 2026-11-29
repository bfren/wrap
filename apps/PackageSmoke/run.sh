#!/usr/bin/env bash
# Wrap: Test Apps
# Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

# Packs every Wrap package, installs them in this project and runs its tests, to catch what the
# repo's own tests can't: packaging mistakes, and APIs that only work with InternalsVisibleTo.
#
#   apps/PackageSmoke/run.sh

set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"

rm -rf "$here/packages" "$here/.packages" "$here/bin" "$here/obj"
dotnet pack "$here/../../Wrap.slnx" -c Release -o "$here/packages" --nologo -v q
dotnet restore "$here" --nologo -v q
dotnet run --project "$here" -c Release --no-restore
