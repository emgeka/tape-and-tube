# Changelog

## 0.1.0 — first stable Windows release

- Added Kinetoscope, PAL reception and picture-matched sound profiles to the historical Look library. Basic and Expert share the library, including personal JSON imports.
- Added source-size and portrait output choices alongside side-by-side export.
- Updated the shared effects engine to NTSCRT 0.30.1, with 46 original looks and five Screen Loop presets.
- Verified the Windows installer on a clean Windows 11 installation, including the checksum-verified FFmpeg download and an export with synchronized audio.

## 0.1.0-beta.5 — Windows test candidate

- Added side-by-side comparison in the preview and as an export. MP4, MOV and WebM retain the first source audio track.
- Added optional preview audio. Playback resumes from the same position after a look or effect change.
- Added Baird 30-line and British 405-line television looks and a 16 mm kinescope film stage. The historical display and film stages can be combined with other effects.
- Updated the shared NTSCRT effects engine to 0.29.2, including a fix for black or striped CRT Aperture output at large sizes with internal downscaling disabled.

## 0.1.0-beta.4 — Windows test candidate

- Added Basic and Expert modes with persistent mode selection.
- Added a categorized Looks library with three NTSCRT originals, worn VHS and antenna ghosting. All 44 original looks and five Screen Loop presets are directly available as JSON files.
- Added JPEG, WebP, TIFF and BMP image export, and video export as ProRes 422 MOV or VP9/Opus WebM.
- Split Components & Credits into Project, Software and Hardware.
- Reduced the Windows package by replacing the full NTSCRT archive with the required pinned sources in the matching source package.

## 0.1.0-beta.3 — Windows test candidate

- Added digital video, VCR, TV reception, Screen Loop, and import of animated NTSCRT looks.
- Added source crop, preview zoom, first and last frame controls, and a direct shortcut to the output settings.
- Added HEVC MP4 and animated GIF export, still-image animation, and HDR-to-SDR conversion for supported inputs.
- Localized the built-in effect controls, choices and tooltips in ten languages.
- Localized the German setup overview. When selected, FFmpeg is prepared on the component page before installation. The CRT icon appears in the Windows app and Setup.

## 0.1.0-beta.2 — 2026-11-16

- Existing FFmpeg installations are listed by version and folder. Setup checks matching, responsive ffmpeg/ffprobe pairs with a bounded native helper and saves the selected absolute paths. External tools are used in place and never copied or uninstalled by Tape & Tube.
- One component page combines C++/DirectX status and actions with optional FFmpeg installation or existing-tool selection. Detected app/PATH tools are reused by default; missing required components block Next.
- Setup's Install DirectX action downloads the pinned original Microsoft package, automatically extracts it and launches interactive elevated DXSETUP; the actual runtime is rechecked afterwards. No manual extraction path or executable search is needed.
- Setup can optionally download and install a checksum-pinned FFmpeg/ffprobe build directly from its upstream distributor, retaining the original license, build information and documentation. Existing tools and skipping remain supported. No system PATH changes.
- Effect expansion and a Linux edition are under evaluation; neither is implemented by this installer change.

## 0.1.0-beta.1 — Windows beta

First Windows adaptation of [NTSCRT](https://github.com/finnmckenty/NTSCRT) by Finn McKenty, reimplementing the original project’s core workflow with a new WPF interface and Rust host integration.

- NTSC/VHS processing through ntsc-rs and CRT rendering through librashader with seven upstream presets.
- Dark editor UI, large preview and separate effects/output settings.
- Still-image and video loading, frame seeking/stepping, playback and loop control.
- Draggable original/processed comparison for images and video.
- PNG and H.264 MP4 exports, synchronized first original audio track, progress and cancellation.
- Automatic, 720p, 1080p, 4K and custom output sizes; fit or centered crop.
- Effect presets and configurable third-party paths/preset catalogs.
- Ten UI languages with automatic detection and persistent choice.
- Components & credits with explicit upstream responsibilities, sources and licenses.
- Windows x64 installer, per-user installation, Start menu integration and uninstaller.
- Native x64 prerequisite checks with official Microsoft runtime download links; optional selection of existing FFmpeg tools.
- Matching application source, original licenses, shader inventory and documented upstream uncertainties shipped with the installer.
- Separate Release/Beta update channels with persisted choice, optional anonymous startup checks and a manual download/installation flow.

Known beta limits: missing-runtime handling on a fresh VM is still unverified; VirtualBox CRTSim exports may contain black/flickering frames. The same reported original/preset exported correctly on physical hardware. Native transitive notice inventory gaps remain documented. The owner approved publication of source and installer as a beta on 2026-11-12; this is not a claim of complete platform or licensing verification.
