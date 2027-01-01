using System.Globalization;

namespace LocalRedactStudio.App.Localisation;

public sealed partial class Texts
{
    /// <summary>1 234 567, with spaces that do not break a line. Made here, as there is no culture data.</summary>
    internal static CultureInfo FinnishNumbers { get; } = MakeFinnishNumbers();

    public static Texts Finnish { get; } = new()
    {
        LanguageLabel = "Kieli",
        Open = "Avaa…",
        PreviewResult = "Näytä tulos",
        PreviewResultTip = "Näyttää, mitä peitetty kopio sisältää.",
        SaveCopy = "Tallenna peitetty kopio…",
        WelcomeIntroduction = "Tällä sovelluksella valmistelet kuvakaappaukset ja lokit jaettaviksi. Kaikki tapahtuu tällä tietokoneella: sovellus ei käytä verkkoa lainkaan.",
        WelcomeImages = "• Kuvat: piirrä suorakulmio kaiken sen päälle, mitä muut eivät saa nähdä. Kuvapisteiden tilalle tulee yksi väri, ja metatiedot poistetaan.",
        WelcomeLogs = "• Lokit: sovellus ehdottaa peitettäviksi sähköpostiosoitteita, puhelinnumeroita, IP-osoitteita, henkilötunnuksia sekä tavallisimpia salasanoja ja tunnuksia. Sinä päätät, mitä peitetään, ja voit merkitä lisää itse.",
        WelcomeResult = "• Tulos on aina uusi tiedosto. Alkuperäistä ei muuteta koskaan.",
        WelcomeNotice = "Automaattinen haku ei löydä kaikkea salaista, eikä se tutki kuvien sisältöä. Tarkista tulos aina itse, ennen kuin jaat sen.",
        StatusStart = "Avaa PNG- tai JPEG-kuva tai tekstitiedosto. Voit myös pudottaa tiedoston tähän.",
        StatusOpened = "Tiedosto on avattu. Alkuperäistä vain luetaan, sitä ei muuteta koskaan.",
        NotEnoughMemory = "Muisti ei riitä tämän tiedoston käsittelyyn.",

        Reviewed = "Olen käynyt läpi koko tallennetun kopion",
        SummaryHelp = "Sen jälkeen voit tallentaa tästä kopiosta yhteenvedon. Siinä on lukumääriä ja tarkistusten tulokset, mutta ei tiedoston nimeä, arvoja eikä hakuehtoja.",
        SaveSummary = "Tallenna yhteenveto…",
        SavedSummary = name => $"{name} on tallennettu. Yhteenveto ei todista, että kaikki arkaluonteinen tieto löytyi tai poistettiin.",

        AreasToCover = "Peitettävät alueet",
        AreasHelp = "Lisää alue vetämällä hiirellä kuvan päällä. Siirrä aluetta vetämällä sitä, ja muuta sen kokoa vetämällä reunasta. Nuolinäppäimet siirtävät valittua aluetta, ja vaihtonäppäimen kanssa ne muuttavat sen kokoa.",
        Add = "Lisää",
        Delete = "Poista",
        DeleteAll = "Poista kaikki",
        Undo = "Kumoa",
        Redo = "Tee uudelleen",
        At = " kohdassa ",
        Left = "Vasen",
        Top = "Ylä",
        Width = "Leveys",
        Height = "Korkeus",
        BlocksNotice = "JPEG-pakkaus jättää yksityiskohdista jälkiä viereisiin kuvapisteisiin. Siksi alue peitetään kokonaisina pakkauslohkoina, kuten katkoviiva näyttää.",
        RedactedCopy = "Peitetty kopio",
        CoverWith = "Peiteväri",
        Black = "Musta",
        White = "Valkoinen",
        Grey = "Harmaa",
        Format = "Muoto",
        FormatPng = "PNG (tarkka)",
        FormatJpeg = "JPEG (pienempi)",
        Quality = "Laatu",
        JpegQuality = "JPEG-kuvan laatu",
        LeftOut = "Kopiosta jätetään pois",
        NoMetadata = "Tässä tiedostossa ei ole metatietoja.",
        Transparency = "Läpinäkyvyys (tilalla on valkoinen, kuten tässä näkyy)",
        ZoomIn = "Lähennä",
        ZoomOut = "Loitonna",
        ZoomFit = "Sovita",
        ImagesAreNotSearched = "Kuvista ei etsitä mitään automaattisesti. Tarkista itse nimet, osoitteet, välilehdet, ilmoitukset ja heijastukset.",
        Image = "Kuva",
        PixelSize = (width, height) => $"{width} × {height} kuvapistettä",
        SavedImage = (name, areas) => areas switch
        {
            0 => $"{name} on tallennettu. Mitään ei peitetty, vain metatiedot poistettiin.",
            1 => $"{name} on tallennettu. Yksi alue peitettiin ja metatiedot poistettiin. Katso tiedosto läpi, ennen kuin jaat sen.",
            _ => $"{name} on tallennettu. {areas} aluetta peitettiin ja metatiedot poistettiin. Katso tiedosto läpi, ennen kuin jaat sen.",
        },

        Proposals = "Ehdotukset",
        WhatToLookFor = "Mitä etsitään",
        AcceptAll = "Hyväksy kaikki",
        RejectAll = "Hylkää kaikki",
        RedactSelection = "Peitä valittu teksti",
        RedactSelectionTip = "Valitse ensin teksti vasemmalta.",
        NumberValues = "Numeroi samat arvot",
        NumberValuesTip = "Tilalle tulee esimerkiksi [REDACTED:IP-2], jotta lokia voi yhä seurata. Samalla näkyy, mitkä peitetyt arvot ovat samoja.",
        ProposedRedactions = "Peitettäviksi ehdotetut kohdat",
        Line = "Rivi ",
        FindRepeats = "Löydetyn salaisuuden muut esiintymät",
        YourPatterns = "Omat hakuehdot",
        YourPattern = "Oma hakuehto",
        PatternsHelp = "Esimerkiksi nimet, asiakasnumerot ja sisäiset palvelinnimet. Jokaista osumaa ehdotetaan peitettäväksi.",
        PatternPlaceholder = "Kaikkialta peitettävä teksti",
        RegularExpression = "Säännöllinen lauseke",
        Remove = "Poista",
        SettingsFile = "Asetustiedosto",
        SettingsHelp = "Sovellus ei muista mitään seuraavaan käyttökertaan. Tallennetussa tiedostossa on omat hakuehtosi, joten pidä se omana tietonasi.",
        LoadSettings = "Lataa…",
        SaveSettings = "Tallenna…",
        SearchNotice = "Haku ei löydä kaikkea salaista. Lue tulos itse, ennen kuin jaat sen.",
        OriginalText = "Alkuperäinen teksti",
        RedactedText = "Peitetty teksti",
        MarkedByYou = "Itse merkitty",
        RepeatedValue = "Toistuva arvo",
        CustomPattern = "Oma hakuehto",
        NothingFound = "Mitään ei löytynyt",
        Accepted = (accepted, all) => $"Ehdotuksista peitetään {Number(accepted, FinnishNumbers)} / {Number(all, FinnishNumbers)}",
        Lines = count => count == 1 ? "1 rivi" : $"{Number(count, FinnishNumbers)} riviä",
        Remaining = count => count == 1
            ? "Yksi peitetty arvo näkyy vielä muualla tekstissä."
            : $"{Number(count, FinnishNumbers)} peitettyä arvoa näkyy vielä muualla tekstissä.",
        SavedText = (name, places, remaining) => Join(
            $"{name} on tallennettu.",
            places == 1 ? "Yksi kohta peitettiin." : $"{Number(places, FinnishNumbers)} kohtaa peitettiin.",
            remaining,
            "Lue tiedosto läpi, ennen kuin jaat sen: automaattinen haku ei löydä kaikkea."),

        OpenTitle = "Avaa kuva tai tekstitiedosto",
        SaveCopyTitle = "Tallenna peitetty kopio",
        LoadSettingsTitle = "Lataa hakuasetukset",
        SaveSettingsTitle = "Tallenna hakuasetukset",
        SaveSummaryTitle = "Tallenna peittämisen yhteenveto",
        ImagesAndTextFiles = "Kuvat ja tekstitiedostot",
        PngImage = "PNG-kuva",
        JpegImage = "JPEG-kuva",
        TextFile = "Tekstitiedosto",
        DetectionSettings = "Hakuasetukset",
        RedactionSummary = "Peittämisen yhteenveto",
        AllFiles = "Kaikki tiedostot",

        Say = CoreTexts.ToFinnish,
        Controls = new Dictionary<string, string>
        {
            ["StringTextFlyoutCutText"] = "Leikkaa",
            ["StringTextFlyoutCopyText"] = "Kopioi",
            ["StringTextFlyoutPasteText"] = "Liitä",
            ["StringManagedFileChooserOkText"] = "OK",
            ["StringManagedFileChooserCancelText"] = "Peruuta",
            ["StringManagedFileChooserFileNamePlaceholder"] = "Tiedoston nimi",
            ["StringManagedFileChooserNameColumn"] = "Nimi",
            ["StringManagedFileChooserDateModifiedColumn"] = "Muokattu",
            ["StringManagedFileChooserTypeColumn"] = "Tyyppi",
            ["StringManagedFileChooserSizeColumn"] = "Koko",
            ["StringManagedFileChooserShowHiddenFilesText"] = "Näytä piilotetut tiedostot",
            ["StringManagedFileChooserOverwritePromptFileAlreadyExistsText"] = "{0} on jo olemassa. Korvataanko se?",
            ["StringManagedFileChooserOverwritePromptConfirmText"] = "Kyllä",
            ["StringManagedFileChooserOverwritePromptCancelText"] = "Ei",
        },
    };

    private static CultureInfo MakeFinnishNumbers()
    {
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NumberGroupSeparator = "\u00A0";
        culture.NumberFormat.NumberDecimalSeparator = ",";
        return culture;
    }
}
