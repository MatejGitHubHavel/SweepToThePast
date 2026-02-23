using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject initialSelected;
    public bool mouseOver;
    public GameObject lastSelected;

    private void Start()
    {
        SetupInitialSelection();
        AddDeselectOnMouseOverToButtons();
    }

    private void OnEnable()
    {
        SetupInitialSelection();
        AddDeselectOnMouseOverToButtons();
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == null && !mouseOver)
        {
            RestoreLastSelected();
        }
        else
        {
            UpdateLastSelected();
        }
    }

    private void SetupInitialSelection()
    {
        if (initialSelected != null && initialSelected.activeSelf && IsButtonInteractable(initialSelected))
        {
            EventSystem.current.SetSelectedGameObject(initialSelected);
            lastSelected = initialSelected;
        }
    }

    private void UpdateLastSelected()
    {
        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;

        if (currentSelected != lastSelected && IsButtonInteractable(currentSelected))
        {
            lastSelected = currentSelected;
        }
    }

    private void RestoreLastSelected()
    {
        if (lastSelected != null && lastSelected.activeSelf && IsButtonInteractable(lastSelected))
        {
            EventSystem.current.SetSelectedGameObject(lastSelected);
        }
    }

    private void AddDeselectOnMouseOverToButtons()
    {
        Selectable[] buttons = GetComponentsInChildren<Selectable>(true);

        foreach (Selectable button in buttons)
        {
            AddDeselectOnMouseOverScript(button.gameObject);
        }
    }

    private void AddDeselectOnMouseOverScript(GameObject obj)
    {
        if (obj != null)
        {
            if (!obj.TryGetComponent<DeselectOnMouseOver>(out _))
            {
                obj.AddComponent<DeselectOnMouseOver>();
                obj.GetComponent<DeselectOnMouseOver>().menuController = this;
            }
        }
    }

    private bool IsButtonInteractable(GameObject obj)
    {
        return obj != null && obj.GetComponent<Selectable>() != null && obj.GetComponent<Selectable>().interactable;
    }
}
