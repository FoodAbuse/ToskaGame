using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Utility;
using Utility.GameEvents;

public class WeaponRetrieverSlot : InteractableComponent, IReceiver 
{
    //[TODO] consider changing this from an ItemGridspaceInteractable to something new that doesnt rely on a Gridspace connection
    // since it can hold an item regardless of grid size
    public int slotNumber;
    private WeaponData heldItem;
    private CharacterSheetGremlin owningCharacterSheet;
    public Image weaponSlotImage;

    private GameEventListener _CharacterUIUpdateListener;
    private RectTransform _rect;

    public override void Interact()
    {
        var mouserItem = new GameObject();
        var mouser = mouserItem.AddComponent<MouseFollower>();
            
            
        //mouser.interactRange = InteractRange; changed Mousers to refer to UIInteractors interact range
        InventoryItem newDraggedItem = new InventoryItem(heldItem,Input.mousePosition,_rect.sizeDelta );
        mouser.movingItem = newDraggedItem;
        mouser.CreateSpriteChild(newDraggedItem);
        mouser.CreateItemChild(newDraggedItem.itemData);
        mouser.itemOrigin = null;

        
        newDraggedItem.SetPivot(ItemData.CalculateOriginPoint(heldItem.GridPositions.ToArray())); // this might get funky as this would be a 1x1 grid technically
        //then we gotta clear the slot
        // maybe here we can figure out what slot of the items pattern this corresponds to
        ClearItem();
    }


    public void Start()
    {
        _rect = GetComponent<RectTransform>();
        _CharacterUIUpdateListener =  gameObject.AddComponent<GameEventListener>();
        _CharacterUIUpdateListener.Event = CharacterSheetData.UpdateCharacterUI;
        _CharacterUIUpdateListener.Response.AddListener(UpdateUI);
        _CharacterUIUpdateListener.RegisterToEvent();     
        UpdateUI();
    }
    public bool Receive(InventoryItem item, ItemGridSpaceInteractable origin)
    {
        Debug.Log(" A Weapon Retriever slot recieved an item");
        if(item.itemData.GetType() == typeof(WeaponData))
        {
            // here is where we add the item data
            WeaponData swappedOutWeapon = 
                CharacterSheetData.PlayerData.AddWeaponData(item.itemData as WeaponData,slotNumber);
            return true;
        }
        return false;
    }

    public void ConnectReferences(CharacterSheetGremlin owner)
    {
        owningCharacterSheet = owner;
    }
    //TODO write a Method that Updates a Sprite held by this to match the Sprite of the weapon data
    public void UpdateUI()
    {
        heldItem = CharacterSheetData.PlayerData.HeldWeapons[slotNumber];
        if (heldItem != null)
        {
            weaponSlotImage.sprite = heldItem.Sprite;
            weaponSlotImage.color = Color.white;
        }
        else
        {
            weaponSlotImage.color = Color.clear;
        }
    }

    public void ClearItem()
    {
        CharacterSheetData.PlayerData.HeldWeapons[slotNumber] = null;
        heldItem = null;
        CharacterSheetData.PlayerData.UpdateEquipment();
        //UpdateUI();
    }
}
