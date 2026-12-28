using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    // since I did not know the origin of the original Player Input script and it was no longer being used in anyway
    // Ive decided to delete it and now Im replacing it with something similar in function

    //TODO Move all Inventory/UI keyboard inputs from UIController and other sources to here.
    //
    // then it will be easier to set up customizable keyboard controls later
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            CharacterSheetData.PlayerData.WeaponSwap();
        }
    }
    
}
