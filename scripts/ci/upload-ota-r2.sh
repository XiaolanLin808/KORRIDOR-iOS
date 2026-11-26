#!/usr/bin/env bash
set -euo pipefail

required=(R2_ACCOUNT_ID R2_BUCKET R2_ACCESS_KEY_ID R2_SECRET_ACCESS_KEY R2_PUBLIC_BASE_URL)
missing=()
for name in "${required[@]}"; do
  if [[ -z "${!name:-}" ]]; then
    missing+=("$name")
  fi
done
if ((${#missing[@]})); then
  echo "Skipping R2 publish; add these environment variables to CircleCI context korridor: ${missing[*]}"
  exit 0
fi

ipa="artifacts/KORRIDOR-signed.ipa"
if [[ ! -f "$ipa" ]]; then
  echo "Signed IPA not found at $ipa" >&2
  exit 1
fi

public_base="${R2_PUBLIC_BASE_URL%/}"
export R2_PUBLIC_BASE_URL="$public_base"
python3 - "$ipa" <<'PY'
import os
import plistlib
import sys
import zipfile
from pathlib import Path

ipa = Path(sys.argv[1])
with zipfile.ZipFile(ipa) as archive:
    info_path = next(name for name in archive.namelist() if name.startswith("Payload/") and name.endswith(".app/Info.plist"))
    info = plistlib.loads(archive.read(info_path))
version = str(info.get("CFBundleShortVersionString", "1.0"))
build = str(info.get("CFBundleVersion", "1"))
base = os.environ["R2_PUBLIC_BASE_URL"]
ipa_url = f"{base}/KORRIDOR-{version}-{build}.ipa"
manifest = {
    "items": [{
        "assets": [{"kind": "software-package", "url": ipa_url}],
        "metadata": {
            "bundle-identifier": str(info["CFBundleIdentifier"]),
            "bundle-version": build,
            "kind": "software",
            "title": "KORRIDOR",
        },
    }]
}
Path("artifacts/manifest.plist").write_bytes(plistlib.dumps(manifest, fmt=plistlib.FMT_XML, sort_keys=False))
Path("artifacts/ipa-object-name").write_text(ipa_url.rsplit("/", 1)[1] + "\n", encoding="utf-8")
html = f'''<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>KORRIDOR iPhone install</title>
<style>:root{{color-scheme:dark;font:17px -apple-system,BlinkMacSystemFont,"Segoe UI",sans-serif;background:#111;color:#eee}}body{{margin:0;min-height:100vh;display:grid;place-items:center}}main{{width:min(88vw,420px);padding:32px;border:1px solid #383838;border-radius:20px;background:#1b1b1b;text-align:center}}p{{color:#bbb;line-height:1.5}}a{{display:block;margin-top:24px;padding:16px 20px;border-radius:12px;background:#2878ff;color:white;text-decoration:none;font-weight:700}}</style></head>
<body><main><h1>KORRIDOR</h1><p>Tap below to install this signed build on your iPhone.</p>
<a href="itms-services://?action=download-manifest&amp;url={base}/manifest.plist">Install on iPhone</a></main></body></html>'''
Path("artifacts/index.html").write_text(html, encoding="utf-8")
Path("artifacts/KORRIDOR-latest.ipa.url").write_text(ipa_url + "\n", encoding="utf-8")
PY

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
ipa_object_name="$(cat artifacts/ipa-object-name)"
aws s3 cp "$ipa" "s3://${R2_BUCKET}/${ipa_object_name}" --endpoint-url "$endpoint" --no-progress --cache-control 'public,max-age=31536000,immutable'
aws s3 cp artifacts/manifest.plist "s3://${R2_BUCKET}/manifest.plist" --endpoint-url "$endpoint" --no-progress --content-type application/xml --cache-control 'no-cache,max-age=0,must-revalidate'
aws s3 cp artifacts/index.html "s3://${R2_BUCKET}/index.html" --endpoint-url "$endpoint" --no-progress --content-type text/html --cache-control 'no-cache,max-age=0,must-revalidate'

echo "OTA install page published at ${R2_PUBLIC_BASE_URL}/"
