# Siisti aineisto ennen jakamista

[In English](../safe-sharing.md)

## Kumpaa sovellusta käytät mihinkin

Local Redact Studio ja [Document Privacy Studio](https://github.com/JSP-IT/document-privacy-studio) ovat kaksi erillistä
sovellusta. Voit käyttää kumpaakin myös yksin. Molemmat toimivat vain omalla tietokoneellasi, eikä kumpikaan muuta
alkuperäistä tiedostoa.

| Aineisto | Sovellus | Mitä se tekee |
|---|---|---|
| Kuvakaappaukset ja muut PNG- ja JPEG-kuvat | Local Redact Studio | Peittää merkitsemäsi alueet, jättää metatiedot pois ja tallentaa kopion |
| Lokit ja muut tekstitiedostot | Local Redact Studio | Ehdottaa peitettäviä kohtia, peittää hyväksymäsi ja tallentaa kopion |
| Word-, Excel- ja PowerPoint-tiedostot sekä OpenDocument-tekstit | Document Privacy Studio | Luettelee tekijät, kommentit, jäljitetyt muutokset, piilotetun sisällön ja muut metatiedot. Se ei poista mitään |
| PDF-tiedostot, myös skannatut, sekä äänitteet ja videot | Ei kumpikaan | |

## Tässä järjestyksessä

1. **Jaa vähemmän.** Rajaa kuvakaappaus, kopioi lokista vain tarpeelliset rivit ja lähetä vain ne sivut, joita tarvitaan.
2. **Peitä ensin kuvat ja lokit,** ennen kuin lisäät ne asiakirjaan. Document Privacy Studio ei tutki kuvien sisältöä.
   Toimisto-ohjelmassa kuvan päälle piirretty laatikko ei peitä mitään, koska kuva on yhä tiedostossa. Myös siellä rajatusta
   kuvasta voivat olla tallessa pois rajatut osat.
3. **Viimeistele asiakirja.** Hyväksy tai hylkää jäljitetyt muutokset ja poista kommentit.
4. **Tarkista asiakirja** Document Privacy Studiolla ja käy havainnot läpi.
5. **Poista ylimääräinen** toimisto-ohjelmassa, esimerkiksi sen omalla asiakirjan tarkistuksella.
6. **Tarkista tallennettu tiedosto uudelleen.** Raportissa on tiedoston SHA-256-tarkiste, josta näet, mitä versiota raportti
   koskee.
7. **Katso tulos itse läpi,** ja jaa juuri se tiedosto.

Jos oikea salasana, avain tai tunnus on päässyt näkyviin, vaihda se. Kopion peittäminen ei peru sitä, että joku on voinut
nähdä sen.

## Mitä kumpikaan sovellus ei tee

- Ne eivät löydä nimiä, asiakasnumeroita eivätkä muita henkilötietoja asiakirjan näkyvästä tekstistä. Lokista nimet löytyvät
  vain, jos lisäät ne omiksi hakuehdoiksi.
- Ne eivät lue kuvissa olevaa tekstiä eivätkä asiakirjan sisällä olevien kuvien metatietoja.
- Ne eivät avaa PDF-tiedostoja. Jos teet PDF-tiedoston, tee se siistitystä asiakirjasta ja katso sen ominaisuudet
  PDF-lukijassa.
- Ne eivät avaa linkkejä, upotettuja tiedostoja eivätkä makroja. Ne eivät ota yhteyttä mihinkään, eivät myöskään toisiinsa.
  Siirrät tiedostot itse.
- Ne eivät lupaa, että tulos on nimetön. Jos havaintoja ei ole, vain tunnetut paikat olivat tyhjiä.

## Kuvat

- Katso muutakin kuin ilmeisintä: selaimen välilehtiä, kirjanmerkkejä, osoiteriviä, ilmoituksia, ikkunoiden otsikoita,
  profiilikuvia, QR-koodeja ja heijastuksia.
- Peitä koko kenttä eikä vain kirjaimia. Peitetyn alueen leveys antaa vihjeen tekstin pituudesta.
- Jätä reunoille varaa, varsinkin jos kuva on joskus ollut JPEG-muodossa.
- Peitä jokainen kohta, jossa sama tieto näkyy.

## Lokit

- Lue koko tulos, älä vain merkittyjä kohtia. Nimille, palvelinten nimille, asiakasnumeroille ja poluille ei ole omaa
  sääntöä.
- Lisää tietämäsi nimet omiksi hakuehdoiksi, ennen kuin käyt ehdotukset läpi.
- Numeroiduista merkinnöistä näkee, mitkä arvot ovat samoja. Jätä numerointi pois, jos sitäkään ei saa paljastaa.
- Kellonajoista, summista ja poikkeuksellisista tapahtumista voi tunnistaa ihmisen ilman nimeäkin.

## Tarkistusraportit

Document Privacy Studion raportissa ovat ne nimet, osoitteet ja polut, jotka se löysi. Älä lähetä raporttia siistityn
asiakirjan mukana. Jos joku tarvitsee raportin, avaa se Local Redact Studiossa: HTML-, Markdown- ja JSON-raportit ovat
tekstitiedostoja. Lisää nimet omiksi hakuehdoiksi, sillä ilman niitä sovellus ehdottaa peitettäväksi vain
sähköpostiosoitteita ja muita sellaisia tietoja.

## Kun jaat

- Avaa tallennettu tiedosto ja tarkista se vielä kerran. Varmista, että liität mukaan kopion etkä alkuperäistä.
- Myös tiedoston nimi näkyy vastaanottajalle.
- Älä liitä alkuperäistä mihinkään verkkopalveluun tarkistusta varten.
- Jos käytät [Security Audit Toolkitia](https://github.com/JSP-IT/security-audit-toolkit), voit lisätä peitetyt kopiot ja
  tarkistusraportit siihen todisteiksi, mutta tallenna peitetty `.ini`-, `.conf`- tai `.env`-tiedosto ensin
  `.txt`-tiedostoksi.

## Vie yhteenveto Security Audit Toolkitiin

[Peittämisen yhteenveto](../redaction-summary.md) (sivu on englanniksi) kertoo, miten peitetty kopio tehtiin: montako kohtaa
peitettiin ja mitkä tarkistukset menivät läpi. Se voi tukea muuta todistusaineistoa arvioinnissa. Tähän tarvitaan Security Audit
Toolkitin versiota 0.2.1 uudempi versio.

1. Tallenna peitetty kopio Local Redact Studiossa, avaa se ja käy se kokonaan läpi.
2. Rastita **Olen käynyt läpi koko tallennetun kopion** ja valitse **Tallenna yhteenveto…**. Anna tiedostolle nimi, joka ei
   paljasta mitään luottamuksellista, sillä nimi näkyy muillekin.
3. Avaa Security Audit Toolkitissa tuontisivu (**Imports**) ja valitse tallennettu JSON-tiedosto. Sovellukset eivät ota
   yhteyttä toisiinsa, joten siirrät tiedoston itse.

Yhteenvedossa ei ole tiedoston nimeä, arvoja eikä hakuehtoja. Siitä ei myöskään näe, mitä tiedostoa se koskee, joten kirjaa
se tarvittaessa arviointiin. Yhteenveto ei todista, että kaikki arkaluonteinen tieto löytyi tai poistettiin.
