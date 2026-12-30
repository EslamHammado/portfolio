#!/usr/bin/env bash
# Turns the ASP.NET Core site into plain files that GitHub Pages can host.
# Usage: ./export-site.sh <public address> <new output folder>
# Example: ./export-site.sh https://eslamhammado.github.io/portfolio /tmp/site
set -euo pipefail

site_url="${1%/}"
out="$2"
port=5299
local_url="http://localhost:$port/$(echo "$site_url" | cut -d/ -f4-)"
local_url="${local_url%/}"
build="$(mktemp -d)"

mkdir "$out"
out="$(cd "$out" && pwd)"
dotnet publish EslamHammado.csproj -c Release -o "$build" --nologo -v quiet

# Run the published site just long enough to save its pages
(cd "$build" && SiteUrl="$site_url" ASPNETCORE_ENVIRONMENT=Production exec dotnet EslamHammado.dll --urls "http://localhost:$port") &
server=$!
trap 'kill $server 2>/dev/null || true' EXIT
curl -sf --retry 30 --retry-delay 1 --retry-all-errors -o /dev/null "$local_url/"

curl -sf "$local_url/" -o "$out/index.html"
curl -sf "$local_url/ar" -o "$out/ar.html"
status="$(curl -s "$local_url/missing-page" -o "$out/404.html" -w '%{http_code}')"
[ "$status" = 404 ] || { echo "Expected a 404 page, got $status"; exit 1; }

# The lib folder holds the unused Bootstrap and jQuery template files
for item in css js images favicon.ico favicon.svg; do cp -r "$build/wwwroot/$item" "$out/"; done
find "$out" \( -name '*.br' -o -name '*.gz' \) -delete
echo "Saved the site to $out"
