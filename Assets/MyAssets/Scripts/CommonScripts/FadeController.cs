using UnityEngine;              // MonoBehaviour, Debug, Time, Mathf jne.
using UnityEngine.UI;           // Image-komponentti (UI)
using System.Collections;       // Tarvitaan IEnumeratoriin

public class FadeController : MonoBehaviour
{
    // Kuinka kauan feidaus kestää sekunteina (1 = yksi sekunti).
    // Tätä voi säätää Inspectorissa.
    public float fadeDuration = 1f;

    // Viittaus UI Image -komponenttiin (siihen samaan missä tämä skripti on).
    // Tätä Imageä feidataan muuttamalla sen väriä (alfa-arvoa).
    private Image panelImage;

    // Muistaa tällä hetkellä käynnissä olevan Coroutine-feidauksen.
    // Tarvitaan, jotta voidaan pysäyttää edellinen feidaus ennen uuden aloittamista.
    private Coroutine currentRoutine;

    // Tallennetaan Imagen alkuperäinen väri (sisältää myös alkuperäisen alfa-arvon).
    // Tätä käytetään FadeIn()-metodissa, jotta palataan alkuperäiseen läpinäkyvyyteen.
    private Color originalColor;

    private void Awake()
    {
        // Haetaan Image-komponentti samasta GameObjectista.
        // Tämä toimii vain, jos skripti on liitetty UI Image -objektiin.
        panelImage = GetComponent<Image>();

        // Turvatarkistus: jos Image-komponenttia ei löydy, feidaus ei voi toimia.
        if (panelImage == null)
        {
            Debug.LogError("panel dont have a Image component");
            return; // Lopetetaan Awake, koska ilman Imageä ei voi jatkaa.
        }

        // Tallennetaan alkuperäinen väri heti alussa.
        // Tämä sisältää:
        // - RGB (väri: esim. musta)
        // - A (alpha / läpinäkyvyys: 0 = läpinäkyvä, 1 = täysin näkyvä)
        // FadeIn() käyttää erityisesti originalColor.a -arvoa.
        originalColor = panelImage.color;
    }

    // FadeIn: feidataan kohti alkuperäistä alpha-arvoa.
    // Esim. jos originalColor.a = 1, ruutu feidaa täysin näkyväksi (täysin tumma peitto).
    // => lambda-syntaksi on vain lyhyempi tapa kirjoittaa metodi.
    public void FadeIn() => StartFade(originalColor.a);

    // FadeOut: feidataan kohti alpha 0 (täysin läpinäkyvä).
    // Tämä "paljastaa" taustalla olevan menun/pelin.
    public void FadeOut() => StartFade(0f);

    private void StartFade(float targetAlpha)
    {
        // Jos joku feidaus on jo käynnissä, pysäytetään se ensin.
        // Muuten kaksi coroutinea muuttaisi alpha-arvoa samaan aikaan -> glitch/nykiminen.
        if (currentRoutine != null) StopCoroutine(currentRoutine);

        // Käynnistetään uusi feidauscoroutine ja talletetaan sen viittaus currentRoutineen.
        currentRoutine = StartCoroutine(FadeRoutine(targetAlpha));
    }

    // IEnumerator + yield return mahdollistavat hallitun while-loopin, joka etenee framesta toiseen.
    private IEnumerator FadeRoutine(float targetAlpha)
    {
        // time mittaa, kuinka kauan feidausta on jo tehty.
        float time = 0f;

        // startAlpha on nykyinen alpha ennen feidausta.
        // Tämä mahdollistaa feidauksen aloittamisen "mistä tahansa" alpha-tilasta.
        float startAlpha = panelImage.color.a;

        // Toistetaan joka framella kunnes feidausajan pituus on täynnä.
        while (time < fadeDuration)
        {
            // Lisätään kulunut aika tähän feidausjaksoon.
            // Time.deltaTime = framessa kulunut aika sekunteina.
            time += Time.deltaTime;

            // t normalisoidaan välille 0..1 (0 alussa, 1 lopussa).
            float t = time / fadeDuration;

            // Haetaan tämänhetkinen väri.
            // (RGB pysyy samana, vain alpha muuttuu.)
            Color c = panelImage.color;

            // Lerp tekee suoran siirtymän startAlpha -> targetAlpha ajan funktiona.
            //Lerppaaminen tarkoittaa että vaihdetaan väriä pikkuhiljaa
            //t on kulunut aika, jota käytetään kertoimena
            // (targetAlpha - startAlpha) * t
            // Kun t = 0, tulos on startAlpha
            // Kun t = 1, tulos on targetAlpha
            c.a = Mathf.Lerp(startAlpha, targetAlpha, t);

            // Asetetaan uusi väri takaisin Imageen.
            panelImage.color = c;

            // Odotetaan seuraavaan frameen, jotta muutos tapahtuu ajan kanssa.
            yield return null;
        }

        // final value
        // Varmistetaan lopuksi tarkka targetAlpha (ei jää esim. 0.0001 tms).
        Color final = panelImage.color;
        final.a = targetAlpha;
        panelImage.color = final;

        // Merkitään, ettei coroutine ole enää käynnissä.
        // Tämä mahdollistaa myöhemmin uuden feidauksen ilman turhaa StopCoroutinea.
        currentRoutine = null;
    }
}
