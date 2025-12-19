using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Item", menuName = "Items/New Item")]
public class Item : ScriptableObject
{
    public new string name; // id of item, used to compare with inventory before picking up
    public string type;
    public string description;
    public bool stackable; // bool for whether an item's displayed counter depends on amount
    public int maxAmount;
    public Sprite iconSprite;
    public Mesh model;
    public GameObject modelPrefab; // an alternate model parameter for use with multi-piece models
    public Material material;
    
    
    public enum UseCase // will be used to label and list the available options when selecting an Item in Inventory, and check whether Item is usable, equipable, etc
    {
        Use,
        Equip,
        Unequip,
        Drop,
        Examine,
        Combine,
        Split
    }
    public UseCase[] useCases;
    
    
    public bool HasUseCase(UseCase useCase)
    {
        foreach (UseCase _useCase in useCases)
        {
            if (useCase == _useCase) return true;
        }
        return false;
    }
}
