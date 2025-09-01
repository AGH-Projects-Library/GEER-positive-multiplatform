using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class UIWindowController : MonoBehaviour
{
    public XRBaseInteractor leftHandTeleporter;

    public GameObject rayInt;
    public GameObject directInt;

    public GameObject windowRoot;

    public void OnButtonPressed()
    {
        ActivateLeftHandTeleporter();
        SwitchCurrentHandInteractors();
        CloseWindow();
    }

    private void ActivateLeftHandTeleporter()
    {
        if (leftHandTeleporter == null) return;

        leftHandTeleporter.gameObject.SetActive(true);
        leftHandTeleporter.enabled = true;
    }

     private void SwitchCurrentHandInteractors()
     {
         if (rayInt != null)
             rayInt.SetActive(false);
    
         if (directInt != null)
             directInt.SetActive(true);
     }

    private void CloseWindow()
    {
        GameObject target = windowRoot;

        if (target == null)
        {
            Transform t = transform;
            while (t != null && target == null)
            {
                if (t.GetComponent<CanvasGroup>() != null)
                    target = t.gameObject;
                else
                    t = t.parent;
            }
        }

        if (target != null)
            target.SetActive(false);
    }
}
