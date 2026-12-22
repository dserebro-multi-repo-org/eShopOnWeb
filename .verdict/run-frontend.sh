#!/usr/bin/env bash
# Runs the storefront browser tests (FrontEndTests only: the other classes start their own app).
# Verdict appends its own --filter when it selects tests; otherwise filter to this class here.
set -e
activate-env dotnet
cd "$(dirname "$0")/.."
filter=(--filter 'FullyQualifiedName~FrontEndTests')
for a in "$@"; do [ "$a" = "--filter" ] && filter=(); done
exec dotnet test --project tests/EndToEndTests/EndToEndTests.csproj "${filter[@]}" "$@"
