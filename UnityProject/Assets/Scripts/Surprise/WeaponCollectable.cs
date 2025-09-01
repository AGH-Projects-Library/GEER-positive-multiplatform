using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponCollectable : MonoBehaviour, ICollectable
{
    public ItemData targetItem;
    public int ammoAmount = 0;
    
    public void Collect(Inventory inventory)
    {
        // Debug.Log(targetItem.name);
        // Debug.Log(ammoAmount);
        // Debug.Log(inventory);
        inventory.CollectItem(targetItem, ammoAmount);
        SFXManager.Instance.PlaySFX(SFXManager.Instance.weaponPickupSFX);
        Destroy(gameObject);
    }
}
