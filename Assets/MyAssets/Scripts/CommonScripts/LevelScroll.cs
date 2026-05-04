using UnityEngine;

// Lisätään 20.4:
using System.Collections;              // Lisätään 20.4: tarvitaan Coroutinea (IEnumerator + StartCoroutine)
using UnityEngine.SceneManagement;     // Lisätään 20.4: tarvitaan SceneManager.LoadScene

// LevelScroll huolehtii "tasojen selaamisesta" / esittelystä valikossa.
// Ajatus: sinulla on useita GameObjecteja (levels), joista yksi näkyy keskellä.
// Muut tasot ovat piilossa (SetActive(false)) ja/tai siirretty sivuun.
// Tässä vaiheessa skripti tekee ALUSTUKSEN (Start):
// - määrittää kolme "paikkaa" (vasen, keskellä, oikea)
// - näyttää ensimmäisen tason keskellä
// - piilottaa loput tasot ja siirtää ne sivuun
public class LevelScroll : MonoBehaviour
{
    // Lista tasoista / level-korteista (GameObjecteja), joita selataan.
    // Asetetaan Inspectorissa: vedä tähän level-objektit (esim. Level1, Level2, Level3...).
    public GameObject[] levels;

    // Kuinka kauas vasemmalle/oikealle tasot asetetaan "sivuun".
    // Tätä voi ajatella etäisyytenä keskeltä:
    // - oikeaPos = (+levelWidth, 0, 0)
    // - vasenPos = (-levelWidth, 0, 0)
    public float levelWidth = 10f; // kuinka paljon tasot voivat liikkua

    // currentIndex kertoo, mikä taso on tällä hetkellä valittuna/näkyvissä.
    // Tässä skriptin alussa se on 0 eli ensimmäinen taso.
    private int currentIndex = 0;

    // Kolme valmista sijaintia (Vector3) tasoille:
    // - centerPos: missä näkyvä taso on
    // - leftPos: mihin piilotetut/edelliset voidaan siirtää (vasen)
    // - rightPos: mihin seuraavat voidaan siirtää (oikea)
    // Nämä ovat "koordinaatit ja positions" Unityn maailmassa (world space).
    private Vector3 centerPos;
    private Vector3 rightPos;
    private Vector3 leftPos;

    // Lisätään 20.4:
    // Viittaus FadeControlleriin (fade_object), jotta voidaan tummentaa ruutu ennen scenen vaihtoa.
    // Vedä Inspectorissa tähän se GameObject/komponentti, jossa FadeController on.
    public FadeController fade; // Lisätään 20.4: fade_object tähän

    // Start ajetaan kerran, kun scene käynnistyy ja tämä komponentti aktivoituu.
    // Tässä tehdään alkuasetukset tasojen paikoille ja näkyvyydelle.
    void Start()
    {
        // Määritetään sivupaikat:
        // Oikea paikka on levelWidth verran oikealle x-akselilla.
        rightPos = new Vector3(levelWidth, 0, 0);

        // Vasen paikka on levelWidth verran vasemmalle x-akselilla.
        leftPos = new Vector3(-levelWidth, 0, 0);

        // Keskipaikka (näkyvä taso):
        // Tässä se on x=0, y=-2, z=0.
        // y=-2 tarkoittaa, että taso on hieman alempana ruudulla.
        // (Arvoa voi säätää riippuen UI/objektien sijainnista.)
        centerPos = new Vector3(0, -2, 0);

        // Alustetaan kaikki tasot:
        // - ensimmäinen taso (index 0) laitetaan näkyviin ja keskelle
        // - kaikki muut tasot piilotetaan ja siirretään vasemmalle sivuun
        for (int i = 0; i < levels.Length; i++)
        {
            // Tarkistetaan, onko tämä ensimmäinen taso.
            // HUOM: Tässä käytetään suoraan i==0, vaikka currentIndex on olemassa.
            // Tämä tarkoittaa, että alussa AINA näytetään levels[0].
            // (Jos haluttaisiin näyttää currentIndex, ehtona voisi olla i == currentIndex.)
            if (i == 0)
            {
                // Siirretään ensimmäinen taso keskelle.
                levels[i].transform.position = centerPos;

                // Varmistetaan, että se on aktiivinen (näkyy ja toimii).
                levels[i].SetActive(true);
            }
            else
            {
                // Muut tasot:
                // Siirretään vasemmalle sivuun (pois näkyvistä).
                levels[i].transform.position = leftPos;

                // Piilotetaan (deaktivoidaan), jotta ne eivät näy / eivät vie klikkauspintaa.
                levels[i].SetActive(false);
            }
        }
    }

    // Lisätään 20.4:
    // Update ajetaan joka framella. Tässä lisätään Enter-näppäimen käsittely,
    // jotta Pikkupelit-menusta voidaan avata Game1 (tai myöhemmin muita pelejä).
    void Update() // Lisätään 20.4:
    {
        // Lisätään 20.4:
        // Kun painetaan Enteriä, tarkistetaan mikä "taso" on valittuna currentIndex-muuttujan avulla.
        // Tässä ohjeessa: jos currentIndex == 0, avataan Game1.
        if (Input.GetKeyDown(KeyCode.Return)) // Lisätään 20.4:
        {
            // Lisätään 20.4: tulostetaan valittu indeksi, jotta voidaan debugata mikä taso on valittuna.
            Debug.Log(currentIndex); // Lisätään 20.4:

            // Lisätään 20.4:
            // Jos ensimmäinen taso/kuva on valittuna, vaihdetaan Game1-sceneen.
            // HUOM: "Game1" pitää olla scenen nimi ja sen pitää olla lisättynä Scene Listiin (Build Profiles).
            if (currentIndex == 0) // Lisätään 20.4:
            {
                // Lisätään 20.4: käynnistetään coroutine, joka tekee faden + odottaa + vaihtaa sceneen.
                StartCoroutine(ChangeScene("Game1")); // Lisätään 20.4:
            }
        }
    }

    // Lisätään 20.4:
    // Coroutine jolla siirrytään tasolle (sceneen) faden kautta.
    // 1) FadeIn() tummentaa ruudun
    // 2) Odotetaan 1 sekunti, että tumennus ehtii näkyä
    // 3) SceneManager.LoadScene(levelName) lataa uuden scenen
    private IEnumerator ChangeScene(string levelName) // Lisätään 20.4:
    {
        // Lisätään 20.4: käynnistetään tumennus ennen scenen vaihtoa.
        fade.FadeIn(); // Lisätään 20.4:

        // Lisätään 20.4: odotetaan 1 sekunti ennen scenen vaihtoa.
        yield return new WaitForSeconds(1); // Lisätään 20.4:

        // Lisätään 20.4: vaihdetaan sceneen levelName-nimen perusteella.
        SceneManager.LoadScene(levelName); // Lisätään 20.4:
    }
}