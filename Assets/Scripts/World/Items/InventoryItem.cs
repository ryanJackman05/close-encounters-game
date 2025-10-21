using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventoryItem// data container for item held in inventory
{
    public Item item;
    public int amount, maxAmount;
    public InventoryItem(PickupItem pickup)
    { // todo change inventory item to be independent from item, and get its data from a lookup table of items
        item = pickup.item;
        amount = pickup.amount;
        maxAmount = pickup.item.maxAmount;
    }

    public InventoryItem()
    {
        
    }

    public int AddAmount(int added)// Add amount of items to current item slot from newly collected item, return difference
    {
        if (!item.stackable) return -1;
        amount += added;
        int extra = 0;
        if (amount > maxAmount)
        {
            extra = amount - maxAmount;
            amount = maxAmount; // bring amount down to max
        }
        return extra;
    }
}
