# Detection rules

The rules look for shapes and names. They propose; you decide. They miss secrets that look like ordinary words and
flag harmless text that looks like a secret.

| Rule | Finds | Known gaps and false alarms |
|---|---|---|
| Private keys | PEM and PGP blocks with `PRIVATE KEY`, also escaped in JSON or cut off | Binary key files; keys without a header |
| Access tokens | Known prefixes of AWS, GitHub, GitLab, Slack, Google, Stripe, npm, PyPI, Docker, SendGrid and Hugging Face, and `sk-…` | Services without a recognisable prefix; new formats |
| JSON Web Tokens | `eyJ….….…` | Tokens broken over several lines |
| HTTP credentials | `Authorization`, `Proxy-Authorization`, `Cookie` and `Set-Cookie` headers, `Bearer …` | Credentials in custom headers, unless their name sounds like a secret |
| Credentials in URLs | `scheme://user:password@host`, also a long token without a colon | A short user name alone, as in `ssh://git@host` |
| Named secrets | Values of names containing `password`, `passwd`, `pwd`, `passphrase`, `secret`, `token`, `api_key`, `access_key`, `private_key`, `credential`, `session_id` and similar, in `key=value`, JSON, YAML, XML and `--key value` | Names in other languages, multi-line YAML values, a password containing a space, `&` or `;` without quotes. Prose such as "password: required" is flagged |
| Finnish personal identity codes | `DDMMYY`, a century sign, three digits and a check character, in capital or small letters. All century signs: `+`, `-`, `Y`, `X`, `W`, `V`, `U` and `A` to `F`. The date must exist and the check character must be right | Codes with a typing error or a space, and codes without the last four characters. Codes of other countries |
| Telephone numbers | Finnish mobile numbers, such as `0401234567` and `040 123 4567`; landline and service numbers with a space or hyphen after the area code, such as `09 123 4567`; `+358`, `00358` and `+358 (0)40`; other numbers with `+`, a country code and 9 to 15 digits in all | Landline and service numbers written without any space or hyphen; numbers with dots or slashes; short numbers such as 112; foreign numbers without `+`. An identifier of ten digits that starts with `04` or `050` is flagged |
| Email addresses | ASCII and international addresses, `%40` instead of `@` | Addresses without a dot in the domain, quoted local parts |
| IPv4 addresses | Four numbers from 0 to 255 and `ip-10-0-0-5` host names | Version numbers with four parts are flagged. Decimal or hexadecimal forms are missed |
| IPv6 addresses | Full, shortened and IPv4-mapped forms | Addresses without any digit, such as `fe::a` |
| Repeated values | Other occurrences of a secret found by the rules above, if it is at least 16 characters, or 6 with letters and digits | Changed forms, for example Base64 or URL-encoded |

Values such as `null`, `true` and `****`, and numbers after names ending in `tokens`, are not flagged.

Names of people, companies, host names, customer numbers, street addresses and file paths with user names have
**no** rule. Add them as your own patterns or mark them by hand.

## Your own patterns

A pattern is plain text or a .NET regular expression, and ignores case. Look-around, backreferences and atomic groups are not
available: the search uses .NET's non-backtracking engine, whose time grows evenly with the size of the text, so that no
pattern or log can make it hang.

Settings can be saved to a file and loaded again. The file contains your patterns, so treat it like the secrets it describes.
Format version 1:

```json
{
  "version": 1,
  "disabledRules": ["ipv4"],
  "customPatterns": [{ "pattern": "PRJ-[0-9]+", "isRegex": true, "matchCase": true }],
  "findRepeats": true
}
```

Rule ids: `private-key`, `known-token`, `jwt`, `http-auth`, `url-credentials`, `named-secret`, `personal-identity-code`,
`phone`, `email`, `ipv4`, `ipv6`.
