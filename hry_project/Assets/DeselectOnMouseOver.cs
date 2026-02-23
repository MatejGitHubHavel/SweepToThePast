using UnityEngine;
using UnityEngine.EventSystems;

public class DeselectOnMouseOver : MonoBehaviour, IPointerEnterHandler
{
    public MenuController menuController;
    public void OnPointerEnter(PointerEventData eventData)
    {
        EventSystem.current.SetSelectedGameObject(this.gameObject);
    }
}