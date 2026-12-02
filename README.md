# Tape & Tube

**A Windows adaptation of [NTSCRT](https://github.com/finnmckenty/NTSCRT) by Finn McKenty.** Tape & Tube brings NTSCRT’s core NTSC/VHS → CRT workflow to Windows, using **ntsc-rs**, **librashader** and **RetroArch community shaders**.

![Tape & Tube in English, with the original clip beside the Kinetoscope look](docs/screenshot.jpg)

**Windows x64 · GPL-3.0-only for our own code**

[Deutsche Dokumentation](docs/README.de.md) · [Third-party credits](THIRD_PARTY.md) · [Release notes](CHANGELOG.md)

The first stable release adds its own early film and television looks, matching sound profiles, and a shared Look library for Basic and Expert. It includes the NTSCRT 0.30.1 engine and the original presets. See the [Windows feature comparison](docs/WINDOWS_RELEASE_COMPARISON.md).

## Origin: NTSCRT

[NTSCRT](https://github.com/finnmckenty/NTSCRT) originated as a macOS application and is the starting point for this project; it now also offers its own Windows preview. Finn McKenty’s concept, signal-chain organization and media-editing workflow shaped Tape & Tube, including the choice of NTSC/VHS processing and CRT shader families.

Tape & Tube implements that workflow in C#/WPF with a Rust host on Windows. The app combines the shared NTSCRT engine with its own historical effects, sound processing and export tools.

Credit for the original application concept and workflow belongs to **Finn McKenty / NTSCRT**; credit for signal processing and CRT rendering belongs to the upstream projects named below.

## What it does

- Recreate the Kinetoscope peephole, Baird 30-line TV, British 405-line TV and a 16 mm kinescope recording.
- Use NTSC/VHS, PAL, digital video, VCR, TV reception, CRT shaders and Screen Loop. Apply optional sound processing to match the picture.
- Try looks in Basic or Expert and keep your own reusable looks in the shared library.
- Compare the source and processed video with a draggable divider or side by side. Export both views together.
- Export at source dimensions, a portrait or landscape preset, or a custom size. Formats include MP4, ProRes MOV, VP9 WebM and GIF, plus PNG, JPEG, WebP, TIFF and BMP for stills.
- Choose from ten app languages or follow the Windows display language.

Screenshot footage: [Mixkit clip #33901](https://mixkit.co/free-stock-video/silhouettes-of-two-dancers-under-smoke-and-colored-lights-33901/) under the [Mixkit Stock Video Free License](https://mixkit.co/license/modal/videoFree/).

Effect processing comes from the upstream projects. Tape & Tube supplies the Windows interface, host boundary, playback/export orchestration, output composition and presets. The adaptation follows NTSCRT’s core workflow; the Windows implementation is newly written.

## Availability

Get the **Windows x64 installer**, matching source and SHA-256 checksums from [GitHub Releases](https://github.com/emgeka/tape-and-tube/releases). Install for your current Windows user, then start Tape & Tube from the Start menu. The app includes .NET.

Setup checks the required Visual C++ x64 and legacy DirectX components. Install DirectX downloads and verifies Microsoft's package, extracts it automatically and starts interactive DXSETUP, then rechecks. Microsoft's license and administrator prompts remain yours to confirm. Setup can also optionally download and install a checksum-pinned FFmpeg/ffprobe pair, select an existing installation by version and folder, or skip them. See [installer details](docs/INSTALLER.md), [DirectX preparation](docs/DIRECTX_INSTALLATION.md) and [FFmpeg provenance](docs/FFMPEG_INSTALLATION.md).

The installer is unsigned. The 0.1.0 candidate passed setup, a video export with synchronized audio, and removal on a clean Windows 11 installation. [Release review](RELEASE_REVIEW.md)

The repository contains our source and dependency references, not upstream shader collections, downloaded toolchains, FFmpeg binaries or personal media/configuration. Building from source downloads the pinned upstream components separately.

## Build and run

Requirements: Windows x64, a Direct3D 11-capable GPU, PowerShell 7, network access for setup, and `tar` supporting 7z archives. Video features additionally need FFmpeg and ffprobe. Node.js is required only for preparing/validating release packages.

From the repository root:

```powershell
./scripts/setup.ps1
./scripts/build.ps1
./Start.ps1 -Demo
```

Setup downloads the pinned .NET SDK, Rust/MinGW toolchain, librashader and shader snapshot into this project. Check the download/build steps in the scripts before running them. Versions are recorded in `global.json`, `dependencies.json`, `native/Cargo.lock` and `src/Ntscrt.Windows/packages.lock.json`.

The reference librashader DLL uses the Microsoft [Visual C++ x64 Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) and [DirectX End-User Runtimes June 2010](https://www.microsoft.com/en-us/download/details.aspx?id=8109), including `D3DX9_43.dll`.

For video, expose FFmpeg and ffprobe on PATH, place them in `runtime/media/`, or configure their paths as described below. Still images work without them.

## Using the app

Open media from the top toolbar. **Save image…** and **Save video / GIF…** are at the top right. **Output** controls size, fit and comparison export. Use **Divider** or **Side by side** above the preview to compare the original and processed frames.

The top-right language selector offers Deutsch, English, Español, Français, Português (Brasil), Italiano, Русский, 简体中文, 日本語 and 한국어. Changes apply immediately and are saved locally. Automatic selection uses the Windows display language, with English as fallback; Portuguese maps to pt-BR and Chinese to Simplified Chinese. Technical upstream parameter names and original library diagnostics remain unchanged. Native file-dialog controls follow Windows' display language.

**Updates** offers separate **Release** (stable) and **Beta** (stable plus prerelease) channels. A startup check can notify you of newer versions; installation always remains manual. This beta defaults to Beta; stable builds default to Release. Automatic checking can be disabled. See [update channel details](docs/UPDATE_CHANNELS.md).

## External components stay configurable

**Components & credits** lists responsibilities, licenses, source links, tested reference versions and the actual loaded paths. Override defaults using an untracked `components.local.json`:

```json
{
  "shaderRoot": "D:/Shaders/slang-shaders",
  "ffmpeg": "D:/MediaTools/ffmpeg.exe",
  "ffprobe": "D:/MediaTools/ffprobe.exe",
  "shaderPresets": ["crt/crt-easymode.slangp", "crt/crt-royale.slangp"]
}
```

`ntscLibrary` and `librashaderLibrary` are also configurable. Environment overrides: `TAPETUBE_SHADER_ROOT`, `TAPETUBE_NTSC_LIBRARY`, `TAPETUBE_LIBRASHADER_LIBRARY`, `TAPETUBE_FFMPEG`, `TAPETUBE_FFPROBE`. Relative paths resolve against the project/package root. Our native wrapper requires host API 1; librashader requires ABI 2. A generic ntsc-rs plugin is not a substitute for our host DLL. Replacement components need their own compatibility and licensing checks.

Language preferences are stored in `%LOCALAPPDATA%/TapeTube/ui-settings.json`, independently of media and presets.

## Validation

```powershell
./scripts/test.ps1
./scripts/test-video.ps1
./scripts/test-export.ps1
./scripts/test-output.ps1
./scripts/test-language.ps1
./scripts/test-updates.ps1
```

The current suites cover 16 effect checks, 17 video checks, 23 export checks, 30 output/comparison checks, 96 language checks and 17 update-channel checks (199 total). Rendering tests require the native libraries, shader assets and GPU; video/export tests require FFmpeg. Update-channel tests run offline. Local tests do not establish compatibility with every Windows installation.

## Known limits

- Enable **Preview audio** to hear playback. **Sound processing** applies the selected sound profile to the preview and export. Use **Expert → Sound profile** to choose a profile or edit its channel layout, cutoff frequencies and compression. When sound processing is off, video exports use the original sound.
- Preview may skip frames under load. Export processes every frame.
- Variable frame-rate video is normalized to the preview time grid.
- Supported HDR inputs are tone-mapped to SDR. Exports are SDR.
- Installer included; no code signing. Update notices are automatic when enabled; downloading and installation remain manual.
- VirtualBox CRTSim exports may contain flickering/black frames; physical-host reproduction with the reported source/preset was clean. Virtual GPU export compatibility is not certified.

## Licensing and credits

Our original application code, host integration, scripts and documentation: **GPL-3.0-only**. See [LICENSE](LICENSE) and [COPYRIGHT.md](COPYRIGHT.md). Third-party projects retain their own licenses:

| Component | Responsibility | Upstream license/reference |
| --- | --- | --- |
| [ntsc-rs](https://github.com/ntsc-rs/ntsc-rs) | NTSC/VHS signal processing | MIT OR ISC OR Apache-2.0 |
| [librashader](https://github.com/SnowflakePowered/librashader) | CRT shader execution | C-API 0.12.0 declares MPL-2.0 OR GPL-3.0-only; C header MIT; transitive notices separately documented |
| [RetroArch slang-shaders](https://github.com/libretro/slang-shaders) | CRT effects, masks, scanlines, glow | Varies by file; preserve original notices |
| [FFmpeg](https://ffmpeg.org/) | Media decoding and video/audio encoding | Optional setup download: Gyan Essentials 9.0.2, GPL v3 per distributor; other builds retain their licenses |
| Vortice.Windows / SharpGen.Runtime | Managed graphics bindings | MIT; see package metadata |

[Full third-party notes](THIRD_PARTY.md). Tape & Tube is not an official release of NTSCRT, ntsc-rs, RetroArch or librashader.
