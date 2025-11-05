using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UI_ItemOption : MonoBehaviour
{
    [SerializeField] RectTransform rectTransform;
    public Button button; // button with function
    public TextMeshProUGUI displayText; // display text
    // Start is called before the first frame update
    public void SetOption(Item.UseCase useCase, int index) // index = index/position in list of uses
    {
        rectTransform.anchoredPosition = Vector2.down * (20 * index - 10);
        button.onClick.RemoveAllListeners();
        UnityAction action = () => {};
        switch (useCase)
        {
            case Item.UseCase.Use:
                action += UseOption;
                break;
            case Item.UseCase.Equip:
                action += EquipOption;
                break;
            case Item.UseCase.Drop:
                action += DropOption;
                break;
            case Item.UseCase.Examine:
                action += ExamineOption;
                break;
            default: return;
        }
       
        action += ExamineOption;
        button.onClick.AddListener(action);
        
        displayText.text = useCase.ToString();
    }

    public void UseOption()
    {
        
    }

    public void EquipOption()
    {
        
    }

    public void DropOption()
    {
        
    }

    public void ExamineOption()
    {
        
    }
}
