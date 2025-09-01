using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ChimpTestButtonController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    private int buttonNumber;
    private ChimpTestGameManager gameManager;
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
        gameManager = FindObjectOfType<ChimpTestGameManager>();
    }

    public void SetNumber(int number)
    {
        buttonNumber = number;
        buttonText.text = number.ToString();
    }
    
    public void HideText()
    {
        buttonText.text = "";
    }

    public void ShowText()
    {
        buttonText.text = buttonNumber.ToString();
    }

    public void HideButton()
    {
        gameObject.SetActive(false);
    }

    private void OnButtonClick()
    {
        gameManager.ButtonClicked(buttonNumber);
    }
}