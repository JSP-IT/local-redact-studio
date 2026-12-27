# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/).

## [Unreleased]

## [0.2.0] - 2026-12-27

### Added

- Finnish user interface. The application starts in the language of the system, and the language can be changed at the top
  right without closing the open file. The choice is not stored.
- Guide "Clean material before sharing" in English and Finnish: when to use this application and when Document Privacy Studio,
  in which order, and what neither of them does.

### Changed

- The project moved to [JSP-IT](https://github.com/JSP-IT/local-redact-studio), and the copyright holder is JSP-IT Solutions. The
  licence is still MIT, and the old addresses lead to the new ones.

## [0.1.0] - 2026-12-25

First version.

### Added

- Image redaction for PNG and JPEG with solid colours, undo, keyboard editing and exact positions.
- Exports without metadata, checked before they are saved.
- Whole compression blocks are covered in JPEG sources.
- Text redaction with rules for email addresses, IP addresses and common credentials, custom patterns, manual marks,
  repeated values and optional numbered placeholders.
- Preview of the result for images and texts.
- Detection settings that can be saved and loaded.
- Self-contained packages for Windows x64 and Linux x64.
