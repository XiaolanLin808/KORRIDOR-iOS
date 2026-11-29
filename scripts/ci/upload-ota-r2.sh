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
prefix="builds/${version}-${build}-${CIRCLE_BUILD_NUM:-local}"

# 1. IPA (private object) -> presigned URL.
s3 cp "$ipa" "s3://${R2_BUCKET}/${prefix}/$app_name.ipa" --no-progress \
  --content-type application/octet-stream
ipa_url="$(s3 presign "s3://${R2_BUCKET}/${prefix}/$app_name.ipa" --expires-in "$ttl")"

# 2. Manifest pointing at the presigned IPA URL -> presigned URL.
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
s3 cp artifacts/manifest.plist "s3://${R2_BUCKET}/${prefix}/manifest.plist" --no-progress \
  --content-type application/xml --cache-control 'no-store'
manifest_url="$(s3 presign "s3://${R2_BUCKET}/${prefix}/manifest.plist" --expires-in "$ttl")"

# 3. Install page with the itms-services link -> presigned URL (the one link you open on the phone).
APP_NAME="$app_name" MANIFEST_URL="$manifest_url" python3 - <<'PY'
import html, os
from pathlib import Path
from urllib.parse import quote
name = html.escape(os.environ["APP_NAME"])
itms = "itms-services://?action=download-manifest&url=" + quote(os.environ["MANIFEST_URL"], safe="")
page = f'''<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="robots" content="noindex,nofollow"><meta name="referrer" content="no-referrer">
<title>{name} install</title>
<style>:root{{color-scheme:dark;font:17px -apple-system,BlinkMacSystemFont,"Segoe UI",sans-serif;background:#111;color:#eee}}body{{margin:0;min-height:100vh;display:grid;place-items:center}}main{{width:min(88vw,420px);padding:32px;border:1px solid #383838;border-radius:20px;background:#1b1b1b;text-align:center}}p{{color:#bbb;line-height:1.5}}a{{display:block;margin-top:24px;padding:16px 20px;border-radius:12px;background:#2878ff;color:white;text-decoration:none;font-weight:700}}</style></head>
<body><main><h1>{name}</h1><p>Private build. This link expires.</p>
<a href="{html.escape(itms, quote=True)}">Install on iPhone</a></main></body></html>'''
Path("artifacts/index.html").write_text(page, encoding="utf-8")
PY
s3 cp artifacts/index.html "s3://${R2_BUCKET}/${prefix}/index.html" --no-progress \
  --content-type 'text/html; charset=utf-8' --cache-control 'no-store'
page_url="$(s3 presign "s3://${R2_BUCKET}/${prefix}/index.html" --expires-in "$ttl")"

printf '%s\n' "$page_url" > artifacts/install-link.txt
echo "Private install page (expires in $((ttl / 3600))h). Open on your iPhone in Safari:"
echo "$page_url"
