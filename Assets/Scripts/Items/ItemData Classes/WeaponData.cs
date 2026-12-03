using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Weapon Data")]    
public class WeaponData : ItemData, ItemData.IHoldable
{
    //[TODO] weapon damage characteristics saved here
    public AttackCharacteristic weapondamage;
    
    public GameObject weaponHeldPrefab;
    
    public ItemData ItemData => this;
    public GameObject HoldablePrefab => weaponHeldPrefab;
    
    public Vector3 HoldPositionOffset = Vector3.zero;
    public Vector3 HoldRotationOffset = Vector3.zero;
    public Vector3 HoldScaleOffset = Vector3.one;
}
