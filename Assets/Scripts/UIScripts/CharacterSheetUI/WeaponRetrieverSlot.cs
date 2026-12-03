using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponRetrieverSlot : MonoBehaviour, IReceiver
{
    //[TODO] consider changing this from an ItemGridspaceInteractable to something new that doesnt rely on a Gridspace connection
    // since it can hold an item regardless of grid size
    private InventoryItem heldItem;
    private CharacterSheetGremlin owningCharacterSheet;
    public bool Receive(InventoryItem item, ItemGridSpaceInteractable origin)
    {
        if(item.itemData.GetType() == typeof(WeaponData))
        {
            // here is where we add the item data
            if (CharacterSheetData.PlayerData.equippedWeapon == null)
            {
                CharacterSheetData.PlayerData.equippedWeapon = item.itemData as WeaponData;
            }
            else
            {
                // here is where we handle swapping the item back
                //[TODO} handle weapons swapping out of slots and attempting to take previous inventory space of items
            }
            
        }
        return false;
    }

    public void ConnectReferences(CharacterSheetGremlin owner)
    {
        owningCharacterSheet = owner;
    }
}
