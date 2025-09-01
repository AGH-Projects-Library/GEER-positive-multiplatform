using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private InputActionProperty menuButtonAction;
    [SerializeField] private Button goBackButton;
    [SerializeField] private float holdTime = 0.5f;

    private bool isMenuVisible = false;
    private float buttonHoldTime = 0f;
    
    private void Start()
    {
        goBackButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("MainHubScene"));
        menuCanvas.SetActive(false);
    }

    private void Update()
    {
        float menuButtonValue = menuButtonAction.action.ReadValue<float>();
        Debug.Log(menuButtonValue);

        if (menuButtonValue > 0) 
        {
            // buttonHoldTime += Time.deltaTime;
            // if (buttonHoldTime >= holdTime && !isMenuVisible)
            // {
                ToggleMenu(true);
            //}
        }
        else 
        {
            buttonHoldTime = 0;
        }
    }

    private void ToggleMenu(bool show)
    {
        isMenuVisible = show;
        menuCanvas.SetActive(show);
        
        Time.timeScale = show ? 0 : 1;
    }
    
    public void ResumeGame()
    {
        ToggleMenu(false);
    }

    public void ReturnToMainHub()
    {
        //Debug.Log("Changing Scene...");
        SceneTransitionManager.Instance.LoadScene("MainHubScene");
        //Debug.Log("Scene Changed!");
    }
}