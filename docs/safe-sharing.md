# Clean material before sharing

[Suomeksi](fi/safe-sharing.md)

## Which application for what

Local Redact Studio and [Document Privacy Studio](https://github.com/JSP-IT/document-privacy-studio) are two separate
applications. You can use either one alone. Both work on your computer only, and neither changes the original.

| Material | Application | What it does |
|---|---|---|
| Screenshots and other PNG and JPEG images | Local Redact Studio | Covers the areas you mark, leaves metadata out and saves a copy |
| Logs and other plain text | Local Redact Studio | Proposes places to redact, replaces those you accept and saves a copy |
| Word, Excel, PowerPoint and OpenDocument text files | Document Privacy Studio | Lists authors, comments, tracked changes, hidden content and other metadata. It removes nothing |
| PDF files, scanned ones too, audio and video | Neither | |

## In this order

1. **Share less.** Crop the screenshot, copy only the log lines that matter, and send only the pages that are needed.
2. **Redact images and logs first,** before you put them in a document. Document Privacy Studio does not look inside images.
   A box drawn over a picture in an office application hides nothing: the picture is still in the file. A picture that was
   cropped there can still have its cropped parts.
3. **Finish the document.** Accept or reject the tracked changes and delete the comments.
4. **Inspect the document** with Document Privacy Studio and go through the findings.
5. **Remove what should not be there** in the office application, for example with its own document inspector.
6. **Inspect the saved file again.** The report has the SHA-256 of the file, so you can tell which version it describes.
7. **Look at the result yourself,** and share exactly that file.

If a real password, key or token was exposed anywhere, replace it. Redacting a copy does not undo the exposure.

## What neither application does

- They do not find names, customer numbers or other personal data in the visible text of a document. In a log, names are found
  only if you add them as patterns.
- They do not read text in images, or metadata of images that are inside a document.
- They do not open PDF files. If you make a PDF, make it from the cleaned document and check its properties in your PDF reader.
- They do not open links, embedded files or macros, and they do not connect to anything or to each other. You move the files.
- They do not promise that the result is anonymous. An empty list of findings means only that the known places were empty.

## Images

- Look beyond the obvious: browser tabs, bookmarks, address bars, notifications, window titles, avatars, QR codes and
  reflections.
- Cover the whole field instead of just the letters. The width of a covered area hints at the length of the text.
- Leave a margin, especially if the image has been a JPEG before.
- Cover every place where the same value appears.

## Logs

- Read the whole result, not only the marked places. Names, host names, customer numbers and paths have no rule of their own.
- Add names you know as patterns before you go through the proposals.
- Numbered placeholders show which values are equal. Leave the option off if that is sensitive.
- Times, amounts and unusual events can identify a person even without a name.

## Inspection reports

A report of Document Privacy Studio contains the names, addresses and paths that it found. Do not send it along with the
cleaned document. If somebody needs the report, open it in Local Redact Studio: the HTML, Markdown and JSON reports are plain
text. Add the names as patterns, because only email addresses and the like are proposed without them.

## When you share

- Open the saved file and check it once more. Make sure you attach the copy, not the original.
- The file name you choose is shared too.
- Do not paste the original into an online tool to check it.
- If you use [Security Audit Toolkit](https://github.com/JSP-IT/security-audit-toolkit), you can add the redacted copies and the
  inspection reports to it as evidence, but save a redacted `.ini`, `.conf` or `.env` file as `.txt` first.

## Take the summary to Security Audit Toolkit

A [redaction summary](redaction-summary.md) tells how a redacted copy was made: how many places were covered and which checks
passed. It can support other evidence in an assessment. This needs a version of Security Audit Toolkit after 0.2.1.

1. Save the redacted copy in Local Redact Studio, open it and go through all of it.
2. Tick **I have gone through the whole saved copy** and choose **Save summary…**. Give the file a name that tells nothing
   confidential, because the name is not hidden.
3. In Security Audit Toolkit, open the **Imports** page and choose the saved JSON file. The applications do not connect to each
   other, so you move the file yourself.

The summary has no file name, values or search terms. It does not tell which file it describes either, so write that down in the
assessment if it matters. It does not prove that all sensitive information was found or removed.
