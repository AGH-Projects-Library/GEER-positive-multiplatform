using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PCHubButtonsManager : MonoBehaviour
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
        reactionTimeButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("PCReactionTimeGameScene"));
        aimTestButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("PCAimTestScene"));
        ChimpTestButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("PCChimpTestScene"));
        SimonSaysButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("PCSimonSaysGameScene"));
    }

    private void RemoveButtonListeners()
    {
        reactionTimeButton.onClick.RemoveAllListeners();
        aimTestButton.onClick.RemoveAllListeners();
        ChimpTestButton.onClick.RemoveAllListeners();
        SimonSaysButton.onClick.RemoveAllListeners();
    }
}
