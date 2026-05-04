using UnityEngine;
using TMPro;

// lisätään 9.3:
using System.Collections;                 // lisätään 9.3: tarvitaan Coroutinea (IEnumerator + StartCoroutine)
using UnityEngine.SceneManagement;        // lisätään 9.3: tarvitaan SceneManager.LoadScene

// Tämä skripti hoitaa "valitsimen" (selector) valikkoteksteille.
// Ideana: valikossa on lista tekstejä (items), joista yksi on aina valittuna.
// Nuolinäppäimillä liikutaan ylös/alas ja Enter/Välilyönti aktivoi valinnan.
//
// MUUTETAAN PAUSE SELECTORIKSI:
// - Luokan nimi vaihdetaan Selector -> PauseSelector
// - ActivateItem-metodin valinnat vaihdetaan: Main Menu / Resume / Quit Game
// - Resume-toiminnallisuus jatkossa tehdään oikeasti (Pause/Resume), nyt lisätään se ohjeen mukaan
// - Lisätään QuitGame()-coroutine (fade + odotus + quit)
// - Lisätään ESC-pause logiikka + pauseMenu-panelin näyttö/piilotus + Time.timeScale (Lisätään 27.4)
public class PauseSelector : MonoBehaviour // MUUTETAAN: Selector -> PauseSelector
{
    // Lisätään 27.4:
    // Viittaus PauseMenu-paneliin (UI Panel), joka näytetään kun peli pausataan.
    // Vedä Inspectorissa tähän se PauseMenu GameObject (Panel).
    public GameObject pauseMenu; // Lisätään 27.4:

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

    // Lisätään 27.4:
    // Tieto siitä, onko peli tällä hetkellä pausella.
    // Kun isPaused == true, näytetään pauseMenu ja pysäytetään peli (Time.timeScale = 0).
    bool isPaused = false; // Lisätään 27.4: Onko pausetettu

    // Start ajetaan kerran, kun peli/scene alkaa ja tämä komponentti aktivoituu.
    void Start()
    {
        // Lisätään 27.4:
        // PauseMenu ei näy pelin alussa.
        pauseMenu.SetActive(false); // Lisätään 27.4:

        // Lisätään 27.4:
        // Varmistetaan, että peli on käynnissä (ei jää vahingossa pauselle).
        Time.timeScale = 1f; // Lisätään 27.4:

        // Päivitetään värit heti alkuun, jotta oikea kohta näkyy korostettuna.
        UpdateColors();
    }

    // Update ajetaan jokaisella framella (useita kertoja sekunnissa).
    // Tässä kuunnellaan näppäimistön painalluksia ja reagoidaan niihin.
    void Update()
    {
        // Lisätään 27.4:
        // ESC avaa/sulkee pausen.
        // - jos pausella → ResumeGame()
        // - jos ei pausella → PauseGame()
        if (Input.GetKeyDown(KeyCode.Escape)) // Lisätään 27.4:
        {
            if (isPaused) ResumeGame(); // Lisätään 27.4:
            else PauseGame();           // Lisätään 27.4:
        }

        // Lisätään 27.4:
        // Älä anna navigointia jos ei olla pausessa.
        // Tämä estää nuolinäppäimillä valikon liikkumisen silloin kun peli on käynnissä.
        if (!isPaused) return; // Lisätään 27.4:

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

        // MUUTETAAN PAUSE SELECTORIKSI:
        // Vaihdetaan valikkotekstit ja toiminnot pause-menua vastaaviksi.
        // HUOM: Tekstien pitää olla täsmälleen: "Main Menu", "Resume", "Quit Game".
        if (items[i].text == "Main Menu")
        {
            // Lisätään 27.4:
            // Varmistetaan että peli jatkuu ennen scenen vaihtoa (muuten uusi scene voisi jäädä pauselle).
            Time.timeScale = 1f; // Lisätään 27.4:

            // Scenenvaihto takaisin päävalikkoon (fade + viive coroutinella).
            StartCoroutine(ChangeToMyScene("MainMenu"));
        }

        // Lisätään 27.4:
        // Resume-toiminnallisuus: suljetaan pause ja jatketaan peliä.
        if (items[i].text == "Resume")
        {
            ResumeGame(); // Lisätään 27.4:
        }
        else if (items[i].text == "Quit Game")
        {
            // Lisätään 27.4:
            // Varmistetaan että peli jatkuu ennen quit-toimintoa (muuten odotukset voivat käyttäytyä oudosti).
            Time.timeScale = 1f; // Lisätään 27.4:

            // Quit Game tehdään coroutinella (fade + viive) kuten ohjeissa.
            StartCoroutine(QuitGame());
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

    // MUUTETAAN PAUSE SELECTORIKSI:
    // Lisätään QuitGame()-coroutine, jotta Quit Game -valinta toimii samalla tavalla kuin ohjeessa:
    // - tummentaa ruudun
    // - odottaa hetken
    // - sulkee pelin (Editorissa pysäyttää Play moden)
    private IEnumerator QuitGame() // MUUTETAAN: lisätään uusi coroutine Quit Gamea varten
    {
        // Käynnistetään tumennus ennen lopetusta.
        fade.FadeIn();

        // Odotetaan hetki, jotta tumennus ehtii näkyä.
        yield return new WaitForSeconds(1);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Lisätään 27.4:
    // PauseGame avaa pause-menun ja pysäyttää pelin.
    void PauseGame() // Lisätään 27.4:
    {
        // Merkitään tila pauselle.
        isPaused = true; // Lisätään 27.4:

        // Palautetaan valikko aina ensimmäiseen vaihtoehtoon, kun pause avataan.
        index = 0; // Lisätään 27.4:

        // Näytetään pauseMenu-paneli.
        pauseMenu.SetActive(true); // Lisätään 27.4:

        // Päivitetään korostusvärit, jotta ensimmäinen valinta näkyy oikein.
        UpdateColors(); // Lisätään 27.4:

        // Pysäytetään peli: fysiikka ja Update-logiikat hidastuvat/pysähtyvät (deltaTime ~ 0).
        Time.timeScale = 0f; // Lisätään 27.4: 🔴 PELI PAUSEEN
    }

    // Lisätään 27.4:
    // ResumeGame sulkee pause-menun ja jatkaa peliä.
    void ResumeGame() // Lisätään 27.4:
    {
        // Poistetaan pause-tila.
        isPaused = false; // Lisätään 27.4:

        // Piilotetaan pauseMenu-paneli.
        pauseMenu.SetActive(false); // Lisätään 27.4:

        // Jatketaan peliä normaalinopeudella.
        Time.timeScale = 1f; // Lisätään 27.4: 🟢 PELI JATKUU
    }
}