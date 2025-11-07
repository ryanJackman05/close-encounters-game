using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_ItemSlot : MonoBehaviour
{
    public Image itemImage; // image component that will be used to compare to Inventory.images[i].sprite

    void Start()
    {
        itemImage = GetComponent<Image>();
    }
    public void OpenItemMenu()
    {
        GameManager.player.inventory.OpenItemOptionsPanel(itemImage);
    }

    public void CloseItemMenu()
    {
        
    }
}
