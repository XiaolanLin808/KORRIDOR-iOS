#!/usr/bin/env bash
# Upload the signed IPA to a PRIVATE Cloudflare R2 bucket and produce a
# short-lived, presigned OTA install link for personal installs only.
# The bucket must NOT have public access enabled; every URL produced here is a
# presigned GET URL that expires after R2_LINK_TTL_SECONDS (default 24h).
set -euo pipefail

required=(R2_ACCOUNT_ID R2_BUCKET R2_ACCESS_KEY_ID R2_SECRET_ACCESS_KEY)
missing=()
for name in "${required[@]}"; do
  if [[ -z "${!name:-}" ]]; then
    missing+=("$name")
  fi
done
if ((${#missing[@]})); then
  echo "Skipping R2 upload; add these secrets to the CI service: ${missing[*]}"
  exit 0
fi

ttl="${R2_LINK_TTL_SECONDS:-86400}"
if ! [[ "$ttl" =~ ^[0-9]+$ ]] || ((ttl < 60 || ttl > 604800)); then
  echo "R2_LINK_TTL_SECONDS must be between 60 and 604800 (R2's 7-day presign limit)." >&2
  exit 1
fi

app_name="${APP_NAME:-KORRIDOR}"
ipa="artifacts/$app_name-signed.ipa"
if [[ ! -f "$ipa" ]]; then
  echo "Signed IPA not found at $ipa" >&2
  exit 1
fi

if ! command -v aws >/dev/null 2>&1; then
  if ! command -v brew >/dev/null 2>&1; then
    echo "AWS CLI is missing and Homebrew is unavailable on this runner." >&2
    exit 1
  fi
  brew install awscli
fi

export AWS_ACCESS_KEY_ID="$R2_ACCESS_KEY_ID"
export AWS_SECRET_ACCESS_KEY="$R2_SECRET_ACCESS_KEY"
export AWS_DEFAULT_REGION=auto
endpoint="https://${R2_ACCOUNT_ID}.r2.cloudflarestorage.com"
s3() { aws s3 "$@" --endpoint-url "$endpoint"; }

# Read version info from the IPA to build a per-build object prefix.
read -r version build bundle_id < <(python3 - "$ipa" <<'PY'
import plistlib, sys, zipfile
with zipfile.ZipFile(sys.argv[1]) as archive:
    path = next(n for n in archive.namelist() if n.startswith("Payload/") and n.endswith(".app/Info.plist"))
    info = plistlib.loads(archive.read(path))
print(info.get("CFBundleShortVersionString", "1.0"), info.get("CFBundleVersion", "1"), info["CFBundleIdentifier"])
PY
)

# Two link styles:
#  - SHORT_LINK_BASE set (e.g. https://<worker>.workers.dev): files go under links/<random code>/ with
#    an expiry in their metadata, and the private "korridor"-style Worker (delivery/short-link-worker.js)
#    serves them while it lasts. Link: <base>/<code>  (about 50 characters).
#  - otherwise: presigned R2 URLs (several hundred characters), no Worker needed.
expires_at=$(( $(date +%s) + ttl ))
short_base="${SHORT_LINK_BASE:-}"
short_base="${short_base%/}"
if [[ -n "$short_base" ]]; then
  code="$(python3 -c 'import secrets,string; a=string.ascii_letters+string.digits; print("".join(secrets.choice(a) for _ in range(12)))')"
  prefix="links/$code"
  meta="expires=$expires_at,filename=$app_name.ipa,build=${version}-${build}-${CIRCLE_BUILD_NUM:-local}"
  put() { s3 cp "$1" "s3://${R2_BUCKET}/${prefix}/$2" --no-progress --content-type "$3" --metadata "$meta"; }
  ipa_url="$short_base/$code/app.ipa"
  manifest_url="$short_base/$code/manifest.plist"
  page_url="$short_base/$code"
else
  prefix="builds/${version}-${build}-${CIRCLE_BUILD_NUM:-local}"
  put() { s3 cp "$1" "s3://${R2_BUCKET}/${prefix}/$2" --no-progress --content-type "$3" --cache-control 'no-store'; }
fi

# 1. IPA (private object).
put "$ipa" "$([[ -n "$short_base" ]] && echo app.ipa || echo "$app_name.ipa")" application/octet-stream
[[ -n "$short_base" ]] || ipa_url="$(s3 presign "s3://${R2_BUCKET}/${prefix}/$app_name.ipa" --expires-in "$ttl")"

# 2. Manifest pointing at the IPA.
APP_NAME="$app_name" IPA_URL="$ipa_url" BUNDLE_ID="$bundle_id" BUILD="$build" python3 - <<'PY'
import os, plistlib
from pathlib import Path
manifest = {"items": [{
    "assets": [{"kind": "software-package", "url": os.environ["IPA_URL"]}],
    "metadata": {
        "bundle-identifier": os.environ["BUNDLE_ID"],
        "bundle-version": os.environ["BUILD"],
        "kind": "software",
        "title": os.environ["APP_NAME"],
    },
}]}
Path("artifacts/manifest.plist").write_bytes(plistlib.dumps(manifest, fmt=plistlib.FMT_XML, sort_keys=False))
PY
put artifacts/manifest.plist manifest.plist application/xml
[[ -n "$short_base" ]] || manifest_url="$(s3 presign "s3://${R2_BUCKET}/${prefix}/manifest.plist" --expires-in "$ttl")"

# 3. Install page: install on the iPhone, or download the IPA file itself.
APP_NAME="$app_name" MANIFEST_URL="$manifest_url" IPA_URL="$ipa_url" EXPIRES="$expires_at" python3 - <<'PY'
import datetime, html, os
from pathlib import Path
from urllib.parse import quote
name = html.escape(os.environ["APP_NAME"])
itms = "itms-services://?action=download-manifest&url=" + quote(os.environ["MANIFEST_URL"], safe="")
until = datetime.datetime.fromtimestamp(int(os.environ["EXPIRES"]), datetime.timezone.utc).strftime("%d %b %H:%M UTC")
page = f'''<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="robots" content="noindex,nofollow"><meta name="referrer" content="no-referrer">
<title>{name} install</title>
<style>:root{{color-scheme:dark;font:17px -apple-system,BlinkMacSystemFont,"Segoe UI",sans-serif;background:#111;color:#eee}}body{{margin:0;min-height:100vh;display:grid;place-items:center}}main{{width:min(88vw,420px);padding:32px;border:1px solid #383838;border-radius:20px;background:#1b1b1b;text-align:center}}p{{color:#bbb;line-height:1.5}}a{{display:block;margin-top:16px;padding:16px 20px;border-radius:12px;background:#2878ff;color:white;text-decoration:none;font-weight:700}}a.alt{{background:#2c2c2c;border:1px solid #444}}</style></head>
<body><main><h1>{name}</h1><p>Private build. Link expires {until}.</p>
<a href="{html.escape(itms, quote=True)}">Install on iPhone</a>
<a class="alt" href="{html.escape(os.environ["IPA_URL"], quote=True)}">Download IPA</a></main></body></html>'''
Path("artifacts/index.html").write_text(page, encoding="utf-8")
PY
put artifacts/index.html index.html 'text/html; charset=utf-8'
[[ -n "$short_base" ]] || page_url="$(s3 presign "s3://${R2_BUCKET}/${prefix}/index.html" --expires-in "$ttl")"

printf '%s\n' "$page_url" > artifacts/install-link.txt
echo "Private install page (expires in $((ttl / 3600))h). Open on your iPhone in Safari:"
echo "$page_url"
