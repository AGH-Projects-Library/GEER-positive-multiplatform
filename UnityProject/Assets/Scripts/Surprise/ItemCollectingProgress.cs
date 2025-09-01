using UnityEngine;

public class ItemCollectingProcess : MonoBehaviour
{
    public Inventory inventory; // Przeciągnij swój Inventory z Hierarchii

    private int collectedCount = 0;
    private bool questCompleted = false;

    private void OnEnable()
    {
        if (inventory == null)
        {
            Debug.LogError("Inventory not assigned to QuestTracker!");
            return;
        }

        // Podpinamy się do funkcji CollectItem przez własny handler
        inventory.OnItemCollected += OnItemCollected;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnItemCollected -= OnItemCollected;
    }

    private void OnItemCollected(ItemData item)
    {
        collectedCount++;

        Debug.Log($"Collected {collectedCount}/8 items");

        if (collectedCount >= 8 && !questCompleted)
        {
            Debug.Log("QUEST COMPLETE");
            questCompleted = true;
        }
    }
}