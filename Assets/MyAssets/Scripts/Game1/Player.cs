using UnityEngine;

// Player-skripti liikuttaa pelaajan ohjaamaa "lauttaa" vaakasuunnassa.
// Skripti luetaan joka framella (Update), ja se tarkistaa pelaajan syötteen (A/D tai nuolinäppäimet).
// Tämän perusteella se muuttaa lautan x-koordinaattia.
public class Player : MonoBehaviour
{
    // Kuinka nopeasti lautta liikkuu (yksikköä per sekunti).
    // Isompi arvo = nopeampi liike, pienempi arvo = hitaampi liike.
    public float speed = 6f; // Kuinka nopeasti lautan halutaan liikkuvan

    // Update ajetaan kerran per frame (eli hyvin usein).
    // Tässä luetaan pelaajan näppäinsyöte ja liikutetaan lauttaa.
    void Update()
    {
        // Input.GetAxisRaw("Horizontal") palauttaa arvon:
        // -1  kun painetaan vasemmalle (A tai vasen nuoli)
        //  0  kun ei paineta mitään
        //  1  kun painetaan oikealle (D tai oikea nuoli)
        // "Raw" tarkoittaa, että arvo vaihtuu suoraan -1/0/1 (ei pehmennettyä kiihtyvyyttä).
        float input = Input.GetAxisRaw("Horizontal"); // Laskee kuinka paljon A/D tai nuolinäppäimiä painettu

        // transform.position on tämän GameObjectin (lautan) sijainti maailmassa (world space).
        // Otetaan nykyinen sijainti talteen muuttujaan, jotta sitä on helppo muokata.
        Vector3 pos = transform.position; // Kysytään pelaajan nykyinen sijainti

        // Muutetaan vain x-koordinaattia (vaakasuunnassa).
        // input * speed kertoo liikkeen määrän (suunta + nopeus).
        // Time.deltaTime varmistaa, että liike on sama riippumatta FPS:stä:
        // - jos FPS on korkea, Update kutsutaan useammin mutta deltaTime on pienempi
        // - jos FPS on matala, Update kutsutaan harvemmin mutta deltaTime on suurempi
        pos.x += input * speed * Time.deltaTime; // Lisätään sijaintiin paljonko painettiin oikealle tai vasemmalle

        // Asetetaan muokattu sijainti takaisin GameObjectille.
        // Tämä siirtää lautan uuteen kohtaan.
        transform.position = pos; // Vaihdetaan tämä lautan uudeksi positioksi
    }
}