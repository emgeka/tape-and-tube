# Release review — 0.1.0 candidate

The candidate passed its Windows installation and removal checks on 2 December 2026. Public release approval is pending.

## Scope and validation

The development builds verified the shared Look library, historical effects, optional sound processing, source-size and side-by-side video export, and the pinned NTSCRT 0.30.1 effects engine. The clean Windows check covered prerequisite detection, the verified FFmpeg download, launch via the Start menu shortcut, an export with synchronized audio, and removal. The tested installer has its own checksums and validation results.

Windows setup remains per-user. Existing FFmpeg installations are referenced in place. Microsoft runtimes and optional FFmpeg are supplied by their respective providers. The application is unsigned.

## Origin and licenses

Tape & Tube is a Windows adaptation of NTSCRT by Finn McKenty. Own application and host code are GPL-3.0-only. Original third-party notices, all seven CRT presets, and the selected NTSCRT source and preset files retain their attribution and licenses. The matching source package includes the pinned build sources and patches used for NTSCRT.

The owner’s adopted shader review approach preserves upstream files and notices and records known scope uncertainties. Native transitive notice gaps remain documented. See `docs/DEPENDENCY_LICENSE_REVIEW.md`, `docs/SHADER_LICENSE_REVIEW.md` and the packaged evidence.
