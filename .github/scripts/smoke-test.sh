#!/usr/bin/env bash
# Installs a template package, creates a site from it, runs it and checks the pages.
# Usage: smoke-test.sh path/to/package.nupkg
set -euo pipefail

package=$1
port=5099
url=http://localhost:$port
work=$(mktemp -d)
project="$work/Toko Kopi"   # A space checks that names and paths are handled.

dotnet new install "$package"
dotnet new vbtailwind -lang VB -n "Toko Kopi" -o "$project" --skipRestore
dotnet build "$project" -warnaserror

cd "$project"

# .NET ignores launchSettings.json outside this folder, which is "My Project" in Visual Basic.
settings="$(dotnet msbuild -getProperty:AppDesignerFolder | tr -d '\r')/launchSettings.json"
if [[ -f "$settings" ]]; then echo "ok: launch settings are in $settings"; else echo "FAILED: $settings is missing"; exit 1; fi

ASPNETCORE_ENVIRONMENT=Development dotnet "bin/Debug/net10.0/Toko Kopi.dll" --urls "$url" &
server=$!
trap 'kill $server 2>/dev/null || true' EXIT

for _ in $(seq 30); do
  curl -sf -o /dev/null "$url/" && break
  sleep 1
done

check() { # description, expected, actual
  if [[ "$3" == *"$2"* ]]; then echo "ok: $1"; else echo "FAILED: $1 (wanted '$2')"; exit 1; fi
}

check "home page shows the project name" "<title>Toko Kopi</title>" "$(curl -s "$url/")"
check "input is encoded" "Hello, &lt;b&gt;!" "$(curl -s "$url/?name=%3Cb%3E")"
check "CSS has classes from the VB files" ".bg-navy" "$(curl -s "$url/css/app.css")"
check "unknown page is a 404" "404" "$(curl -s -o /dev/null -w '%{http_code}' "$url/nope")"
check "post without a token is refused" "400" "$(curl -s -o /dev/null -w '%{http_code}' -d 'Name=a' "$url/contact")"
