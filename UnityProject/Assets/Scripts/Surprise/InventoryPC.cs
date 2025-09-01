using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class InventoryPC : MonoBehaviour
{
    public ItemData[] slots = new ItemData[5];
    public int currentSlotIndex = 0;
    public event System.Action<ItemData> OnItemCollected;
    public int collectedItemsCounter = 0;
    [SerializeField] private float scrollCooldown = 0.3f;
    private float lastScrollTime = 0f;
    

    private float inputCooldown = 0.3f;
    private float lastInputTime = -1f;
    
    private GameObject currentWeapon;
    public Transform gunHolder;

    public int requiredItemsIntracted = 0;

    void Start()
    {
        SelectSlot(currentSlotIndex);
    }

    void Update()
    {
        HandleSlotSwitch();
    }


    void HandleSlotSwitch()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Time.time - lastScrollTime > scrollCooldown)
        {
            if (scroll > 0f)
            {
                SwitchToNextAvailableSlot(1); 
                lastScrollTime = Time.time;
            }
            else if (scroll < 0f)
            {
                SwitchToNextAvailableSlot(-1); 
                lastScrollTime = Time.time;
            }
        }
    }

    void SwitchToNextAvailableSlot(int direction)
    {
        int nextIndex = currentSlotIndex;

        for (int i = 0; i < slots.Length; i++) 
        {
            nextIndex = (nextIndex + direction + slots.Length) % slots.Length;

            if (slots[nextIndex] != null && slots[nextIndex].isCollected)
            {
                currentSlotIndex = nextIndex;
                SelectSlot(currentSlotIndex);
                return;
            }
        }

        Debug.Log("No unlocked slots to switch to.");
    }

    void SelectSlot(int index)
    {
        if (index != 0)
        {
            EquipWeaponModel(slots[index]);
        }
        else
        {
            if (currentWeapon != null)
            {
                ObjectPooler.Instance.DespawnFromHand(currentWeapon);
                currentWeapon = null;
            }
        }
        Debug.Log("Selected slot: " + index + " with item: " + (slots[index] != null ? slots[index].itemName : "Empty"));
    }

    public void CollectItem(ItemData item, int ammo)
    {
        int index = item.slotIndex;
        item.isCollected = true;
        item.ammoCount += ammo;
        slots[index] = item;
        collectedItemsCounter++;
        
        EquipWeaponModel(item);
        OnItemCollected?.Invoke(item);
        Debug.Log($"Collected {item.itemName} in slot {index} with ammo: {item.ammoCount}");
    }
    
    void EquipWeaponModel(ItemData item)
    {
        if (currentWeapon != null)
        {
            ObjectPooler.Instance.DespawnFromHand(currentWeapon);
            currentWeapon = null;
        }

        if (item == null || !item.isCollected || string.IsNullOrEmpty(item.weaponPoolTag))
            return;

        Debug.Log("tried to spawn weapon in hand");
        currentWeapon = ObjectPooler.Instance.SpawnFromPool(item.weaponPoolTag, gunHolder);
    }
    
    public void RemoveItemFromInventory(ItemData item)
    {
        int index = item.slotIndex;

        if (slots[index] == item)
        {
            if (currentSlotIndex == index)
            {
                if (currentWeapon != null)
                {
                    ObjectPooler.Instance.DespawnFromHand(currentWeapon);
                    currentWeapon = null;
                }
            }

            item.isCollected = false;
            slots[index] = null;

            Debug.Log($"Removed {item.itemName} from inventory");

            SwitchToNextAvailableSlot(1);
        }
    }
}
