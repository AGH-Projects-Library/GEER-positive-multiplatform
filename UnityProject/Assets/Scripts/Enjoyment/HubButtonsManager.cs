using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HubButtonsManager : MonoBehaviour
{
    [SerializeField] private Button reactionTimeButton;
    [SerializeField] private Button aimTestButton;
    [SerializeField] private Button ChimpTestButton;
    [SerializeField] private Button SimonSaysButton;

    private void Start()
    {
        RemoveButtonListeners();
        AssignButtons();
    }

    private void AssignButtons()
    {
        reactionTimeButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("ReactionTimeGameScene"));
        aimTestButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("AimTestScene"));
        ChimpTestButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("ChimpTestScene"));
        SimonSaysButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("SimonSaysGameScene"));
    }

    private void RemoveButtonListeners()
    {
        reactionTimeButton.onClick.RemoveAllListeners();
        aimTestButton.onClick.RemoveAllListeners();
        ChimpTestButton.onClick.RemoveAllListeners();
        SimonSaysButton.onClick.RemoveAllListeners();
    }
}
