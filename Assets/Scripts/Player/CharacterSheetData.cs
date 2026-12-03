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

    public WeaponData equippedWeapon;
    public ClothingData equippedClothing;

    public WeaponData AddWeaponData(WeaponData newWeap)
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
    }
}