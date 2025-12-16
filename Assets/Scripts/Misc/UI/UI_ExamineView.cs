using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ExamineView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text; // buttons
    // Start is called before the first frame update
    public void Open(Item item)
    {
        text.text = item.description;
        EventSystem.current.SetSelectedGameObject(text.gameObject);
    }

    public void SetText(string displayText)
    {
        text.text = displayText;
    }

    public void ClearText()
    {
        text.text = "";
    }
}
