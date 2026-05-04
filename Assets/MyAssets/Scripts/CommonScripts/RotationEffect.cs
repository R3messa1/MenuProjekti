using UnityEngine;

public class RotationEffect : MonoBehaviour
{

    public float angle = 10f; // maksimi kallistumis aste
    public float speed = 2f; // animaation nopeus
    void Update()
    {
    //Tässä käyetään sin-käyrää, jotta saadaan tiltin arvoksi jotain väliltä
    //-10f ja 10f, jos angle = 10f
    //Siniaallon käytöstä kuva
    //Aaltoileva liike

    // https://www.electronics-tutorials.ws/wp-content/uploads/2024/10/sine-wave.jpg

    float tilt = Mathf.Sin(Time.time * speed) * angle;
    //Tämä kääntää kohdetta z-akselin ympäri tiltin verran
    transform.localRotation = Quaternion.Euler(0, 0, tilt);
    }

/*Mathf.Sin() antaa meille aaltoilevan arvon (sinikäyrä), joka muuttuu ajan mukana.

Time.time kasvaa koko ajan → siksi arvo elää koko ajan.

Kun kerrotaan Time.time * speed, säädetään kuinka nopeasti aalto etenee.

Kun lopuksi kerrotaan tulos * angle, säädetään kuinka iso liike on (maksimikallistus).

Lopputulos tilt heiluu välillä -angle … +angle (esim. -10° … +10°).

Sitten käännetään objektia z-akselin ympäri tuon verran joka framella.

Yhden lauseen versio:

“Sin tekee ajasta pehmeästi edestakaisin vaihtelevan arvon, 
jolla kallistetaan objektia välillä -angle ja +angle; speed määrittää rytmin ja angle liikkeen koon.”
*/
}
