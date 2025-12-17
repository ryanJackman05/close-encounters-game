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
        rectTransform.anchoredPosition = Vector2.down * ((20 * index) + 10);
        button.onClick.RemoveAllListeners();
        switch (useCase)
        {
            case Item.UseCase.Use:
                button.onClick.AddListener(UseOption);
                break;
            case Item.UseCase.Equip:
                button.onClick.AddListener(EquipOption);
                break;
            case Item.UseCase.Unequip:
                button.onClick.AddListener(UnequipOption);
                break;
            case Item.UseCase.Drop:
                button.onClick.AddListener(DropOption);
                break;
            case Item.UseCase.Examine:
                button.onClick.AddListener(ExamineOption);
                break;
            default: return; // if no valid useCase, don't update the button
        }
        
        displayText.text = useCase.ToString();
    }

    void UseOption()
    {
        GameManager.player.inventory.UseOption();
    }

    void EquipOption()
    {
        GameManager.player.inventory.EquipOption();
    }
    
    void UnequipOption()
    {
        GameManager.player.inventory.UnequipOption();
    }

    void ExamineOption()
    {
        GameManager.player.inventory.ExamineOption();
    }

    void DropOption()
    {
        GameManager.player.inventory.DropOption();
    }
}
