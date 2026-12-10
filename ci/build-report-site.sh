#!/usr/bin/env bash
# Builds the static report site for GitHub Pages from the downloaded API and UI artifacts:
#   index.html  - links to both reports and to the Playwright trace of every failed UI test
#   api.html, ui.html - HTML reports of `dotnet test`
#   traces/*.zip - traces, opened in the Playwright trace viewer straight from Pages
# Usage: ci/build-report-site.sh <artifacts dir> <site dir> <Pages base URL> <run URL>
set -euo pipefail
src=$1 site=$2 base_url=${3%/} run_url=$4

mkdir -p "$site/traces"
api=$(find "$src/api-report" -name '*.html' 2>/dev/null | head -1 || true)
ui=$(find "$src/ui-report" -name '*.html' 2>/dev/null | head -1 || true)
[ -n "$api" ] && cp "$api" "$site/api.html"
[ -n "$ui" ] && cp "$ui" "$site/ui.html"
# only the traces folder: TRX attachments hold copies of the same files
find "$src/ui-report" -path '*playwright-traces*' -name '*.zip' -exec cp {} "$site/traces/" \; 2>/dev/null || true

link() { [ -f "$site/$1" ] && echo "<li><a href=\"$1\">$2</a></li>" || echo "<li>$2: not run</li>"; }
traces=""
for t in "$site"/traces/*.zip; do
  [ -e "$t" ] || continue
  name=$(basename "$t")
  traces+="<li><a href=\"https://trace.playwright.dev/?trace=$base_url/traces/$name\">${name%.zip}</a></li>"
done
[ -n "$traces" ] || traces="<li>No failed UI tests</li>"

cat > "$site/index.html" <<HTML
<!DOCTYPE html>
<html lang="en">
<head><meta charset="utf-8"><title>Toolshop test report</title>
<style>body{font-family:system-ui,sans-serif;max-width:720px;margin:40px auto;padding:0 16px;line-height:1.6}</style>
</head>
<body>
<h1>Toolshop test report</h1>
<p>Run: <a href="$run_url">$run_url</a><br>Built: $(date -u '+%Y-%m-%d %H:%M UTC')</p>
<h2>Reports</h2>
<ul>$(link api.html "API tests")$(link ui.html "UI tests")</ul>
<h2>Playwright traces of failed UI tests</h2>
<ul>$traces</ul>
</body>
</html>
HTML
