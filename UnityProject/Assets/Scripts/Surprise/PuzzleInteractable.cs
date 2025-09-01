using UnityEngine;

public class PuzzleInteractable : MonoBehaviour, IInteractable
{
    [Header("Required Weapon")]
    public ItemData requiredWeapon;

    [SerializeField] private GameObject weaponObject;
    [SerializeField] private Inventory inventory;

    public void Interact()
    {
        Debug.Log("Interacted with the object.");
        if (inventory == null)
            return;

        var currentItem = inventory.slots[inventory.currentSlotIndex];

        if (currentItem == null || !currentItem.isCollected)
        {
            Debug.Log("Hand is empty.");
            return;
        }

        if (requiredWeapon != null && currentItem != requiredWeapon)
        {
            Debug.Log($"You need to hold: {requiredWeapon.itemName} to interact.");
            return;
        }

        Debug.Log($"Player has: {currentItem.itemName} (Ammo: {currentItem.ammoCount})");
        weaponObject.SetActive(true);
        inventory.requiredItemsIntracted++;
        inventory.RemoveItemFromInventory(requiredWeapon);
        SFXManager.Instance.PlaySFX(SFXManager.Instance.puzzleEndSFX);
    }
}