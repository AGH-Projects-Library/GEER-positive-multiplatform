using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SimonSaysButtonController : MonoBehaviour
{
    private SimonSaysGameManager gameManager;
    private Button button;
    private Image buttonImage;
    private Color originalColor;

    public int buttonIndex;

    private void Awake()
    {
        gameManager = FindObjectOfType<SimonSaysGameManager>();
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();
        originalColor = buttonImage.color;

        button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        if (!button.interactable) return; 
        
        StartCoroutine(FlashOnClick());
        gameManager.ButtonClicked(buttonIndex);
    }

    public IEnumerator FlashButton()
    {
        gameManager.PlayPianoSound(buttonIndex);   
        buttonImage.color = Color.cyan;
        yield return new WaitForSeconds(0.5f);
        buttonImage.color = originalColor;
        yield return new WaitForSeconds(0.2f);
    }

    private IEnumerator FlashOnClick()
    {
        gameManager.PlayPianoSound(buttonIndex);
        buttonImage.color = Color.cyan;
        yield return new WaitForSeconds(0.2f);
        buttonImage.color = originalColor;
    }

    public void SetInteractable(bool state)
    {
        button.interactable = state;
    }
}