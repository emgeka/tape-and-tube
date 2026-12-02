# Tape & Tube — first stable Windows release

Turn today’s images and footage into early film, mechanical television, or a 16 mm television recording. Tape & Tube adds its own historical effects, a Windows installer, and tools for taking a look from first preview to final export. It builds on [Finn McKenty’s NTSCRT](https://github.com/finnmckenty/NTSCRT).

## What Tape & Tube adds

- **Four early film and TV looks.** Frame the image through the dark oval of a Kinetoscope peephole, recreate the narrow orange picture of Baird 30-line television, soften it into British 405-line television, or give it the grain and unsteady frame of a 16 mm kinescope recording. Expert mode lets you combine early display and film stages with other effects.
- **PAL reception, period sound and tuned CRT profiles.** Choose clear or weak PAL reception, an optional sound profile that follows the picture, and a curved living-room TV or a sharper studio monitor. Tape & Tube’s CRT profiles use the RetroArch community’s CRT-Royale and CRT Aperture shaders.
- **Use the same look library in Basic and Expert.** Browse the built-in looks by era and switch between them while keeping your crop and output size. In Expert, fine-tune Tape & Tube looks and save your picture and sound settings to My Looks. Export them as JSON or import a Tape & Tube JSON directly into My Looks for reuse in either mode.
- **Keep your resolution or export for a specific destination.** Use source dimensions to keep a 1080 × 1920 phone clip at that size, choose a 9:16 preset, or set the width and height yourself. Save the full source and processed result together as a side-by-side video, or export the result in formats including ProRes MOV and VP9 WebM.
- **Install from a Windows setup wizard and work in your language.** Setup adds a Start menu entry and checks Visual C++ and DirectX. Its component page lets you pick an existing FFmpeg installation or download a verified copy. The app offers ten display languages, and Setup is available in English and German.

The **Components & Credits** window also shows the active graphics adapter and backend, along with information on bundled software, licenses and sources. This gives you a place to check which graphics device is doing the work when troubleshooting.

## See four looks on the same clip

Watch for the oval Kinetoscope frame, the narrow orange Baird picture, the soft 405-line TV image and the grain of the 16 mm kinescope. The overview uses the same six seconds for all four looks. [Demo files, post drafts and footage credit](WINDOWS_RELEASE_MEDIA.md)

## Windows feature comparison

The table compares Tape & Tube with [NTSCRT 0.30.2 for Windows](https://github.com/finnmckenty/NTSCRT/releases/tag/v0.30.2). The shared CRT export was repeated with 0.30.2. The earlier workflow and sound tests record 0.30.1 as their reference.

| What you can do | Tape & Tube for Windows | NTSCRT 0.30.2 for Windows |
| --- | --- | --- |
| **Recreate early film and television** | Try Tape & Tube’s **Kinetoscope peephole**, **Baird 30-line mechanical TV**, **British 405-line TV** and **16 mm kinescope** looks. Combine the early display or film stages with other effects in Expert. | Simulate digital video, NTSC, VCR playback, TV glitches, CRT displays and Screen Loop feedback. |
| **Install and manage the app** | Run the **Windows x64 installer**. It installs for the current user, adds a Start menu entry and registers the app for removal in Windows Settings. Setup checks Visual C++ and legacy DirectX and helps install missing components. On the same page, choose an existing FFmpeg installation by version and folder or have Setup download and verify FFmpeg and ffprobe. | Extract the Windows x64 ZIP and run `ntscrt.exe`. Version 0.30.2 can run without the Microsoft Visual C++ Redistributable. |
| **Work in your preferred language** | Choose from **10 app languages** or follow the Windows display language. The app offers English, German, Spanish, French, Brazilian Portuguese, Italian, Russian, Simplified Chinese, Japanese and Korean. Setup is available in English and German. | English interface in the reviewed Windows version. |
| **Try and reuse looks** | Open the same **Looks** library in **Basic and Expert**. Keep the crop and output size when switching looks. Save, export or permanently import Tape & Tube looks in **My Looks**. | Apply bundled looks from the Preset menu and save or load the full setup, including keyframes, as JSON. Presets can include a crop. |
| **Choose the final dimensions** | Match the source dimensions or the preview, choose a portrait or landscape preset, or set **width and height** with an optional aspect-ratio lock. | Set the long edge for video and still images or the width for GIF. The output follows the current picture’s aspect ratio, with optional scanline snapping. |
| **Show both versions in one clip** | Preview with a draggable split or place the **full source and result side by side**. Export that layout as a single video for sharing. | Compare the processed result and source with a draggable split in the preview. |
| **Explore PAL and NTSC** | Choose PAL or NTSC. PAL offers clear and weak reception looks with controls for color phase, signal noise and the delay line, using PAL-CRT. | NTSC composite simulation, VCR playback and RF tuning effects. |
| **Match the sound to the look** | Optionally follow the picture look with **matching sound**, such as a TV speaker, VHS mono or film-print sound. Expert also offers custom mono, frequency and compression settings. | Listen to the source audio in preview and include it in MP4 exports. |
| **Export for editing, sharing or the web** | Save **ProRes MOV** for editing, **VP9 WebM** for the web, H.264 or HEVC MP4, and animated GIF. Still formats include PNG, JPEG, WebP, TIFF and BMP. Some formats require the corresponding FFmpeg encoders. | Export H.264 or HEVC MP4, animated GIF and PNG on Windows. |

## Project origins and credits

The effects build on work from [NTSCRT](https://github.com/finnmckenty/NTSCRT), [ntsc-rs](https://github.com/ntsc-rs/ntsc-rs), the [RetroArch shader community](https://github.com/libretro/slang-shaders) and [librashader](https://github.com/SnowflakePowered/librashader). Tape & Tube’s PAL stage uses [PAL-CRT by EMMIR](https://github.com/LMP88959/PAL-CRT).

Details for [Tape & Tube Setup](INSTALLER.md), [the hands-on Windows comparison](WINDOWS_ACCEPTANCE.md#vergleichstest-mit-ntscrt-vom-30112026), [the 0.30.2 retest](WINDOWS_ACCEPTANCE.md#vergleich-mit-ntscrt-0302-vom-02122026), [the sound profile comparison](WINDOWS_ACCEPTANCE.md#tonvergleich-mit-ntscrt-vom-30112026) and [NTSCRT’s documentation at v0.30.2](https://github.com/finnmckenty/NTSCRT/blob/v0.30.2/README.md).
