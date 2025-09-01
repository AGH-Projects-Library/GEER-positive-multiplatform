using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class MenuHandler : MonoBehaviour
{
    [Header("UI i obiekt docelowy")]
    public GameObject menuUI;
    public GameObject targetObject;
    public GameObject targetObject2;

    public void OnClick()
    {
        if (menuUI != null)
            menuUI.SetActive(false);

        if (targetObject != null)
        {
            var controller = targetObject.GetComponent<RigidbodyFirstPersonController>();
            var headbob = targetObject.GetComponent<HeadBob>();
            if (controller != null)
                controller.enabled = true;
            if (headbob != null)
                headbob.enabled = true;
        }
    }
}