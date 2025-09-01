using UnityEngine;
using System.Collections.Generic;

public class GameEndingController : MonoBehaviour
{
    [Header("Puzzle interaction counter source")]
    [SerializeField] private Inventory inventoryRef;

    [Header("Objects to activate (when progress == 4)")]
    [SerializeField] private List<GameObject> toActivate = new List<GameObject>();

    [Header("Objects to deactivate (when progress == 4)")]
    [SerializeField] private List<GameObject> toDeactivate = new List<GameObject>();
    
    [Header("Interactor Switching")]
    [SerializeField] public GameObject rayInt;
    [SerializeField] public GameObject directInt;

    private bool triggered = false;

    private void Update()
    {
        if (triggered) return;

        if (inventoryRef.requiredItemsIntracted >= 4)
        {
            TriggerObjects();
            SwitchCurrentHandInteractors();
            triggered = true;
        }
    }

    private void TriggerObjects()
    {
        foreach (GameObject go in toActivate)
        {
            if (go != null) go.SetActive(true);
        }

        foreach (GameObject go in toDeactivate)
        {
            if (go != null) go.SetActive(false);
        }

        Debug.Log("[PuzzleProgressTrigger] Triggered at 4 interactions.");
    }
    
    private void SwitchCurrentHandInteractors()
    {
        if (rayInt != null)
            rayInt.SetActive(true);

        if (directInt != null)
            directInt.SetActive(false);

        Debug.Log("[InteractorSwitch] Switched from ray to direct interactors.");
    }
}
