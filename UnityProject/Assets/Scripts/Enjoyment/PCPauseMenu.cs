using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PCPauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private Button goBackButton;

    private bool isMenuVisible = false;

    private void Start()
    {
        goBackButton.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("PCMainHubScene"));
        menuCanvas.SetActive(false);
    }

    private void Update()
    {
        // Toggle menu when Escape is pressed
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleMenu(!isMenuVisible);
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
        SceneTransitionManager.Instance.LoadScene("PCMainHubScene");
    }
}
