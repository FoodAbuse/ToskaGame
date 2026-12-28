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
    
    public Vector3 HoldPositionOffset => holdPositionOffset;        // properties so this can still meet its contract/interface
    public Vector3 HoldRotationOffset => holdRotationOffset;
    public Vector3 HoldScaleOffset => holdScaleOffset;
    public Vector3 holdPositionOffset = Vector3.zero;
    public Vector3 holdRotationOffset = Vector3.zero;
    public Vector3 holdScaleOffset = Vector3.one;
}
