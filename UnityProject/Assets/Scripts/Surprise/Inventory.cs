using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Inventory : MonoBehaviour
{
    public ItemData[] slots = new ItemData[5];
    public int currentSlotIndex = 0;
    public event System.Action<ItemData> OnItemCollected;
    public int collectedItemsCounter = 0;
    
    [Header("Input")] public InputActionProperty thumbstickInput;

    private float inputCooldown = 0.3f;
    private float lastInputTime = -1f;
    
    private GameObject currentWeapon;
    public Transform gunHolder;

    public int requiredItemsIntracted = 0;

    void OnEnable()
    {
        thumbstickInput.action.Enable();
        thumbstickInput.action.actionMap?.Enable();
        InitializeItemStates();
    }

    void OnDisable()
    {
        thumbstickInput.action.Disable();
    }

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
        Vector2 input = thumbstickInput.action.ReadValue<Vector2>();

        if (Time.time - lastInputTime > inputCooldown)
        {
            if (input.x > 0.5f)
            {
                SwitchToNextAvailableSlot(1);
                lastInputTime = Time.time;
            }
            else if (input.x < -0.5f)
            {
                SwitchToNextAvailableSlot(-1);
                lastInputTime = Time.time;
            }
        }
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Time.time - lastInputTime > inputCooldown)
        {
            if (scroll > 0f)
            {
                SwitchToNextAvailableSlot(1);
                lastInputTime = Time.time;
            }
            else if (scroll < 0f)
            {
                SwitchToNextAvailableSlot(-1);
                lastInputTime = Time.time;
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
    
    void InitializeItemStates()
    {
        foreach (var item in slots)
        {
            if (item == null) continue;

            if (item.itemName == "Hand")
            {
                item.isCollected = true;
            }
            else item.isCollected = false;
        }
    }
}
