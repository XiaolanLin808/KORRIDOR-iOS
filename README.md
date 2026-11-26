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

## OpenCode

OpenCode CLI is installed on the Windows machine. From this project folder, run `opencode`. The project config uses OpenRouter's Nemotron 3.5 Lightning for the default coding model; use `/models` to switch the session to `openrouter/nvidia/nemotron-3-ultra-550b-a55b` for more demanding work. You can also ask the default agent to use the `nemotron-ultra` subagent for a separate Ultra analysis.

OpenCode reads `OPENROUTER_API_KEY` from the Windows user environment. Start a new terminal after setting or changing the variable. The key is intentionally not stored in this repository. The configured model IDs are the paid OpenRouter endpoints; the free endpoint pages advise against sending confidential project data to those variants.
