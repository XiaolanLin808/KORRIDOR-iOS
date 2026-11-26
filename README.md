# Private iPhone build

This folder is a reconstructed Unity 6.2.14f1 project with private iOS touch controls. Keep the repository private: it contains the game's assets and decompiled scripts.

## Controls

- Drag on the play area to steer horizontally.
- Use the lower-left arrows for continuous left/right movement.
- Tap **HOLY** at the lower right to trigger the game's right-click ability.

The overlay is shown during gameplay and boss fights. The build targets landscape iPhone screens.

## GitHub Actions setup

1. Open the [private KORRIDOR-iOS repository](https://github.com/XiaolanLin808/KORRIDOR-iOS).
2. In repository **Settings → Secrets and variables → Actions**, add `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD`. For a Unity Personal license, `UNITY_LICENSE` is the contents of the locally activated `.ulf` file. GameCI documents the activation steps [here](https://game.ci/docs/github/activation/).
3. Open **Actions → Build unsigned iOS IPA → Run workflow**.
4. Download the `KORRIDOR-unsigned-ipa-*` artifact from the completed run.
5. Sign the IPA with your own Apple account using a sideloading tool before installing it on your iPhone.

The workflow creates an unsigned IPA; it does not use or store an Apple signing certificate. A Unity license and GitHub Actions access are required for the cloud build. The first run imports the full asset set and can take a while.

## CircleCI setup

CircleCI builds are configured in `.circleci/config.yml` and run only when manually triggered with the `run_ios_build` pipeline parameter enabled. The Unity orb exports both device and simulator Xcode projects; the macOS job signs the device IPA with the existing ad hoc profile, launches the simulator build, and stores the IPA and screenshot as CircleCI artifacts. The OTA page files are not modified by this workflow.

Create a CircleCI context named `korridor` and add these environment variables as secrets:

- `UNITY_LICENSE` — base64-encoded contents of the activated Unity `.ulf` file.
- `UNITY_EMAIL` and `UNITY_PASSWORD` — your Unity sign-in credentials.
- `IOS_P12_BASE64` — base64-encoded signing `.p12` file.
- `IOS_P12_PASSWORD` — password for the `.p12` file.
- `IOS_PROFILE_BASE64` — base64-encoded ad hoc `.mobileprovision` file.

After the context is configured, trigger a pipeline with `run_ios_build` set to `true`. Download `KORRIDOR-signed.ipa` and `KORRIDOR-simulator.png` from the completed macOS job's Artifacts tab. CircleCI free credits stop builds when exhausted; leave paid billing disabled.

## OpenCode

OpenCode CLI is installed on the Windows machine. From this project folder, run `opencode`. The project config uses OpenRouter's Nemotron 3.5 Lightning for the default coding model; use `/models` to switch the session to `openrouter/nvidia/nemotron-3-ultra-550b-a55b` for more demanding work. You can also ask the default agent to use the `nemotron-ultra` subagent for a separate Ultra analysis.

OpenCode reads `OPENROUTER_API_KEY` from the Windows user environment. Start a new terminal after setting or changing the variable. The key is intentionally not stored in this repository. The configured model IDs are the paid OpenRouter endpoints; the free endpoint pages advise against sending confidential project data to those variants.
# Cloudflare R2 OTA publishing

The CircleCI `package-and-smoke-test-ios` job can publish the signed IPA and an
OTA install page to R2 after signing and simulator smoke testing. Add the
following variables to the existing CircleCI context named `korridor`:

| Name | Value |
| --- | --- |
| `R2_ACCOUNT_ID` | Cloudflare account ID that owns the bucket |
| `R2_BUCKET` | R2 bucket name |
| `R2_ACCESS_KEY_ID` | R2 S3 API access key ID |
| `R2_SECRET_ACCESS_KEY` | R2 S3 API secret access key (mark as secret) |
| `R2_PUBLIC_BASE_URL` | Public bucket URL, with no trailing slash |

Create an R2 S3 API token scoped to this bucket with Object Read & Write. This
is different from a Cloudflare dashboard/API token. Enable public access for
the bucket and set `R2_PUBLIC_BASE_URL` to its public URL. For production CDN
caching and controls, connect a domain you own to the bucket and use that
domain; Cloudflare's `r2.dev` public URL is rate-limited and intended for
development.

When all five variables are present, CircleCI uploads a versioned IPA,
`manifest.plist`, and `index.html`. The install page is served from
`R2_PUBLIC_BASE_URL/`. If any variable is absent, the publish step skips and
the IPA remains available as a CircleCI artifact.
