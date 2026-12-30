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

# "dotnet new" can drop lines from MSBuild files when it evaluates their conditions.
if diff "$(dirname "$0")/../../templates/VbTailwindApp/build/Tailwind.targets" "$project/build/Tailwind.targets"; then
  echo "ok: the build file is unchanged"
else
  echo "FAILED: dotnet new changed build/Tailwind.targets"; exit 1
fi

cd "$project"

# .NET ignores launchSettings.json outside this folder, which is "My Project" in Visual Basic.
settings="$(dotnet msbuild -getProperty:AppDesignerFolder | tr -d '\r')/launchSettings.json"
if [[ -f "$settings" ]]; then echo "ok: launch settings are in $settings"; else echo "FAILED: $settings is missing"; exit 1; fi

echo "Rebuilding after a change to the CSS"
sed -i 's/#1f2a8c/#123456/' Styles/app.css
dotnet build -warnaserror
dotnet build -warnaserror
grep -q '#123456' wwwroot/css/app.css && echo "ok: the new color is in the CSS"

echo "Publishing from a clean folder, with a profile where Visual Studio saves it"
rm -rf bin obj wwwroot/css
mkdir -p "My Project/PublishProfiles"
cat > "My Project/PublishProfiles/Folder.pubxml" <<'XML'
<Project>
  <PropertyGroup>
    <PublishDir>from-profile/</PublishDir>
  </PropertyGroup>
</Project>
XML
dotnet publish -c Release -p:PublishProfile=Folder -warnaserror
cd from-profile
echo "ok: the publish profile is used"
if [[ -e "My Project" ]]; then echo "FAILED: development settings were published"; exit 1; fi

server=
stop() { [[ -z "$server" ]] || { kill "$server" 2>/dev/null; wait "$server" 2>/dev/null; } || true; server=; }
trap stop EXIT

start() { # KEY=value settings
  stop
  env ASPNETCORE_HTTPS_PORT=443 "$@" dotnet "Toko Kopi.dll" --urls "$url" &
  server=$!
  for _ in $(seq 30); do
    curl -s -o /dev/null "$url/" && return
    sleep 1
  done
  echo "FAILED: the site did not start"; exit 1
}

check() { # description, expected, actual
  if [[ "$3" == *"$2"* ]]; then echo "ok: $1"; else echo "FAILED: $1 (wanted '$2')"; exit 1; fi
}
status() { curl -s -o /dev/null -w '%{http_code}' "$@"; }

start RequireHttps=true
check "production redirects to HTTPS" "307" "$(status "$url/")"

start RequireHttps=false
check "HTTPS can be turned off" "200" "$(status "$url/")"
check "HEAD works on a page" "200" "$(status -I "$url/")"
check "home page shows the project name" "<title>Toko Kopi</title>" "$(curl -s "$url/")"
check "input is encoded" "Hello, &lt;b&gt;!" "$(curl -s "$url/?name=%3Cb%3E")"
check "CSS has classes from the VB files" ".bg-navy" "$(curl -s "$url/css/app.css")"
check "unknown page is a 404" "404" "$(status "$url/nope")"
check "unknown file is a 404 with a page" "Page not found" "$(curl -s "$url/nope.png")"
check "post without a token is refused" "400" "$(status -d 'Name=a' "$url/contact")"
check "a refused post explains itself" "The form was not sent" "$(curl -s -d 'Name=a' "$url/contact")"
