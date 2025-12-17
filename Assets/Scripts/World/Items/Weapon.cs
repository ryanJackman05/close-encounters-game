using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon Item", menuName = "Items/New Weapon")]
public class Weapon : Item
{
    public Item ammo;
    public int damage, clipSize;
    public float fireSpeed, reloadSpeed;
}
