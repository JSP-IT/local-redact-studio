# Local Redact Studio

[![CI](https://github.com/JSP-IT/local-redact-studio/actions/workflows/ci.yml/badge.svg)](https://github.com/JSP-IT/local-redact-studio/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/JSP-IT/local-redact-studio)](https://github.com/JSP-IT/local-redact-studio/releases)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
![.NET 10](https://img.shields.io/badge/.NET-10-512bd4)
![Avalonia 12](https://img.shields.io/badge/Avalonia-12-8b44ac)
![Windows and Linux](https://img.shields.io/badge/desktop-Windows%20%7C%20Linux-lightgrey)

A desktop application for Windows and Linux that prepares screenshots and logs for sharing. You cover
parts of an image or accept proposed redactions in a text, look at the result, and save it as a new file.
Everything happens on your computer.

![Four areas of a made-up customer list are marked for redaction](docs/screenshots/image-proposed.png)

- **Covered pixels are replaced, not blurred.** Every pixel under a rectangle gets the same solid colour,
  and the image is encoded again from those pixels. Tests prove that two images that differ only under the
  rectangles give byte-identical exports.
- **Metadata is left out.** An export contains only what is needed to show the pixels: no EXIF, location,
  comments, colour profile, thumbnail or data after the end of the image.
- **Logs are searched for you, and you decide.** Email addresses, telephone numbers, IP addresses, Finnish
  personal identity codes, tokens, passwords, private keys and your own patterns are proposed. You can reject proposals and mark more text by hand.
- **The original is only read.** An export is always another file; choosing the original as the target is
  refused, also through a link.
- **No network access and no telemetry.** Nothing is remembered between sessions either.
- **In English and Finnish.** It starts in the language of your system.

> [!IMPORTANT]
> The automatic search does not find every secret, and it does not look inside images. Read or look
> through the result yourself before you share it. See [safe sharing](docs/safe-sharing.md).

## Example

All names, addresses and keys are made up. The files are in [examples/](examples).

| Before | After |
|---|---|
| ![A web console with names, email addresses and a key](examples/console-before.png) | ![The same console with four black areas](examples/console-after.png) |

Three lines of a log, with **Number equal values** switched on so that it can still be followed:

```text
INFO  db    connecting to postgres://harbour:s3cr3t-pa55@db.example.net:5432/harbour
INFO  auth  login ok user=ada@example.com name="Ada Example" ip=192.0.2.17
INFO  auth  login ok user=äiti@esimerkki.example ip=192.0.2.17
```

```text
INFO  db    connecting to postgres://[REDACTED:URL-CREDENTIALS-1]@db.example.net:5432/harbour
INFO  auth  login ok user=[REDACTED:EMAIL-1] name="[REDACTED:CUSTOM-1]" ip=[REDACTED:IP-1]
INFO  auth  login ok user=[REDACTED:EMAIL-3] ip=[REDACTED:IP-1]
```

![Proposed redactions are marked in a log and listed on the right](docs/screenshots/text-proposed.png)

## Install

Download the archive for your system from the [releases page](https://github.com/JSP-IT/local-redact-studio/releases): the
`.zip` for Windows x64 or the `.tar.gz` for Linux x64 (glibc, X11 or XWayland). They need no .NET installation. Compare
the file with `SHA256SUMS`, unpack it, keep the files together and start `LocalRedactStudio`.

The binaries are not signed, so Windows SmartScreen may warn about them.

## Use

1. Open a PNG, JPEG or text file, or drop it on the window. The file's content decides its type, not its name.
2. **Image:** drag over what must not be seen. Move an area by dragging it, and resize it by its edges.
   **Text:** go through the proposals. Select text and choose **Redact the selected text** for anything that was
   missed, or add a pattern under **What to look for**.
3. Switch on **Preview result**.
4. Choose **Save redacted copy…** and look at the saved file.
5. If you need a record, tick that you have gone through the whole saved copy and choose **Save summary…**. The
   [redaction summary](docs/redaction-summary.md) is a small JSON file with counts and the results of checks. It has no file
   name, values or search terms, and it does not prove that everything was found.

Everything also works from the keyboard: `Ctrl+O` opens, `Ctrl+S` saves, `Ctrl+Z` and `Ctrl+Y` undo and redo
image areas, the arrow keys move the selected area and `Shift` with the arrow keys resizes it. The exact position
can be typed in. In a text, a pattern replaces selecting with the mouse.

### Language

The application is in English and in Finnish ([screenshots](docs/screenshots/fi)). It starts in the language of your system, or
in English if that is another language. You can change the language at the top right at any time: the open file and your work
stay as they are. The choice lasts until you close the application, because nothing is remembered. The placeholders in a
redacted text, such as `[REDACTED:EMAIL]`, are the same in both languages.

## Limits

- PNG, JPEG and plain text. Images up to 64 megapixels and 64 MB, text up to 20 MB.
- Text in images is not recognised. You have to find it.
- The size and place of a covered area stay visible and can hint at what was there.
- JPEG sources are covered in whole compression blocks, so a little more than you drew. Why:
  [how redaction works](docs/how-it-works.md).
- An animated PNG is saved as a still image. Colours are converted to sRGB with 8 bits per channel.
- Redacted text is saved as UTF-8, whatever the source used.
- macOS is not built or tested.

What each text rule finds and misses is listed in [detection rules](docs/detection-rules.md).

## Office documents

Local Redact Studio does not open office documents. For them there is a separate application,
[Document Privacy Studio](https://github.com/JSP-IT/document-privacy-studio): it lists authors, comments, tracked changes and
other hidden data, and changes nothing. Redact pictures before you put them in a document, and inspect the document after that.
The guide [Clean material before sharing](docs/safe-sharing.md) ([suomeksi](docs/fi/safe-sharing.md)) has the whole order and
tells what neither application does.

## Build

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```console
dotnet run --project src/LocalRedactStudio.App
dotnet test
```

The .NET SDK and Avalonia's build package send usage data while building. Set `DOTNET_CLI_TELEMETRY_OPTOUT=1` and
`AVALONIA_TELEMETRY_OPTOUT=1` to turn that off, as CI does. The application itself sends nothing.

## Licence

[MIT](LICENSE). The components it uses are listed in the [licence review](docs/license-review.md).
