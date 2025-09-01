using UnityEngine;

public class TrophyHideShowManager : MonoBehaviour
{
    [System.Serializable]
    public struct UnlockCategory
    {
        public GameObject[] items; 
    }

    [SerializeField] private UnlockCategory[] unlockableObjects = new UnlockCategory[4];

    private void Start()
    {
        ApplyUnlocks();
    }

    private void ApplyUnlocks()
    {
        for (int category = 0; category < unlockableObjects.Length; category++)
        {
            for (int index = 0; index < unlockableObjects[category].items.Length; index++)
            {
                bool isUnlocked = SaveManager.Instance.IsUnlocked(category, index);
                unlockableObjects[category].items[index].SetActive(isUnlocked);
            }
        }
    }
}