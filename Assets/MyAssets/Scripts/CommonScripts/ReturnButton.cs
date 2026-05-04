using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// ReturnButton hoitaa "paluunapin" klikkauksen UI:ssa.
// Tämä skripti liitetään UI-elementtiin (yleensä Image, jossa on nappikuva).
// Kun käyttäjä klikkaa nappia, vaihdetaan takaisin MainMenu-sceneen.
public class ReturnButton : MonoBehaviour, IPointerClickHandler
{
    // Unity kutsuu tätä metodia automaattisesti, kun käyttäjä klikkaa tätä UI-elementtiä.
    // IPointerClickHandler toimii vain, jos scenessä on EventSystem
    // ja Canvasissa on Graphic Raycaster (yleensä tulee automaattisesti UI:n mukana).
    public void OnPointerClick(PointerEventData eventData)
    {
        // Debug-tuloste Consoleen: varmistetaan, että klikkaus rekisteröityy.
        Debug.Log("Klikkaus toimii");

        // Ladataan MainMenu-scene.
        // HUOM: MainMenu-scenen täytyy olla lisätty Build Profiles / Scene List -listaan,
        // ja nimen pitää täsmätä täsmälleen ("MainMenu").
        SceneManager.LoadScene("MainMenu");
    }
}