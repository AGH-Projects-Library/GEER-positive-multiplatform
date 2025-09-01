using UnityEngine;
using TMPro;

public class ChimpTestUIContrtoller : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI roundText;
    [SerializeField] private GameObject retryButton;

    public void UpdateLives(int lives)
    {
        livesText.text = $"Lives: {lives}";
    }

    public void UpdateRound(int round)
    {
        roundText.text = $"Round: {round}";
    }

    public void ShowGameOver()
    {
        retryButton.SetActive(true);
    }

    public void HideGameOver()
    {
        retryButton.SetActive(false);
    }
}