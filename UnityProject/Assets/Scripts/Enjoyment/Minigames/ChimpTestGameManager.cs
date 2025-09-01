using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class ChimpTestGameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private GameObject retryButton;
    [SerializeField] private List<ChimpTestButtonController> allButtons;

    private int currentRound;
    private int lives = 3;
    private List<ChimpTestButtonController> activeButtons = new();
    private int currentIndex;
    
    public AudioManager audioManager;

    public void Start()
    {
        allButtons = new List<ChimpTestButtonController>(FindObjectsOfType<ChimpTestButtonController>());
        HideAllButtons();
    }
    
    public void StartGame()
    {
        currentRound = 2;
        currentIndex = 1;
        lives = 3;
        retryButton.SetActive(false);
        ResetButtons();
        GenerateButtons();
        UpdateLives(lives);
    }

    public void UpdateLives(int lives)
    {
        livesText.text = $"Lives: {lives}";
        if (lives <= 0)
        {
            ShowGameOver();
        }
    }

    public void ShowGameOver()
    {
        HideAllButtons();
        audioManager.PlaySFX(audioManager.applauseSFX);
        SaveManager.Instance.TryUnlock(2, currentRound);
        retryButton.SetActive(true);
    }

    public void ResetButtons()
    {
        foreach (var button in allButtons)
        {
            button.SetNumber(0);
            button.gameObject.SetActive(false);
        }
    }

    private void GenerateButtons()
    {
        foreach (var button in allButtons)
        {
            button.gameObject.SetActive(false);
        }

        activeButtons.Clear();
        List<ChimpTestButtonController> availableButtons = new List<ChimpTestButtonController>(allButtons);

        for (int i = 1; i <= currentRound; i++)
        {
            int index = Random.Range(0, availableButtons.Count);
            ChimpTestButtonController selectedButton = availableButtons[index];
            availableButtons.RemoveAt(index);

            selectedButton.SetNumber(i);
            selectedButton.gameObject.SetActive(true);
            activeButtons.Add(selectedButton);
        }

        currentIndex = 1;
    }

    public void ButtonClicked(int number)
    {
        if (number == currentIndex)
        {
            activeButtons[number - 1].HideButton();
            currentIndex++;

            if (currentIndex > currentRound)
            {
                audioManager.PlaySFX(audioManager.correctSFX);
                currentRound++;
                GenerateButtons();
            }
            else 
                audioManager.PlaySFX(audioManager.buttonClickSFX);
        }
        else
        {
            audioManager.PlaySFX(audioManager.incorrectSFX);
            lives--;
            if (lives <= 0)
            {
                ShowGameOver();
            }
            else
            {
                GenerateButtons();
            }
        }
        UpdateLives(lives);
        
        if (number == 1)
        {
            HideAllButtonsText();
        }
    }

    public void HideAllButtonsText()
    {
        List<ChimpTestButtonController> availableButtons = new List<ChimpTestButtonController>(allButtons);
        
        foreach (var button in availableButtons)
        {
            button.HideText();
        }
    }

    public void HideAllButtons()
    {
        foreach (var button in allButtons)
        {
            button.HideButton();
        }
    }
}
