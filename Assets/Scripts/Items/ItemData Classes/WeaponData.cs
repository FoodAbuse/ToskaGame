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
    
    
    
    public bool overridePrefabTransforms = true;
    public GameObject HoldablePrefab => weaponHeldPrefab;
    
    public Vector3 HoldPositionOffset
    {
        get
        {
            if(overridePrefabTransforms)
                return holdPositionOffset;
            else
            {
                return HoldablePrefab.transform.position;
            }
            // properties so this can still meet its contract/interface
        }
    }
    
    public Vector3 HoldRotationOffset
    {
        get
        {
            if (overridePrefabTransforms)
            {

                return holdRotationOffset;
            }
            else
            {
                return HoldablePrefab.transform.localRotation.eulerAngles;
            }
        }
    }

    public Vector3 HoldScaleOffset
    {
        get
        {
            if (overridePrefabTransforms)
                return holdScaleOffset;
            else
            {
                return HoldablePrefab.transform.localScale;
            }
        }
    }

    public Vector3 holdPositionOffset = Vector3.zero;
    public Vector3 holdRotationOffset = Vector3.zero;
    public Vector3 holdScaleOffset = Vector3.one;
}
