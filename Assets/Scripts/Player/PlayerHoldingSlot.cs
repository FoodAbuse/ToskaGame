using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerHoldingSlot : MonoBehaviour, IModelPosition
{
    // this class is used to handle positions on the characters rig where toska can hold stuff
    public IModelPosition.ModelPositions holdingPosition;    
    public Vector3 ModelPlacePosition { get{ return transform.position; } }
    public IModelPosition.ModelPositions PositionSlot
    {
        get { return holdingPosition; }
    }

    private ItemData.IHoldable _heldItem;

    public ItemData.IHoldable HeldItem
    {
        get { return _heldItem; }
        set { _heldItem = value; }
    }

    private GameObject HeldGameObject;

    public Vector3 OffsetPosition => _heldItem.HoldPositionOffset;
    public Vector3 OffsetRotation => _heldItem.HoldRotationOffset;
    public Vector3 OffsetScale => _heldItem.HoldScaleOffset;
    


    void Start()
    {
        CharacterSheetData.PlayerData.ModelPositions.Add(this);       
    }

    // Update is called once per frame

    public void CheckItemModel(ItemData.IHoldable item)
    {
        if(HeldItem != item)
        {
            Destroy(HeldGameObject);
            _heldItem = item;
            GameObject newObj = Instantiate(_heldItem.HoldablePrefab, transform);
            newObj.transform.localPosition = OffsetPosition;
            newObj.transform.localRotation = Quaternion.Euler(OffsetRotation);
            newObj.transform.localScale = OffsetScale;
            HeldGameObject = newObj;
        }
    }
    public void OnDisable()
    {
        CharacterSheetData.PlayerData.ModelPositions.Remove(this);
    }

    
}

public interface IModelPosition
{
    public enum ModelPositions
    {
        LeftHand,
        RightHand,
        Face
    }

    public ItemData.IHoldable HeldItem { get; }

    public ModelPositions PositionSlot { get; }
    //Vector3 PlacePosition { get; }
    Vector3 OffsetPosition { get; }
    Vector3 OffsetRotation { get; }
    Vector3 OffsetScale { get; }

    public void CheckItemModel(ItemData.IHoldable item)
    {
        
    }

}
