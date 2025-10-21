using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    //public Dictionary<string, int>
    //public List<InventoryItem> items = new List<InventoryItem>();
    public InventoryItem[] items;
    // Start is called before the first frame update
    void Start()
    {
        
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
                return true;
            }
            if (items[i].item.name != pickup.item.name || !items[i].item.stackable) continue; // continue to next slot
            int returnAmount = items[i].AddAmount(pickup.amount);
            switch (returnAmount)
            {
                case 0:
                    return true;
                case -1:
                    return false;
            }

            if (returnAmount > 0)
            {
                /*Put back on floor*/;
            }
            return true;
        }
        return false;
    }
}
