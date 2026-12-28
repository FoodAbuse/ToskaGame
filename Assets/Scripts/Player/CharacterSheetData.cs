using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utility;

public class CharacterSheetData : ScriptableObject
{
    // this will just be a Singletopn that keeps track of what the character has equipped
    // and various other things that need to be tied to the character but dont necessarily need to be shoved onto the characters movement script
    private static CharacterSheetData _playerData;

    public static CharacterSheetData PlayerData
    {
        get
        {
            if (_playerData == null)
            {
                _playerData = ScriptableObject.CreateInstance<CharacterSheetData>();
            }
            
            return _playerData;
        }

    }
    
    private ModelPositionSet _modelPositionSet;

    public ModelPositionSet ModelPositions
    {
        get
        {
            if(_modelPositionSet == null)
                _modelPositionSet = ScriptableObject.CreateInstance<ModelPositionSet>();
            return _modelPositionSet;
        }
    }
    private static GameEvent _updateCharacterUI;

    public static GameEvent UpdateCharacterUI   
    {
        get
        {
            if (_updateCharacterUI == null)
            {
                _updateCharacterUI = ScriptableObject.CreateInstance<GameEvent>();
            }
            return _updateCharacterUI;
        }
    }

    private WeaponData[] _heldWeapons = new WeaponData[2];
    public WeaponData[] HeldWeapons => _heldWeapons;
    private enum WepSlots { Slot1, Slot2}
    private WepSlots equippedSlot = WepSlots.Slot1;
    public WeaponData equippedWeapon
    {
        get
        {
            if (equippedSlot == WepSlots.Slot1)
            {
                return _heldWeapons[0];
            }
            else
            {
                return _heldWeapons[1];
            }
        }
        set
        {
            if (equippedSlot == WepSlots.Slot1)
            {
                _heldWeapons[0] = value;
            }
            else
            {
                _heldWeapons[1] = value;
            }
        } 
    }

    public ClothingData equippedClothing;

    public WeaponData AddWeaponData(WeaponData newWeap, int slotNumber)
    {
        // returns the Old weapon data that was equipped if there was one
        WeaponData oldWeapon = _heldWeapons[slotNumber];
        _heldWeapons[slotNumber] = newWeap;
        UpdateEquipment();
        return oldWeapon;
    }
    public WeaponData AddWeaponDataToEquippedWeaponSlot(WeaponData newWeap)
    {
        // returns the Old weapon data that was equipped if there was one
        WeaponData oldWeapon = equippedWeapon;
        equippedWeapon = newWeap;
        UpdateEquipment();
        return oldWeapon;
    }
    // [TODO rewrite so instead of there being a  equipped weapondata there is an equipped holdable for each hand
    //  then each item thats holdable can have a corresponding enum holdable slot it can occupy, then this just checks
    // to make sure that slot is showing the correct element - cam <3
    public void UpdateEquipment()
    {
        // this is called whenever a player changes equipment so that their models and stuff can be updated to match
        if (equippedWeapon != null)
        {
            foreach (var slot in ModelPositions.GetItems().Where(x => x.PositionSlot == IModelPosition.ModelPositions.RightHand))
            {
                // should only happen once but I couldn't be bothered rewriting this \_(o_o)_/
                slot.CheckItemModel(equippedWeapon);
            }
        }
        UpdateCharacterUI.Raise();
    }

    public void WeaponSwap()
    {
        // simple weapon swap
        if (equippedSlot == WepSlots.Slot1)
        {
            equippedSlot = WepSlots.Slot2;
        }
        else
        {
            equippedSlot = WepSlots.Slot1;
        }
        UpdateEquipment();
    }
}