# Redaction summary

After you have saved a redacted copy and gone through it, you can save a summary of it as a small JSON file. The summary tells
how the copy was made, without telling anything about what was in it. It can support other evidence, for example in
[Security Audit Toolkit](safe-sharing.md#take-the-summary-to-security-audit-toolkit). It is not evidence that nothing was missed.

1. Choose **Save redacted copy…**, open the saved file and go through all of it.
2. Tick **I have gone through the whole saved copy** at the bottom of the window.
3. Choose **Save summary…**.

Nothing is saved by itself. If you change the redactions, the colour, the format or the quality after saving, the confirmation
is cleared and you have to save and go through a new copy first. The application cannot know whether you really looked at the
copy: `confirmed` records what you said.

## Example

Of a text:

```json
{
  "format": "redaction-summary",
  "version": 1,
  "tool": { "name": "Local Redact Studio", "version": "0.2.0" },
  "processedOn": "2027-01-01",
  "file": { "type": "text" },
  "review": { "confirmed": true },
  "redactions": {
    "total": 7,
    "manual": 2,
    "custom": 1,
    "byRule": [{ "rule": "email", "accepted": 4, "rejected": 1 }]
  },
  "output": { "verified": true, "remainingValues": 0, "timedOutSearches": 0 },
  "notice": "This summary does not prove that all sensitive information was found or removed."
}
```

Of an image, `byRule` is empty and `output` is `{ "verified": true, "metadataRemoved": true }`.

## What the members mean

| Member | Meaning |
|---|---|
| `tool.version` | The version of the application that saved the copy |
| `processedOn` | The day on which the copy was saved, by the clock of the computer. No time |
| `file.type` | The type of the redacted copy: `png`, `jpeg` or `text`. An opened JPEG that was saved as PNG is `png` |
| `review.confirmed` | You ticked the statement for exactly this copy. Always `true`, as there is no summary without it |
| `redactions.total` | Covered areas, or replaced places in a text. The sum of `manual`, `custom` and every `accepted` |
| `redactions.manual` | Areas of an image, or places in a text that hold a mark made by you |
| `redactions.custom` | Places found with your own patterns. The patterns are never included |
| `redactions.byRule` | For each rule that proposed something: how many proposals you `accepted` and `rejected` |
| `output.verified` | The finished bytes passed the check before they were written. See below |
| `output.metadataRemoved` | Images only: the copy has only the parts that are needed to show the pixels |
| `output.remainingValues` | Texts only: how many different redacted values still appear elsewhere in the copy, because you left them there |
| `output.timedOutSearches` | Texts only: how many searches did not go through the whole text, because they took too long or found too much. Their results are not complete |

The rules are `private-key`, `known-token`, `jwt`, `http-auth`, `url-credentials`, `named-secret`, `personal-identity-code`,
`phone`, `email`, `ipv4`, `ipv6`, and `repeat` for other places where a found secret appeared. Later versions can add more.

### How places are counted

- Every replaced place counts once. Findings that overlap are one place.
- A place that holds a mark made by you counts as `manual`, also if a rule or a pattern found the same place or a part of it. The
  summary does not tell about that, and the placeholder in the text can still have the name of the rule.
- Another place that was found in several ways counts for the longest finding, which also gives the placeholder its name.
- Overlapping areas of an image count separately, and so do two areas on the same detail.
- Rejected marks and rejected matches of your own patterns are not in the summary.
- A rule that is missing from `byRule` proposed nothing, or was switched off. The summary does not tell which.
- `remainingValues` looks for exactly the same characters, and only for values of at least four characters. A value that was
  never redacted, or is there in another form, is not counted.

### What is verified

For an image, the finished file was read back: it has no extra parts, the size is right and every covered area has the fill
colour ([how it works](how-it-works.md#images)).

For a text, the finished bytes were read back and compared with the original. In every accepted place there is a placeholder
instead of the value, everything else is unchanged, and the whole is what the preview showed.

Neither check knows whether something was missed.

## What is never in it

The name or path of a file, hashes, original or redacted values, your patterns, and positions or sizes. The code builds the
summary from a fixed list of members, and every text in it is a constant of the application. The suggested name of the summary
file does not tell the name of your file either.

The counts do tell something: that a text had, for example, four email addresses. Think about that before you share a summary
more widely than the copy.
