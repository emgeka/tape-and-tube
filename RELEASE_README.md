# Tape & Tube — Windows

**Windows adaptation of [NTSCRT](https://github.com/finnmckenty/NTSCRT) by Finn McKenty.** The original macOS project is the starting point for the concept, signal chain and workflow; this Windows implementation covers its core NTSC/VHS and CRT stages with newly written application/host code.

**Version 0.1.0 — unsigned Windows installer.**

![Tape & Tube with the original clip beside the Kinetoscope look](docs/screenshot.jpg)

Screenshot footage: [Mixkit clip #33901](https://mixkit.co/free-stock-video/silhouettes-of-two-dancers-under-smoke-and-colored-lights-33901/) under the [Mixkit Stock Video Free License](https://mixkit.co/license/modal/videoFree/).

## Start

Run the Windows x64 installer and start **Tape & Tube** from the Start menu. Setup checks required Microsoft runtimes. Visual C++ uses the official download. Install DirectX downloads and verifies Microsoft's package, automatically extracts it and starts DXSETUP; confirm Microsoft's license and administrator prompt yourself. Setup then checks again. .NET is included. Choose to download and install FFmpeg, use existing tools, or skip it. The optional download comes directly from Gyan Doshi / gyan.dev and is checksum-verified; original notices and build documentation are kept under `licenses/ffmpeg`. The installer includes matching own source under `sources`. If using a portable ZIP, extract it completely into a writable folder and keep the DLLs, assets, metadata and notices together.

The reference librashader binary also imports Microsoft Visual C++ runtime DLLs (`MSVCP140`, `VCRUNTIME140`, `VCRUNTIME140_1`) and legacy `D3DX9_43.dll`, even though this app uses Direct3D 11. A computer missing these components needs the official Microsoft [Visual C++ x64 Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist) and [DirectX End-User Runtimes June 2010](https://www.microsoft.com/en-us/download/details.aspx?id=8109). They are not copied from this computer or silently installed. A future D3D11-only library build should remove unnecessary legacy dependencies.

Select **Testbild** to try the effects immediately. Use **Bild öffnen…** or **Video öffnen…** for your own material. The interface supports ten selectable languages; see Language below.

Open **Looks** in either **Basic** or **Expert**. Expert also provides individual effects and animation controls. Use **Import look…** under **My Looks** to keep a Tape & Tube JSON preset in the library. **Screen-Loop-Preset laden…** opens the separate Screen Loop folder.

**Komponenten & Credits** identifies the external projects and their responsibilities, tested reference versions, licenses, source links and actual loaded paths. Personal overrides belong in `components.local.json`; the shared `components.json` documents defaults. You can point to other compatible libraries, another shader collection and additional shader presets without modifying application code. See the source README for the options and ABI requirements.

## Video tools

Video preview and MP4, MOV, WebM or animated GIF export require **FFmpeg** and **ffprobe**. Use an existing installation on PATH or place `ffmpeg.exe` and `ffprobe.exe` in `runtime/media/`. `TAPETUBE_FFMPEG` and `TAPETUBE_FFPROBE` can also point to these executables.

Still-image processing works without FFmpeg. WebP export requires `libwebp`. Enable **Preview audio** in the player to hear the source during playback. MP4, MOV and WebM exports include the first audio track from the original video when present. Enable **Sound processing** to apply the look’s sound profile or choose one in Expert.

## Output size

Use **Ausgabe** next to the save buttons to open the output settings. Match the source or preview, choose a portrait or landscape preset, or enter custom dimensions. **Einpassen** preserves the whole image with black borders. **Ausfüllen** fills the output with a centered crop. MP4 can pad odd dimensions by one pixel. Animated GIF has separate width and frame rate settings.

Choose the side-by-side mode under **Compare** to view the full source beside the processed result. Enable **Export comparison video** in the output settings to save that layout. The chosen dimensions apply to the whole comparison.

## Limits

- Windows x64 with a Direct3D 11-capable GPU. The shared effects engine requires compute shader support.
- 4K effects may be slower than real time; video export renders every frame.
- Variable frame rates are normalized to the preview frame rate.
- Supported HDR sources are tone-mapped to SDR. Export remains SDR.
- Release and Beta update notices can be checked automatically at startup. Open the download page to install updates manually. Automatic checking is configurable under Updates.

## Licensing and review status

Our original code is **GPL-3.0-only** (`LICENSE`, `COPYRIGHT.md`). Included third-party files retain their own licenses. The corresponding own application source is supplied in the companion source ZIP. The `licenses` directory and `THIRD_PARTY.md` identify upstream components.

This bundle retains all seven selected CRT presets, unchanged shader files and original notices. Some upstream scopes are not explicitly documented, particularly Glow. The project owner accepts these transparent uncertainties following upstream practice; individual retrospective confirmations are not a release prerequisite. See `licenses/SHADER_LICENSE_REVIEW.md` and `assets/slang-shaders-selected/asset-manifest.json`. Third-party licenses are unchanged. Remaining library notice gaps are listed in `licenses/README.md`; the native dependency inventory is not yet complete.

The original application concept and workflow come from [NTSCRT by Finn McKenty](https://github.com/finnmckenty/NTSCRT). Signal emulation comes from ntsc-rs. CRT effects come from the RetroArch shader community and run through librashader. Tape & Tube is an independent project.


## Language

The language selector in the top right offers **System language** plus German, English, Spanish, French, Portuguese (Brazil), Italian, Russian, Simplified Chinese, Japanese and Korean, shown in their native names. Automatic selection follows the Windows display language, mapping Portuguese to pt-BR and Chinese to zh-Hans. Unsupported languages fall back to English. Your choice is saved for future launches in `%LOCALAPPDATA%/TapeTube/ui-settings.json`. Switching languages preserves the current media and effect settings. Technical effect names and original library messages remain unchanged; native Windows file-dialog controls follow the Windows display language.
