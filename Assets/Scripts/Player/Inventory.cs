using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    //public Dictionary<string, int>
    //public List<InventoryItem> items = new List<InventoryItem>();
    public InventoryItem[] items = new InventoryItem[8];
    Image[] images;

    public GameObject inventoryPanel, itemSlotPrefab;
    // Start is called before the first frame update
    void Start()
    {
        images = new Image[8];
        for (int i = 0; i < items.Length; i++)
        {
            GameObject slot = Instantiate(itemSlotPrefab, inventoryPanel.transform);
            images[i] = slot.GetComponent<Image>();
            int x = i%2==0?-22:22;
            int y = 66 - (i/2*44);
            slot.GetComponent<RectTransform>().anchoredPosition = new Vector3(x, y, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool AddItem(PickupItem pickup)
    {
        for(int i=0;i<items.Length;i++) // check all item slots
        {
            if (items[i].item == null)
            {
                items[i] = new InventoryItem(pickup);
                UpdateIcons();
                return true;
            }
            if (items[i].item.name != pickup.item.name || !items[i].item.stackable) continue; // continue to next slot
            int returnAmount = items[i].AddAmount(pickup.amount);
            if (returnAmount == -1)
            {
                return false;
            }
            if (returnAmount > 0)
            {
                /*Put back on floor*/;
            }
            // returnAmount must be 0
            UpdateIcons();
            return true;
        }
        return false;
    }

    public void UpdateIcons() // set all images to the image reference within each Item scriptableObject
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].item is var invItem && invItem != null)
            {
                images[i].sprite = invItem.iconSprite;
            }
            else
            {
                images[i].sprite = itemSlotPrefab.GetComponent<Image>().sprite;
            }
        }
    }
}
