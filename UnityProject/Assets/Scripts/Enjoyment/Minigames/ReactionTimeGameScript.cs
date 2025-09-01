using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ReactionGame : MonoBehaviour
{
    public GameObject reactionObject;
    public TextMeshProUGUI infoText;
    public GameObject infoPanel;
    public InputActionReference pinchAction;

    private Renderer objectRenderer;
    private float triggerValue;
    private float reactionStartTime;
    private int roundCount = 0;
    private float totalReactionTime = 0f;
    public AudioManager audioManager;

    private enum GameState
    {
        WaitingForGame,
        WaitingForColorChange,
        TooEarly,
        WaitingForReaction,
        WaitingForAnotherRound,
    }

    private GameState currentState;
    private Coroutine colorChangeCoroutine;
    private bool isWaitingForNextInput = false;
    private bool isFirstInputHandled = false;

    void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
        objectRenderer = reactionObject.GetComponent<Renderer>();
        SetState(GameState.WaitingForGame);
    }

    void Update()
    {
        triggerValue = pinchAction.action.ReadValue<float>();

        if (triggerValue > 0.85f && !isWaitingForNextInput && !isFirstInputHandled)
        {
            Debug.Log("Click registered");
            isFirstInputHandled = true;
            HandleInput();
        }

        if (triggerValue < 0.85f)
        {
            isFirstInputHandled = false;
        }
    }

    private void HandleInput()
    {
        audioManager.PlaySFX(audioManager.blasterSFX);
        switch (currentState)
        {
            case GameState.WaitingForGame:
                isWaitingForNextInput = false;
                SetState(GameState.WaitingForColorChange);
                break;
            case GameState.TooEarly:
                isWaitingForNextInput = false;
                SetState(GameState.WaitingForColorChange);
                break;
            case GameState.WaitingForColorChange:
                isWaitingForNextInput = false;
                SetState(GameState.TooEarly);
                break;
            case GameState.WaitingForReaction:
                float reactionTime = Time.time - reactionStartTime;
                totalReactionTime += reactionTime;
                SetState(GameState.WaitingForAnotherRound);
                break;
            case GameState.WaitingForAnotherRound:
                isWaitingForNextInput = false;
                if (roundCount < 5)
                {
                    SetState(GameState.WaitingForColorChange);
                }
                else
                {
                    float averageReactionTime = totalReactionTime / 5;
                    roundCount = 0;
                    totalReactionTime = 0f;
                    SetState(GameState.WaitingForGame);
                }
                break;

        }
    }

    private void SetState(GameState newState)
    {
        ExitState(currentState);
        currentState = newState;
        EnterState(newState);
    }

    private void EnterState(GameState state)
    {
        switch (state)
        {
            case GameState.WaitingForGame:
                infoPanel.SetActive(true);
                infoText.text = "Click to start the game. Click once again as soon as you see color green. Pass 5 rounds to complete the test.";
                ChangeObjectColor(Color.red);
                break;
            case GameState.WaitingForColorChange:
                infoPanel.SetActive(false);
                ChangeObjectColor(Color.red);
                colorChangeCoroutine = StartCoroutine(StartColorChangeTimer());
                break;
            case GameState.TooEarly:
                infoPanel.SetActive(true);
                infoText.text = "Too early! Click to try again.";
                ChangeObjectColor(Color.red);
                isWaitingForNextInput = false;
                break;
            case GameState.WaitingForReaction:
                infoPanel.SetActive(false);
                ChangeObjectColor(Color.green);
                reactionStartTime = Time.time;
                break;
            case GameState.WaitingForAnotherRound:
                infoPanel.SetActive(true);
                float reactionTime = Time.time - reactionStartTime;
                roundCount++;
                if (roundCount < 5)
                {
                    infoText.text = $"Your time: {reactionTime * 1000:F0} ms. Click for another round.";
                }
                else
                {
                    float averageReactionTime = totalReactionTime / 5;
                    infoText.text = $"Average time: {averageReactionTime * 1000:F0} ms. Click to start another game.";
                    audioManager.PlaySFX(audioManager.applauseSFX);
                    SaveManager.Instance.TryUnlock(0, (int)(averageReactionTime * 1000));
                }

                isWaitingForNextInput = false;
                break;
        }
    }

    private void ExitState(GameState state)
    {
        switch (state)
        {
            case GameState.WaitingForColorChange:
                if (colorChangeCoroutine != null)
                {
                    StopCoroutine(colorChangeCoroutine);
                }
                break;
            case GameState.TooEarly:
            case GameState.WaitingForAnotherRound:
                isWaitingForNextInput = false;
                break;
        }
    }

    private IEnumerator StartColorChangeTimer()
    {
        yield return new WaitForSeconds(Random.Range(3f, 7f));

        if (currentState == GameState.WaitingForColorChange)
        {
            SetState(GameState.WaitingForReaction);
        }
    }

    private void ChangeObjectColor(Color color)
    {
        objectRenderer.material.color = color;
    }
}
