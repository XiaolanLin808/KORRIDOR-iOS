#!/bin/bash
set -euo pipefail

workspace="$(pwd)"
# Per-game settings (defaults are KORRIDOR's). IOS_BUNDLE_ID must match the provisioning profile.
app_name="${APP_NAME:-KORRIDOR}"
expected_bundle="${IOS_BUNDLE_ID:-com.apps.epid}"
device_project="$(find Builds/iOS/Device -maxdepth 2 -name '*.xcodeproj' -print -quit)"
simulator_project="$(find Builds/iOS/Simulator -maxdepth 2 -name '*.xcodeproj' -print -quit 2>/dev/null || true)"
if [[ -z "$device_project" ]]; then
  echo "Unity did not export the device Xcode project (Builds/iOS/Device)." >&2
  exit 1
fi
# The Simulator project is optional (IOS_SIMULATOR=1 at export time); without it the smoke test is skipped.

temp_dir="${TMPDIR:-/tmp}"
signing_dir="$temp_dir/ios-signing"
mkdir -p "$signing_dir" "$HOME/Library/MobileDevice/Provisioning Profiles" "$workspace/artifacts"
printf '%s' "$IOS_P12_BASE64" | base64 --decode > "$signing_dir/signing.p12"
printf '%s' "$IOS_PROFILE_BASE64" | base64 --decode > "$signing_dir/profile.mobileprovision"
security cms -D -i "$signing_dir/profile.mobileprovision" -o "$signing_dir/profile.plist"

team_id=$(/usr/libexec/PlistBuddy -c 'Print :TeamIdentifier:0' "$signing_dir/profile.plist")
profile_uuid=$(/usr/libexec/PlistBuddy -c 'Print :UUID' "$signing_dir/profile.plist")
profile_name=$(/usr/libexec/PlistBuddy -c 'Print :Name' "$signing_dir/profile.plist")
profile_bundle=$(/usr/libexec/PlistBuddy -c 'Print :Entitlements:application-identifier' "$signing_dir/profile.plist")
profile_bundle="${profile_bundle#*.}"
if [[ "$profile_bundle" != "$expected_bundle" ]]; then
  echo "The provisioning profile does not match the configured bundle identifier." >&2
  exit 1
fi
/usr/libexec/PlistBuddy -c 'Print :Entitlements:application-identifier' "$signing_dir/profile.plist" >/dev/null
cp "$signing_dir/profile.mobileprovision" "$HOME/Library/MobileDevice/Provisioning Profiles/$profile_uuid.mobileprovision"

# How the app is distributed decides the export method Xcode has to use:
# enterprise profiles (ProvisionsAllDevices) export as "enterprise", profiles with a device
# list as "ad-hoc", store profiles as "app-store".
export_method="app-store"
if /usr/libexec/PlistBuddy -c 'Print :ProvisionsAllDevices' "$signing_dir/profile.plist" >/dev/null 2>&1; then
  export_method="enterprise"
elif /usr/libexec/PlistBuddy -c 'Print :ProvisionedDevices' "$signing_dir/profile.plist" >/dev/null 2>&1; then
  export_method="ad-hoc"
fi
echo "Export method: $export_method"

keychain_path="$temp_dir/ios-signing.keychain-db"
keychain_password="$(openssl rand -hex 24)"
cleanup() { security delete-keychain "$keychain_path" >/dev/null 2>&1 || true; }
trap cleanup EXIT
security create-keychain -p "$keychain_password" "$keychain_path"
security set-keychain-settings -lut 21600 "$keychain_path"
security unlock-keychain -p "$keychain_password" "$keychain_path"
security import "$signing_dir/signing.p12" -k "$keychain_path" -P "$IOS_P12_PASSWORD" -T /usr/bin/codesign -T /usr/bin/security
security set-key-partition-list -S apple-tool:,apple:,codesign: -s -k "$keychain_password" "$keychain_path"
security list-keychains -d user -s "$keychain_path"

# The exact name of the certificate in the p12 ("iPhone Distribution: ..." or "Apple Distribution: ...").
# Xcode matches signing identities by name, so use whatever this certificate is called.
signing_identity=$(security find-identity -v -p codesigning "$keychain_path" | sed -n 's/.*"\(.*\)".*/\1/p' | head -1)
if [[ -z "$signing_identity" ]]; then
  echo "The signing certificate in the p12 is not usable for code signing." >&2
  exit 1
fi
echo "Signing identity: $signing_identity"

scheme="$(basename "$device_project" .xcodeproj)"
archive_path="$workspace/Builds/$app_name.xcarchive"
export_path="$workspace/artifacts/signed-ipa"
options_path="$temp_dir/export-options.plist"
mkdir -p "$export_path"

PROJECT_PATH="$device_project" IOS_TEAM_ID="$team_id" IOS_PROFILE_NAME="$profile_name" IOS_SIGN_IDENTITY="$signing_identity" python3 <<'PY'
import os
import re
from pathlib import Path

project = Path(os.environ["PROJECT_PATH"]) / "project.pbxproj"
text = project.read_text()

def object_block(object_id):
    match = re.search(rf"(?m)^\s*{re.escape(object_id)} /\*.*?\*/ = \{{", text)
    if not match:
        raise SystemExit(f"Could not find Xcode project object {object_id}")
    start = match.end() - 1
    depth = 0
    for index in range(start, len(text)):
        if text[index] == "{":
            depth += 1
        elif text[index] == "}":
            depth -= 1
            if depth == 0:
                return match.start(), index + 1, text[match.start():index + 1]
    raise SystemExit(f"Unclosed Xcode project object {object_id}")

target_id = None
for candidate in re.finditer(r"(?m)^\s*([A-F0-9]{24}) /\* Unity-iPhone \*/ = \{", text):
    _, _, block = object_block(candidate.group(1))
    if "isa = PBXNativeTarget;" in block:
        target_id = candidate.group(1)
        break
if not target_id:
    raise SystemExit("Could not find the Unity-iPhone application target")

_, _, target = object_block(target_id)
config_match = re.search(r"buildConfigurationList = ([A-F0-9]{24})", target)
if not config_match:
    raise SystemExit("Could not find Unity-iPhone build configurations")
_, _, config_list = object_block(config_match.group(1))
list_match = re.search(r"buildConfigurations = \((.*?)\);", config_list, re.S)
if not list_match:
    raise SystemExit("Could not read Unity-iPhone build configuration IDs")
config_ids = re.findall(r"[A-F0-9]{24}", list_match.group(1))
if not config_ids:
    raise SystemExit("Unity-iPhone has no build configurations")

updates = {
    "CODE_SIGN_STYLE": "Manual",
    "CODE_SIGN_IDENTITY": os.environ["IOS_SIGN_IDENTITY"],
    "DEVELOPMENT_TEAM": os.environ["IOS_TEAM_ID"],
    "PROVISIONING_PROFILE_SPECIFIER": os.environ["IOS_PROFILE_NAME"],
}
for config_id in config_ids:
    start, end, block = object_block(config_id)
    settings_match = re.search(r"buildSettings = \{(.*?)\n\s*\};", block, re.S)
    if not settings_match:
        raise SystemExit(f"Could not find build settings for {config_id}")
    settings = settings_match.group(1)
    for key, value in updates.items():
        pattern = rf"(?m)^\s*{re.escape(key)} = .*?;\s*$"
        line = f'\t\t\t\t{key} = "{value}";'
        if re.search(pattern, settings):
            settings = re.sub(pattern, line, settings)
        else:
            settings += "\n" + line
    block = block[:settings_match.start(1)] + settings + block[settings_match.end(1):]
    text = text[:start] + block + text[end:]
project.write_text(text)
PY

plutil -lint "$device_project/project.pbxproj"

# Optional compile cache (USE_CCACHE=1 and ccache installed): most of the archive time is compiling
# IL2CPP's generated C++, which is mostly identical between builds. Keep CCACHE_DIR across runs.
compiler_settings=()
if [[ "${USE_CCACHE:-0}" == 1 ]] && command -v ccache >/dev/null 2>&1; then
  wrap_dir="$temp_dir/ccache-bin"
  mkdir -p "$wrap_dir"
  printf '#!/bin/sh\nexec ccache "%s" "$@"\n' "$(xcrun -f clang)" > "$wrap_dir/clang"
  printf '#!/bin/sh\nexec ccache "%s" "$@"\n' "$(xcrun -f clang++)" > "$wrap_dir/clang++"
  chmod +x "$wrap_dir/clang" "$wrap_dir/clang++"
  export CCACHE_BASEDIR="$workspace" CCACHE_COMPILERCHECK=content CCACHE_MAXSIZE="${CCACHE_MAXSIZE:-2G}"
  export CCACHE_SLOPPINESS=pch_defines,time_macros,include_file_mtime,include_file_ctime,modules,clang_index_store,system_headers
  ccache --zero-stats >/dev/null
  compiler_settings=(CC="$wrap_dir/clang" CXX="$wrap_dir/clang++" LD="$(xcrun -f clang)" LDPLUSPLUS="$(xcrun -f clang++)")
  echo "Using ccache ($(ccache --version | head -1)) in ${CCACHE_DIR:-the default directory}"
fi

xcodebuild \
  -project "$device_project" \
  -scheme "$scheme" \
  -configuration Release \
  -destination 'generic/platform=iOS' \
  -archivePath "$archive_path" \
  CODE_SIGN_STYLE=Manual \
  CODE_SIGN_IDENTITY="$signing_identity" \
  DEVELOPMENT_TEAM="$team_id" \
  ${compiler_settings[@]+"${compiler_settings[@]}"} \
  archive
if ((${#compiler_settings[@]})); then ccache --show-stats | grep -iE "hits|misses|cache size" || true; fi

python3 - "$options_path" "$team_id" "$profile_name" "$expected_bundle" "$export_method" <<'PY'
import plistlib
import sys

path, team_id, profile_name, bundle_id, method = sys.argv[1:]
options = {
    "method": method,
    "signingStyle": "manual",
    "teamID": team_id,
    "provisioningProfiles": {bundle_id: profile_name},
    "stripSwiftSymbols": True,
}
with open(path, "wb") as output:
    plistlib.dump(options, output)
PY

xcodebuild -exportArchive -archivePath "$archive_path" -exportPath "$export_path" -exportOptionsPlist "$options_path"
ipa_path="$(find "$export_path" -maxdepth 1 -name '*.ipa' -print -quit)"
if [[ -z "$ipa_path" ]]; then
  echo "Xcode did not produce a signed IPA." >&2
  exit 1
fi

verify_dir="$temp_dir/ipa-verification"
mkdir -p "$verify_dir"
ditto -x -k "$ipa_path" "$verify_dir"
app_path="$(find "$verify_dir/Payload" -maxdepth 1 -name '*.app' -print -quit)"
if [[ -z "$app_path" ]]; then
  echo "Signed IPA is missing its Payload app bundle." >&2
  exit 1
fi
codesign --verify --deep --strict "$app_path"
security cms -D -i "$app_path/embedded.mobileprovision" -o "$verify_dir/embedded-profile.plist"
signed_bundle=$(/usr/libexec/PlistBuddy -c 'Print :CFBundleIdentifier' "$app_path/Info.plist")
profile_bundle=$(/usr/libexec/PlistBuddy -c 'Print :Entitlements:application-identifier' "$verify_dir/embedded-profile.plist")
profile_bundle="${profile_bundle#*.}"
if [[ "$signed_bundle" != "$expected_bundle" || "$profile_bundle" != "$signed_bundle" ]]; then
  echo "The signed app identifier does not match the embedded provisioning profile." >&2
  exit 1
fi
mv "$ipa_path" "$workspace/artifacts/$app_name-signed.ipa"

if [[ -z "$simulator_project" ]]; then
  echo "No Simulator project exported: skipping the Simulator smoke test."
  exit 0
fi

simulator_scheme="$(basename "$simulator_project" .xcodeproj)"
simulator_udid="$(xcrun simctl list devices available -j | python3 -c 'import json,sys; d=json.load(sys.stdin); print(next(x["udid"] for group in d["devices"].values() for x in group if x["name"].startswith("iPhone")))')"
derived_data="$temp_dir/$app_name-simulator-build"
xcodebuild \
  -project "$simulator_project" \
  -scheme "$simulator_scheme" \
  -configuration Release \
  -sdk iphonesimulator \
  -destination "platform=iOS Simulator,id=$simulator_udid" \
  -derivedDataPath "$derived_data" \
  CODE_SIGNING_ALLOWED=NO \
  build

app_path="$(find "$derived_data/Build/Products/Release-iphonesimulator" -maxdepth 1 -name '*.app' -print -quit 2>/dev/null || true)"
if [[ -z "$app_path" || ! -d "$app_path" ]]; then
  echo "Xcode did not produce the simulator app bundle." >&2
  exit 1
fi
xcrun simctl boot "$simulator_udid" 2>/dev/null || true
xcrun simctl bootstatus "$simulator_udid" -b
xcrun simctl install "$simulator_udid" "$app_path"
xcrun simctl launch "$simulator_udid" "$expected_bundle"
sleep 20
xcrun simctl io "$simulator_udid" screenshot "$workspace/artifacts/$app_name-simulator.png"
