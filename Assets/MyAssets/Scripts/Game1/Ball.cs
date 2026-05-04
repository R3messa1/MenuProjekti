using UnityEngine;

// Ball-skripti huolehtii pallon "lähdöstä" pelin alussa.
// Se etsii pallolta Rigidbody2D-komponentin ja antaa pallolle alkuvauhdin
// satunnaiseen (mutta ylöspäin suuntautuvaan) suuntaan.
public class Ball : MonoBehaviour
{
    // Pallon aloitusnopeus (yksikköä per sekunti).
    // Tätä voi säätää Inspectorissa: suurempi = nopeampi pallo.
    public float startSpeed = 6f;

    // Viittaus pallon Rigidbody2D:hen, jonka avulla liikutetaan palloa fysiikan kautta.
    // Rigidbody2D pitää olla lisättynä samaan GameObjectiin Unityssä.
    Rigidbody2D rb;

    // Awake ajetaan hyvin aikaisin, ennen Startia.
    // Täällä on hyvä hakea komponenttiviittaukset (GetComponent).
    void Awake()
    {
        // Haetaan tästä samasta GameObjectista Rigidbody2D-komponentti ja tallennetaan se rb-muuttujaan.
        // Jos Rigidbody2D puuttuu, rb jää nulliksi ja myöhemmin tulee virhe.
        rb = GetComponent<Rigidbody2D>();
    }

    // Start ajetaan kerran, kun peli alkaa ja kaikki Awake-metodit on ajettu.
    void Start()
    {
        // Käynnistetään pallo liikkeelle heti pelin alussa.
        Launch();
    }

    // Launch() antaa pallolle alkuvauhdin.
    // Tätä voi kutsua myös myöhemmin (esim. kun pallo osuu "death zoneen" tai kun peli alkaa uudestaan).
    public void Launch()
    {
        // Tämä rivi (kommentoituna) siirtäisi pallon aloituspaikkaan:
        // transform.position = Vector3.zero; // tai haluamasi aloituskohta
        //
        // Se on jätetty pois käytöstä, koska joskus pallon aloituspaikka halutaan määrittää scenessä käsin.

        // Nollataan nykyinen nopeus, jotta vanha liike ei jää päälle (esim. jos Launch kutsutaan uudestaan).
        rb.linearVelocity = Vector2.zero;

        // Valitaan satunnainen suunta:
        // - x-arvo on satunnainen välillä -0.7 ... 0.7 (vasen/oikea heitto)
        // - y-arvo on 1 (aina ylöspäin)
        // Tämä tarkoittaa, että pallo lähtee aina ylöspäin, mutta voi kallistua vasemmalle tai oikealle.
        Vector2 dir = new Vector2(Random.Range(-0.7f, 0.7f), 1f).normalized;

        // normalized tekee vektorista pituudeltaan 1, eli pelkkä suunta säilyy,
        // mutta se ei ole "pidempi" tai "lyhyempi" satunnaisuudesta riippuen.
        //
        // Lopuksi kerrotaan suunta startSpeedillä ja asetetaan se pallon nopeudeksi.
        rb.linearVelocity = dir * startSpeed;
    }
}