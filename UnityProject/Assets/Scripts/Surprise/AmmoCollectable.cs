using UnityEngine;

public class AmmoCollectable : MonoBehaviour, ICollectable
{
    //public ItemData targetItem;
    public int ammoAmount = 10;

    public void Collect(Inventory inventory)
    {
            // Debug.Log("Ammo pre: " + targetItem.ammoCount);
            // targetItem.ammoCount += ammoAmount;
            // Debug.Log("Ammo post: " + targetItem.ammoCount);
            inventory.collectedItemsCounter++;
            SFXManager.Instance.PlaySFX(SFXManager.Instance.ammoPickupSFX);
            Destroy(gameObject);
    }
}