# Phoenix Wright: Ace Attorney Trilogy - xMod

**English** | [Español](README_es.md) | [Italiano](README_it.md) | [Português (BR)](README_pt.md) | [Français](README_fr.md) | [Deutsch](README_de.md) | [日本語](README_ja.md) | [한국어](README_ko.md) | [简体中文](README_zh_cn.md) | [繁體中文](README_zh_tw.md)

**PWTrilogy-xMod** is a community-driven expansion and content update designed to turn *Phoenix Wright: Ace Attorney Trilogy* into the **definitive edition** of the game.

It is a comprehensive mod that enhances the experience with new interactive rooms, Quality of Life (QoL) improvements, classic art and dialogue restorations, dynamic orchestral soundtrack, native support for Linux (Steam Deck), Windows, and Android, and multilingual coexistence without altering CAPCOM's official languages.

---

## Key Features

### New Coexisting Languages
- **European Spanish**: Translation, graphical user interface, and dubbed voices adapted by **Traducciones Kurain**.
- **Italian**: Full localization developed by **Dragon Punk Team**.

### Interactive Accolades Gallery
![alt text](image-1.png)
- New interactive room in the **Gallery** menu featuring 3D display cases and frames by category (bronze, silver, and gold).
- **Two-way Steam synchronization**: Automatically detects and syncs achievements unlocked on Steam, and allows uploading accolades earned while playing offline to your account.
- In-game popup notifications upon unlocking accolades.

### Dialogue History & Evidence Tracker
![alt text](image.png)
- **Dialogue History**: Review previous conversations, testimonies, choices, and presented evidence at any time during gameplay.
- **Evidence Tracker**: Marks evidence and profiles as **New** or **Seen** when presenting them to characters during investigations across all three games (toggleable anytime in **Options** $\rightarrow$ **Game Settings**).

### In-Game Orchestral Soundtrack
- New in-game option to toggle seamlessly between the original soundtrack and orchestral arrangements throughout the story without restarting the current track.

### Expanded Music Room & Action Studio
![alt text](image-2.png)
- **Expanded Music Room**: Adds *"Gyakuten Meets Orchestra"*, a dedicated *"Phoenix Wright: Ace Attorney Trilogy"* album, completed *Jazz* / *Piano* tracks, and 3 restored unused tracks across all 11 languages.
- **Expanded Action Studio**: Restores dozens of unused and missing character poses with their official names, plus bonus animations for Maya Fey, Mia Fey (channeled by Pearl), Will Powers, Richard Wellington, and Miles Edgeworth.

### Quality of Life & Classic Restorations
- **Localized Game Over Doors & Retry**: Embossed metallic doors localized in all 11 languages (including gendered *Culpado* / *Culpada* in Portuguese) with smooth retry checkpoints before your last choice.
- **Hide UI, Classic Phoenix Voices & Screen Flash**: Hide dialogue boxes and UI for clean screenshots, switch Phoenix's English voice between **Modern** and **Classic** in **Options** $\rightarrow$ **Language**, and tone down white flashes in **Options** $\rightarrow$ **Game Settings**.
- **Psyche-Locks, Health & Achievements**: Faster Psyche-Lock entry in *Justice for All*, saving during Psyche-Locks, full health refills between segments, and fairer Chapter Select / Story Mode achievement handling.
- **Art, Sprite, Dialogue & Voice Restorations**: Classic GBA breakdown for Furio Tigre, uncropped HD artwork, crisp courthouse backgrounds, restored missing dialogues and scene-establishing shots, and restored *"Hold it!"* clips for Edgeworth (1-5) and Mia (2-4).

### Native Multiplatform Support (PC & Android)
- **Native Linux (64-bit)**: Native executable and libraries with Vulkan/OpenGL rendering, ideal for Linux desktops and **Steam Deck**.
- **Windows (64-bit and 32-bit)**: 64-bit runtimes for modern processors. The original 32-bit runtime is preserved for full compatibility.
- **Android**: Unified native app (`PWAAT.apk`) with touch-adapted UI, automatic verification against the official Google Play installation, and self-patching OBB setup.

### Self-Contained Universal Patcher & Auto-Updates (PWTrilogyPatcher)
- Avalonia UI graphical interface translated into the game's **10 languages** (Spanish, Italian, English, Português-BR, Français, Deutsch, 日本語, 한국어, 简体中文, 繁體中文).
- **Integrated Encrypted Payload**: Every release only publishes the encrypted patcher binaries (`AATrilogyPatcher-linux` / `AATrilogyPatcher.exe` containing AES-256 `patch_payload.bin` keyed by retail `PWAAT.exe`'s SHA-256, and `Patch-Android.bin` on Android) — never unencrypted `Patch-Steam.zip` assets (plus automatic Steam Linux launch options `-- %command%`).
- **Configurable Auto-Updates (PC & Android)**:
  - On first launch (or when migrating an existing save), the game asks whether you want to enable automatic update checks.
  - You can toggle **Auto-Updates** anytime from the **Main Title** $\rightarrow$ **Options** $\rightarrow$ **Game Settings** menu (changing and saving immediately triggers a new check when returning to the Title screen).
  - The update source URL is never hardcoded: it resolves at runtime from `update_url.txt` (next to the game executable on PC or inside the app external files directory on Android) or falls back to the compile-time `PWAAT_UPDATE_URL` environment variable.
  - On PC, when an update is accepted, the game downloads the new release's `AATrilogyPatcher-*` binary and runs it with `-u`, decrypting the updated `patch_payload.bin` against your retail `PWAAT.exe` / `PWAAT.exe_ori` in-place.
  - On Android, installing the unified `PWAAT.apk` alongside the original game automatically downloads/applies the OBB payload (`Patch-Android.bin`) and supports APK/OBB self-updates.

---

## Installation Instructions

1. Head over to the **[Latest Releases](https://github.com/CTPache/PWTrilogy-xMod/releases/latest)** tab.
2. Download the installer for your platform:
   - **Windows**: Download `AATrilogyPatcher.exe`.
   - **Linux / Steam Deck**: Download `AATrilogyPatcher-linux`.
   - **Android**: Make sure the official Google Play Store version (`jp.co.capcom.gyakusai123`) is installed on your device, then install `PWAAT.apk` (on first launch it automatically validates your installation, downloads `Patch-Android.bin`, and generates the patched OBB).
3. On PC, run the patcher:
   - On Linux or Steam Deck, make sure to grant it execution permissions before running it:
     ```bash
     chmod +x AATrilogyPatcher-linux
     ./AATrilogyPatcher-linux
     ```
4. The patcher will automatically detect your Steam installation path. If it doesn't, or if you use a custom path, enter the directory manually.
5. Select the appropriate target version (Windows 32-bit, Windows 64-bit, or Linux 64-bit) and click **"Patch"**.
6. Once finished, launch the game. If it boots in another language, switch it to your preferred one in the **Options** $\rightarrow$ **Language** menu.
   - On Linux, the patcher configures Steam launch options automatically if Steam is closed; otherwise, copy the launch options shown in the UI (including `-- %command%`) into Steam Properties:
   ```
   sh -c 'exec ./PWAAT.x86_64' -- %command%
   ```

---

## In-Game Release Notes & Auto-Updater CLI

Upon launching the game for the first time after applying the xMod, an update dialogue will automatically display release notes in your active language, summarizing all newly added features.

### Building from Source & Headless Update Mode

```bash
PWAAT_UPDATE_URL="https://github.com/CTPache/PWTrilogy-xMod" bash build_patcher_linux.sh -v
PWAAT_UPDATE_URL="https://github.com/CTPache/PWTrilogy-xMod" bash build_patcher_windows.sh -v
```

- Pass `-v` / `--verbose` (`SHOW_BUILD_LOG=1`) to stream the `dotnet publish` build log directly to stdout.
- Headless update mode used by the in-game updater:
  ```bash
  ./AATrilogyPatcher-linux -u --game-dir "<path>" [--update-url "<url>"] [--wait-pid <pid>] [--relaunch "<exe>"]
  ```

---

## Frequently Asked Questions & Troubleshooting

<details>
<summary><b>Does the patcher fail to write files or report a permissions error?</b></summary>
Make sure you extracted the executable into a folder with user write permissions (such as your Desktop or Home folder) and that the game is completely closed before starting the patching process.
</details>

<details>
<summary><b>Are my save files preserved?</b></summary>
Yes. The xMod preserves and expands the save slots (110 slots to accommodate all 11 languages), maintaining full compatibility with your previous save files while adding accolades persistence.
</details>

<details>
<summary><b>How do I install on Steam Deck?</b></summary>
Switch to <i>Desktop Mode</i> on your Steam Deck, download <code>AATrilogyPatcher-linux</code>, grant it execution permissions, and run it to patch your Steam installation. Once you return to <i>Gaming Mode</i>, all enhancements will be active.
</details>

---

## Credits & Acknowledgments

### PWTrilogy-xMod Development
- **Mod Development, Romhacking & Engineering:** [CTPache](https://github.com/CTPache)
- **Patcher Development (Avalonia / Mara):** [Worst Aqua Player](https://github.com/WorstAquaPlayer), [CTPache](https://github.com/CTPache), [legendaryX77](https://github.com/legendaryX77)
- **UI Design & Text Adjustments:** [JauCR](https://github.com/JauCR), [CTPache](https://github.com/CTPache)
- **Sprite Restorations & Art Fixes:** [Tox](https://www.youtube.com/@tox2564)

### Translations
- Spanish: [Traducciones Kurain](https://github.com/Traducciones-Kurain/PWTrilogy-ESP/blob/master/README.md)
- Italian: [Dragon Punk Team](https://dragonpunkteam.altervista.org/phoenix-wright-ace-attorney-trilogy/)

### Special Thanks
- To [Pingo](https://github.com/Gabriel28020) for the original Dialogue History Mod.
- To [wheekz](https://github.com/Wheekz) for [AceAttorneyTrilogy-EvidenceTracker](https://github.com/Wheekz/AceAttorneyTrilogy-EvidenceTracker) (MIT), integrated natively for investigation evidence tracking.
- To [Darkmet98](https://github.com/Darkmet98) for the Mara patching library and tools.
- To **Shu Takumi** for bringing the *Ace Attorney* saga to life.
