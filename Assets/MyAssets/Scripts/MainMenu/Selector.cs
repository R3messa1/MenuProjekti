using UnityEngine;
using TMPro;

// lisätään 9.3:
using System.Collections;                 // lisätään 9.3: tarvitaan Coroutinea (IEnumerator + StartCoroutine)
using UnityEngine.SceneManagement;        // lisätään 9.3: tarvitaan SceneManager.LoadScene

// Tämä skripti hoitaa "valitsimen" (selector) valikkoteksteille.
// Ideana: valikossa on lista tekstejä (items), joista yksi on aina valittuna.
// Nuolinäppäimillä liikutaan ylös/alas ja Enter/Välilyönti aktivoi valinnan.
public class Selector : MonoBehaviour
{
    // Taulukko valikkokohteista (TextMeshPro-tekstit), jotka näkyvät ruudulla.
    // Nämä asetetaan Inspectorissa: vedä valikon tekstielementit tähän järjestyksessä.
    public TMP_Text[] items;

    // Valikkokohteen normaali väri (kun EI ole valittuna).
    public Color normalColor = Color.white;

    // Valikkokohteen korostusväri (kun on valittuna).
    public Color highlightColor = Color.yellow;

    // index kertoo, mikä valikkokohde on tällä hetkellä valittuna.
    // 0 = ensimmäinen, 1 = toinen, jne.
    private int index = 0;

    // lisätään 9.3:
    // Viittaus FadeControlleriin (fade_object), jolla tehdään tumennus ennen scenen vaihtoa.
    // Vedä Inspectorissa tähän se GameObject/komponentti, jossa FadeController on kiinni.
    public FadeController fade; // lisätään 9.3:

    // Start ajetaan kerran, kun peli/scene alkaa ja tämä komponentti aktivoituu.
    void Start()
    {
        // Päivitetään värit heti alkuun, jotta oikea kohta näkyy korostettuna.
        UpdateColors();
    }

    // Update ajetaan jokaisella framella (useita kertoja sekunnissa).
    // Tässä kuunnellaan näppäimistön painalluksia ja reagoidaan niihin.
    void Update()
    {
        // Jos käyttäjä painaa ylösnuolta:
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            // Vähennetään indeksiä yhdellä (liikutaan "ylös").
            // Modulo-lasku ( % items.Length ) varmistaa, että kun mennään listan ohi,
            // palataan listan loppuun (esim. 0 -> viimeinen).
            index = (index - 1 + items.Length) % items.Length;

            // Päivitetään värit, jotta uusi valinta korostuu.
            UpdateColors();
        }

        // Jos käyttäjä painaa alasnuolta:
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            // Lisätään indeksiä yhdellä (liikutaan "alas").
            // Modulo-lasku varmistaa, että kun mennään viimeisestä yli,
            // palataan takaisin alkuun (esim. viimeinen -> 0).
            index = (index + 1) % items.Length;

            // Päivitetään värit uuden valinnan mukaisiksi.
            UpdateColors();
        }

        // Jos käyttäjä painaa Enteriä TAI välilyöntiä:
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            // Aktivoidaan tällä hetkellä valittuna oleva valikkokohta.
            ActivateItem(index);
        }
    }

    // Tämä lisätään 2.3:
    // Tämä metodi mahdollistaa indeksin vaihtamisen myös muualta
    // (esim. hiiriohjauksella / hoverilla).
    // Jos haluat, että hover/click vaihtaa valinnan, voit kutsua SetIndex(i).
    public void SetIndex(int i)
    {
        // Tämä lisätään 2.3:
        // Asetetaan valittu indeksi annetuksi arvoksi.
        index = i;

        // Tämä lisätään 2.3:
        // Päivitetään värit heti, jotta uusi hover-valinta näkyy oikein.
        UpdateColors();
    }

    // Tämä metodi käy kaikki valikkokohteet läpi ja asettaa niiden värit oikein:
    // valittu kohta = highlightColor, muut = normalColor.
    void UpdateColors()
    {
        // Silmukka käy läpi items-taulukon kaikki tekstit.
        for (int i = 0; i < items.Length; i++)
        {
            // Ternary-operaattori (ehto ? arvo1 : arvo2):
            // Jos i == index -> korostusväri, muuten normaaliväri.
            items[i].color = (i == index) ? highlightColor : normalColor;
        }
    }

    // Tämä metodi suorittaa valikon toiminnon valitun indeksin perusteella.
    // Käytännössä tänne laitetaan "mitä tapahtuu kun valinta hyväksytään".
    public void ActivateItem(int i)
    {
        // Tämä lisätään 2.3:
        // Tätä metodia voidaan kutsua myös hiirellä klikkaamalla,
        // ei pelkästään Enterillä tai välilyönnillä.

        // Tulostetaan konsoliin, mikä teksti valittiin (hyödyllinen debuggaamiseen).
        Debug.Log("Selected: " + items[i].text);

        // lisätään 9.3:
        // Seuraavaksi lisätään scenen vaihto (ja Quit Game) valikon tekstin perusteella.
        // HUOM: Tekstien pitää olla täsmälleen samat kuin alla olevissa vertailuissa.
        if (items[i].text == "Settings")
        {
            // lisätään 9.3: vaihdetaan Settings-sceneen (fade + viive coroutinella)
            StartCoroutine(ChangeToMyScene("Settings")); // lisätään 9.3:
        }
        else if (items[i].text == "Pikkupelit")
        {
            // lisätään 9.3: vaihdetaan Pikkupelit-sceneen (fade + viive coroutinella)
            StartCoroutine(ChangeToMyScene("Pikkupelit")); // lisätään 9.3:
        }
        else if (items[i].text == "Quit Game")
        {
            // lisätään 9.3: Quit Game toimii Editorissa ja buildissä eri tavalla.
#if UNITY_EDITOR
            // lisätään 9.3: Editorissa pysäytetään Play Mode.
            UnityEditor.EditorApplication.isPlaying = false; // lisätään 9.3:
#else
            // lisätään 9.3: Buildissä suljetaan sovellus.
            Application.Quit(); // lisätään 9.3:
#endif
        }
    }

    // lisätään 9.3:
    // Coroutine, joka vaihtaa scenen tumennuksen (fade) kanssa.
    // 1) Käynnistetään fade
    // 2) Odotetaan hetki (tässä 1 sekunti)
    // 3) Ladataan uusi scene
    private IEnumerator ChangeToMyScene(string sceneName) // lisätään 9.3:
    {
        // lisätään 9.3: käynnistetään tumennus ennen scenen vaihtoa.
        fade.FadeIn(); // lisätään 9.3:

        // lisätään 9.3: sekunnin viive ennen scenen vaihtoa.
        yield return new WaitForSeconds(1); // lisätään 9.3:

        // lisätään 9.3: vaihdetaan sceneen sceneName-nimen perusteella.
        SceneManager.LoadScene(sceneName); // lisätään 9.3:
    }
}