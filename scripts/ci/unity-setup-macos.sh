#!/usr/bin/env bash
# Install Unity (with iOS Build Support) and activate a Unity Personal license on a CI Mac.
# Used by GitHub Actions and Codemagic. The method is the one game-ci/unity's CircleCI orb uses,
# which is proven on this project: Unity's standalone CLI installs the Editor (the Hub's headless
# installer is deprecated and refuses to install Editors), and activation uses email + password +
# the serial extracted from the Personal .ulf.
#
# Env in:  UNITY_LICENSE (.ulf contents, raw or base64), UNITY_EMAIL, UNITY_PASSWORD,
#          optional UNITY_SERIAL, UNITY_EDITOR_VERSION, UNITY_CHANGESET
# Out:     prints UNITY_EDITOR=<path> as its last line
set -euo pipefail

version="${UNITY_EDITOR_VERSION:-6000.2.14f1}"
changeset="${UNITY_CHANGESET:-589824c1fc31}"
editors="/Applications/Unity/Hub/Editor"
editor="$editors/$version/Unity.app/Contents/MacOS/Unity"

# Unity CLI, pinned and hash-checked (values from game-ci/unity orb 2.0.1).
cli_version="1.0.0"
cli_bin="$HOME/.unity/bin"
case "$(uname -m)" in
  arm64)  arch=arm64;  platform=darwin-arm64; sha=de6cb46c1ac1871d524965ed2ed5f14e1eb13b4fc25210a209a55c0b1154014f ;;
  x86_64) arch=x86_64; platform=darwin-x64;   sha=2ce9f3cbdc537e4468f178382749508eca7c611cf4b304cc23395c63321a7d96 ;;
  *) echo "Unsupported architecture $(uname -m)" >&2; exit 1 ;;
esac
export PATH="$cli_bin:$PATH"

retry() {  # Unity's login servers rate-limit; back off 15s, 30s, 60s, 120s
  local attempt=1 delay=15
  until "$@"; do
    [ "$attempt" -ge 5 ] && return 1
    echo "Attempt $attempt failed; retrying in ${delay}s" >&2
    sleep "$delay"; attempt=$((attempt + 1)); delay=$((delay * 2))
  done
}
mask_serial() { sed -E 's/[A-Z0-9]{2}(-[A-Z0-9]{4}){5}/[masked]/g'; }

if [ ! -x "$editor" ]; then
  if ! command -v unity >/dev/null; then
    tmp="$(mktemp)"
    curl -fsSL --retry 3 -o "$tmp" "https://public-cdn.cloud.unity3d.com/hub/prod/cli/$cli_version/unity-$platform"
    [ "$(shasum -a 256 "$tmp" | cut -d ' ' -f 1)" = "$sha" ] || { echo "Unity CLI hash mismatch; refusing to run it" >&2; exit 1; }
    mkdir -p "$cli_bin"; install -m 755 "$tmp" "$cli_bin/unity"; rm -f "$tmp"
  fi
  sudo mkdir -p "$editors"; sudo chown -R "$(id -u):$(id -g)" "$editors"
  unity install-path --set "$editors" --non-interactive
  unity install "$version" --changeset "$changeset" --module ios --child-modules \
    --architecture "$arch" --accept-eula --non-interactive
fi
[ -x "$editor" ] || { echo "Unity $version was not installed" >&2; exit 1; }
[ -d "$editors/$version/PlaybackEngines/iOSSupport" ] || { echo "iOS Build Support missing" >&2; exit 1; }

serial="${UNITY_SERIAL:-}"
if [ -z "$serial" ] && [ -n "${UNITY_LICENSE:-}" ]; then
  lic="$UNITY_LICENSE"
  case "$lic" in *DeveloperData*) ;; *) lic="$(printf '%s' "$lic" | tr -d '[:space:]' | base64 --decode)" ;; esac
  serial="$(printf '%s\n' "$lic" | sed -n 's/.*<DeveloperData Value="\([^"]*\)".*/\1/p' | base64 --decode | tail -c +5)"
fi
serial="${serial//[[:space:]]/}"
[ "${#serial}" -ge 8 ] || { echo "No Unity serial: set UNITY_SERIAL or UNITY_LICENSE" >&2; exit 1; }
: "${UNITY_EMAIL:?set UNITY_EMAIL}" "${UNITY_PASSWORD:?set UNITY_PASSWORD}"

sudo mkdir -p "/Library/Application Support/Unity"; sudo chmod -R 777 "/Library/Application Support/Unity"
activate() {
  "$editor" -batchmode -quit -nographics -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD" \
    -serial "$serial" -logFile - | mask_serial || return 1
  [ -f "/Library/Application Support/Unity/Unity_lic.ulf" ]
}
retry activate || { echo "Unity activation failed: check UNITY_EMAIL / UNITY_PASSWORD / license" >&2; exit 1; }
echo "Unity activated."
echo "UNITY_EDITOR=$editor"
