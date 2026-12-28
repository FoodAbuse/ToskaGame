using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Utility.GameEvents;

public class WeaponRetrieverSlot : MonoBehaviour, IReceiver
{
    //[TODO] consider changing this from an ItemGridspaceInteractable to something new that doesnt rely on a Gridspace connection
    // since it can hold an item regardless of grid size
    public int slotNumber;
    private WeaponData heldItem;
    private CharacterSheetGremlin owningCharacterSheet;
    public Image weaponSlotImage;

    private GameEventListener _CharacterUIUpdateListener;

    public void Start()
    {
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
}
