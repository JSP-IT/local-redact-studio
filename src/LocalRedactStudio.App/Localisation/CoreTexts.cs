using LocalRedactStudio.Core;

namespace LocalRedactStudio.App.Localisation;

/// <summary>The messages, rule names and rule descriptions of the core library in Finnish, by the English text.</summary>
internal static class CoreTexts
{
    public static IReadOnlyDictionary<string, string> Finnish { get; } = new Dictionary<string, string>
    {
        [Messages.OriginalIsNeverOverwritten] = "Alkuperäistä tiedostoa ei korvata koskaan. Valitse toinen tiedostonimi.",
        [Messages.TargetIsFolder] = "Tämä on kansio. Valitse tiedostonimi.",
        [Messages.TargetExists] = "Samanniminen tiedosto on jo olemassa. Valitse toinen tiedostonimi.",
        [Messages.CannotSave] = "Tiedostoa ei voitu tallentaa. Tarkista, että kansio on olemassa ja että voit tallentaa siihen.",

        [Messages.SourceIsFolder] = "Tämä on kansio. Valitse PNG-, JPEG- tai tekstitiedosto.",
        [Messages.SourceIsMissing] = "Tiedostoa ei ole.",
        [Messages.NoPermission] = "Sinulla ei ole oikeutta lukea tiedostoa.",
        [Messages.CannotRead] = "Tiedostoa ei voitu lukea.",
        [Messages.EmptyFile] = "Tiedosto on tyhjä.",
        [Messages.ImageFileTooLarge] = "Tiedosto on liian suuri. Kuva saa olla enintään {0} Mt.",
        [Messages.TextFileTooLarge] = "Tiedosto on liian suuri. Tekstitiedosto saa olla enintään {0} Mt.",
        [Messages.UnsupportedImage] = "Tämä näyttää olevan {0}-kuva. Sovellus avaa vain PNG- ja JPEG-kuvia ja tekstitiedostoja.",
        [Messages.UnsupportedPdf] = "Tämä näyttää olevan PDF-asiakirja. Sovellus avaa vain PNG- ja JPEG-kuvia ja tekstitiedostoja.",
        [Messages.UnsupportedZip] = "Tämä näyttää olevan ZIP-paketti tai Office-asiakirja. Sovellus avaa vain PNG- ja JPEG-kuvia ja tekstitiedostoja.",
        [Messages.UnsupportedGzip] = "Tämä näyttää olevan gzip-paketti. Sovellus avaa vain PNG- ja JPEG-kuvia ja tekstitiedostoja.",

        [Messages.NotText] = "Tämä ei näytä tekstitiedostolta, sillä siinä on muutakin kuin tekstiä.",
        [Messages.DamagedUtf16] = "Tiedosto on merkitty UTF-16-muotoiseksi, mutta se on vioittunut.",
        [Messages.ReadAsWindows1252] = "Tiedosto ei ole kelvollista UTF-8-tekstiä, joten se luettiin Windows-1252-muotoisena. Tarkista, että esimerkiksi ä ja é näkyvät oikein.",

        [Messages.PatternIsEmpty] = "Oma hakuehto on tyhjä.",
        [Messages.PatternIsTooLong] = "Oma hakuehto on pidempi kuin {0} merkkiä.",
        [Messages.PatternIsNotAvailable] = "Omissa hakuehdoissa ei voi käyttää ennakoivia ehtoja, takaisinviittauksia eikä atomisia ryhmiä, koska haku voisi niiden takia kestää tunteja.",
        [Messages.PatternIsInvalid] = "Oma hakuehto ei ole kelvollinen säännöllinen lauseke.",
        [Messages.TooManyPatterns] = "Omia hakuehtoja voi olla enintään {0}.",
        [Messages.SettingsAreInvalid] = "Tämä ei ole kelvollinen hakuasetusten tiedosto.",
        [Messages.SettingsVersion] = "Asetustiedoston versio on {0}, mutta tämä sovellus lukee versiota {1}.",
        [Messages.SearchStopped] = "Haku lopetettiin, kun osumia oli {0:N0}. Loppua tekstistä ei tarkistettu.",
        [Messages.RuleTimedOut] = "Haku ”{0}” kesti liian kauan ja jäi kesken. Sen tulokset puuttuvat.",
        [Messages.PatternTimedOut] = "Haku ”Oma hakuehto {0}” kesti liian kauan ja jäi kesken. Sen tulokset puuttuvat.",

        [Messages.NoMemoryToOpen] = "Muisti ei riitä kuvan avaamiseen.",
        [Messages.NoMemoryToRedact] = "Muisti ei riitä kuvan peittämiseen.",
        [Messages.TooManyPixels] = "Kuva on liian suuri ({0} × {1} kuvapistettä). Kuvassa saa olla enintään {2} miljoonaa kuvapistettä ja sivulla {3} kuvapistettä.",
        [Messages.DamagedImage] = "Kuva on vioittunut tai epätäydellinen, joten sitä ei voi avata turvallisesti.",
        [Messages.DamagedFile] = "{0}-tiedosto on vioittunut tai epätäydellinen.",
        [Messages.CannotEncode] = "Kuvan muodostaminen ei onnistunut.",
        [Messages.FailedCheck] = "Valmis kuva ei läpäissyt turvatarkistusta, joten sitä ei tallennettu.",
        [Messages.FailedTextCheck] = "Valmis teksti ei läpäissyt tarkistusta, joten sitä ei tallennettu.",

        [Messages.TextPart] = "Tekstit (voi sisältää otsikoita, tekijöitä, ohjelmien nimiä ja tekoälykehotteita)",
        [Messages.PngExifPart] = "EXIF-tiedot (voi sisältää paikan, laitteen ja ajan)",
        [Messages.JpegExifPart] = "EXIF-tiedot (voi sisältää paikan, laitteen, ajan ja pikkukuvan)",
        [Messages.XmpPart] = "XMP-tiedot (voi sisältää tekijät ja muokkaushistorian)",
        [Messages.PhotoshopPart] = "Photoshop- ja IPTC-tiedot (voi sisältää kuvatekstejä ja tekijöitä)",
        [Messages.AdobePart] = "Adoben väritiedot",
        [Messages.TimePart] = "Viimeisen muutoksen aika",
        [Messages.ColourProfilePart] = "Väriprofiili",
        [Messages.ColourPrecisionPart] = "Värien tarkkuus",
        [Messages.ResolutionPart] = "Tulostustarkkuus",
        [Messages.AnimationPart] = "Animaation kuvat",
        [Messages.HeaderPart] = "Pikkukuva tai muita otsaketietoja",
        [Messages.CommentPart] = "Kommentti",
        [Messages.StrayMarkerPart] = "Irrallinen merkintä",
        [Messages.ApplicationPart] = "Ohjelman omia tietoja ({0})",
        [Messages.OtherPart] = "Muita tietoja ({0})",
        [Messages.TrailingPart] = "Kuvan lopun jälkeiset tiedot (voi sisältää kuvan aiemman version)",

        ["Private keys"] = "Yksityiset avaimet",
        ["PEM and PGP private key blocks, also when the end is cut off."] = "PEM- ja PGP-muotoiset yksityiset avaimet, myös silloin kun loppu puuttuu.",
        ["Access tokens"] = "Käyttöavaimet",
        ["Tokens with a known prefix: AWS, GitHub, GitLab, Slack, Google, Stripe, npm, PyPI, Docker, SendGrid, Hugging Face, sk-…"] =
            "Palvelujen käyttöavaimet, joilla on tunnettu alku: AWS, GitHub, GitLab, Slack, Google, Stripe, npm, PyPI, Docker, SendGrid, Hugging Face, sk-…",
        ["JSON Web Tokens"] = "JWT-tunnisteet",
        ["Three Base64 parts that start with eyJ."] = "Kolmiosaiset Base64-merkkijonot, jotka alkavat merkeillä eyJ.",
        ["HTTP credentials"] = "HTTP-tunnukset",
        ["Authorization and Cookie headers and Bearer tokens."] = "Authorization- ja Cookie-otsakkeet sekä Bearer-tunnisteet.",
        ["Credentials in URLs"] = "Tunnukset verkko-osoitteissa",
        ["The user name and password part of scheme://user:password@host."] = "Käyttäjätunnus ja salasana osoitteessa, joka on muotoa scheme://user:password@host.",
        ["Named secrets"] = "Salasanat ja muut salaiset asetukset",
        ["Values of settings called password, secret, token, api_key and similar, in key=value, JSON, YAML, XML and command lines."] =
            "Arvot, joiden nimi on password, secret, token, api_key tai vastaava. Haku tuntee muodot nimi=arvo, JSON, YAML, XML ja komentorivin.",
        ["Finnish personal identity codes"] = "Henkilötunnukset",
        ["With a valid date and check character, and all century signs."] = "Suomalaiset henkilötunnukset, joissa päivämäärä ja tarkistusmerkki ovat oikein. Haku tuntee kaikki vuosisatamerkit.",
        ["Telephone numbers"] = "Puhelinnumerot",
        ["Finnish numbers in national and international form, and others that start with + and a country code."] =
            "Suomalaiset puhelinnumerot kotimaisessa ja kansainvälisessä muodossa sekä muut numerot, joiden alussa on + ja maatunnus.",
        ["Email addresses"] = "Sähköpostiosoitteet",
        ["Including international and URL-encoded ones."] = "Myös kansainväliset ja URL-koodatut osoitteet.",
        ["IPv4 addresses"] = "IPv4-osoitteet",
        ["Four numbers from 0 to 255. Version numbers with four parts look the same."] = "Neljä lukua väliltä 0–255. Neliosaiset versionumerot näyttävät samalta.",
        ["IPv6 addresses"] = "IPv6-osoitteet",
        ["Full, shortened and IPv4-mapped forms."] = "Täydet ja lyhennetyt osoitteet sekä osoitteet, joiden lopussa on IPv4-osoite.",
    };

    /// <summary>A text without a translation is shown in English. A test keeps that from happening.</summary>
    public static string ToFinnish(Message message) => string.Format(
        Texts.FinnishNumbers,
        Finnish.GetValueOrDefault(message.Format, message.Format),
        [.. message.Arguments.Select(a => a is Message part ? ToFinnish(part) : a)]);
}
