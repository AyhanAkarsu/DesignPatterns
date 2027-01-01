#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet build DesignPatterns.sln --nologo
count=0
while IFS= read -r -d '' project; do
  echo "Testing $project"
  if [[ "$(basename "$project")" == "CompositePattern.csproj" ]]; then
    printf '7\n' | dotnet run --project "$project" --no-build
  else
    dotnet run --project "$project" --no-build
  fi
  count=$((count + 1))
done < <(find . -name '*.csproj' -print0)
[[ "$count" -eq 23 ]]
echo "23/23 projects ran"
