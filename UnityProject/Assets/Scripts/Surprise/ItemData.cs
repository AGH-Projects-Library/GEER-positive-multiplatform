using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public bool isCollected;
    public int ammoCount;
    public GameObject itemPrefab;
    public string weaponPoolTag; 
    
    [Range(0, 4)]
    public int slotIndex;
}