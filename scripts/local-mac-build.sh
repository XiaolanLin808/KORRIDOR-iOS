#!/usr/bin/env bash
# Build and sign the KORRIDOR IPA on your own Mac: the same steps as CircleCI, no credits.
#
#   bash scripts/local-mac-build.sh path/to/signing.p12 path/to/profile.mobileprovision
#
# Needs: Unity 6000.2.14f1 with iOS Build Support (Unity Hub), Xcode.
# Asks for the .p12 password once; it is never written to disk.
# Output: artifacts/KORRIDOR-signed.ipa (+ a Simulator screenshot).
# Re-runs are fast: Unity keeps its import cache in Library/ between builds.
set -euo pipefail
cd "$(dirname "$0")/.."

p12="${1:?usage: $0 signing.p12 profile.mobileprovision}"
profile="${2:?usage: $0 signing.p12 profile.mobileprovision}"
editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.2.14f1/Unity.app/Contents/MacOS/Unity}"
[ -x "$editor" ] || { echo "Unity 6000.2.14f1 not found at $editor (set UNITY_EDITOR)"; exit 1; }

read -r -s -p "Password for $(basename "$p12"): " IOS_P12_PASSWORD; echo
export IOS_P12_PASSWORD
export IOS_P12_BASE64="$(base64 < "$p12")"
export IOS_PROFILE_BASE64="$(base64 < "$profile")"

export IOS_SIMULATOR="${IOS_SIMULATOR:-1}"   # local minutes are free: keep the smoke test
echo "== Exporting Xcode projects (first run imports every asset: ~30 min; later runs: minutes)"
"$editor" -quit -batchmode -nographics -projectPath "$PWD" -buildTarget iOS \
  -executeMethod IosExport.Build -logFile - 2>&1 | tee unity-export.log
if grep -q "Shader error in" unity-export.log; then
  echo "Shader errors in the export (would render white on the phone):"; grep -m 20 "Shader error in" unity-export.log
  exit 1
fi

echo "== Signing the IPA and running the Simulator smoke test"
# package-ios.sh (written for throwaway CI machines) replaces the keychain search list with a
# temporary signing keychain. Restore this Mac's own list afterwards, even on failure.
saved_keychains=()
while IFS= read -r k; do k="${k//\"/}"; k="${k#"${k%%[![:space:]]*}"}"; [ -n "$k" ] && saved_keychains+=("$k"); done \
  < <(security list-keychains -d user)
trap 'security list-keychains -d user -s "${saved_keychains[@]}"' EXIT
bash scripts/ci/package-ios.sh

ls -lh artifacts/KORRIDOR-signed.ipa
echo "Install: drag the IPA onto your iPhone in Finder (or Apple Configurator), or upload it with"
echo "scripts/ci/upload-ota-r2.sh for an expiring install link."
