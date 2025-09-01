using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SimonSaysGameManager : MonoBehaviour
{
    [SerializeField] private List<SimonSaysButtonController> allButtons;
    [SerializeField] private Button startButton;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject menuPanel;

    [SerializeField] private List<AudioClip> pianoSounds;
    public AudioManager audioManager;

    private List<int> sequence = new();
    private int playerIndex;
    private bool playerTurn;


    private void Start()
    {
        //startButton.onClick.AddListener(StartGame);
        audioManager = FindObjectOfType<AudioManager>();
        
        for (int i = 0; i < allButtons.Count; i++)
        {
            allButtons[i].buttonIndex = i;
        }

        ResetGame();
    }

    public void StartGame()
    {
        menuPanel.SetActive(false);
        //scoreText.gameObject.SetActive(false);
        sequence.Clear();
        playerTurn = false;
        StartCoroutine(NextRound());
    }

    private IEnumerator NextRound()
    {
        yield return new WaitForSeconds(1f);
        playerTurn = false;
        playerIndex = 0;
        SetButtonsInteractable(false); 

        sequence.Add(Random.Range(0, allButtons.Count));

        foreach (int index in sequence)
        {
            yield return StartCoroutine(allButtons[index].FlashButton());
        }

        SetButtonsInteractable(true);
        playerTurn = true;
    }

    public void ButtonClicked(int index)
    {
        if (!playerTurn) return;

        if (sequence[playerIndex] == index)
        {
            playerIndex++;
            if (playerIndex >= sequence.Count)
            {
                StartCoroutine(NextRound());
            }
        }
        else
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        playerTurn = false;
        SetButtonsInteractable(false);
        scoreText.text = $"Score: {sequence.Count - 1}";
        audioManager.PlaySFX(audioManager.applauseSFX);
        SaveManager.Instance.TryUnlock(3, sequence.Count - 1);
        menuPanel.SetActive(true);
        //startButton.gameObject.SetActive(true);
    }

    private void ResetGame()
    {
        startButton.gameObject.SetActive(true);
        scoreText.gameObject.SetActive(false);
    }

    private void SetButtonsInteractable(bool state)
    {
        foreach (var button in allButtons)
        {
            button.SetInteractable(state);
        }
    }
    
    public void PlayPianoSound(int index)
    {
        audioManager.PlaySFX(pianoSounds[index]);
    }
}
