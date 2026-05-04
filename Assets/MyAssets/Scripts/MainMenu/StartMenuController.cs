using UnityEngine;  // Tarvitaan MonoBehaviourille ja Unityn perustoiminnoille

// Tämä skripti hoitaa menuscenen käynnistyslogiikan.
// Ideana: kun scene alkaa, fade_object feidataan pois (menu paljastuu).
public class StartMenuController : MonoBehaviour
{
    // Viittaus FadeController-skriptiin (eli fade_objectiin liitettyyn skriptiin).
    // Tämä asetetaan Inspectorissa: vedä fade_object tähän kenttään.
    public FadeController fade; // tähän fade_object

    // Start ajetaan kerran, kun scene on käynnistynyt (Awakejen jälkeen).
    void Start()
    {
        // Käynnistetään fade-out: feidataan alpha kohti 0 (läpinäkyvä),
        // jolloin peittävä musta/kuva häviää ja menu näkyy.
        // HUOM: jos fade-kenttää ei ole asetettu Inspectorissa, tästä tulee NullReferenceException.
        fade.FadeOut();
    }
}
