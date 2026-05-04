using UnityEngine;
using UnityEngine.EventSystems;

// Tämä skripti lisää hiiriohjauksen valikkoon.
// Se liitetään jokaiseen valikkokohtaan (esim. TextMeshPro-tekstiin tai sen parent-objektiin),
// jolla halutaan olevan "hover" (kun hiiri tulee päälle) ja "click" (kun klikataan) -toiminnallisuus.
//
// Skripti käyttää Unityn EventSystemiä ja UI-tapahtumarajapintoja:
// - IPointerEnterHandler: kutsutaan kun hiiren kursori tulee objektin päälle
// - IPointerClickHandler: kutsutaan kun objektia klikataan
public class SelectionHover : MonoBehaviour, IPointerEnterHandler,
IPointerClickHandler
{
    // Viittaus Selector-skriptiin (valikon logiikkaan).
    // Tämä asetetaan Inspectorissa: vedä se GameObject tähän, jossa Selector on kiinni.
    public Selector menu;

    // Tämä kertoo, mitä valikkokohdetta tämä UI-elementti edustaa.
    // Esim. 0 = ensimmäinen vaihtoehto, 1 = toinen, jne.
    // Asetetaan Inspectorissa jokaiselle valikkokohteelle erikseen.
    public int index;

    // Tämä metodi ajetaan automaattisesti, kun hiiren osoitin tulee tämän objektin päälle.
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Kun hiiri "hoveroi" valikkokohteen päällä,
        // kerrotaan Selectorille, että tämä kohta pitää korostaa valituksi.
        menu.SetIndex(index);
    }

    // Tämä metodi ajetaan automaattisesti, kun tätä objektia klikataan hiirellä.
    public void OnPointerClick(PointerEventData eventData)
    {
        // Kun valikkokohtaa klikataan,
        // aktivoidaan sama toiminto kuin Enterillä (eli suoritetaan valinta).
        menu.ActivateItem(index);
    }
}