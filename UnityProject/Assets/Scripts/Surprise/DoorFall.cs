using UnityEngine;
using System.Collections;

public class FallOver : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject objectToFall; 
    public float fallAngle = 90f;
    public float duration = 1.5f;
    [SerializeField] private GameObject floorToActivate;
    [SerializeField] private GameObject infoWindow;  
    private const float infoDuration = 7f;
    [SerializeField] private Inventory inventory;
    private bool isFalling = false;

    public void Interact()
    {

        if (inventory.collectedItemsCounter >= 8)
        {
            TriggerFall();
            MusicManager.Instance.StopMusic();
            if (floorToActivate != null)
            {
                floorToActivate.SetActive(true);
            }

        }
        else
        {
            ShowInfoWindow();  
        }
    }

    public void TriggerFall()
    {
        if (!isFalling && objectToFall != null)
        {
            StartCoroutine(FallAnimation(objectToFall.transform));
        }
    }
    
    private void ShowInfoWindow()
    {
        if (infoWindow == null) return;  
        StartCoroutine(InfoRoutine());
    }

    private IEnumerator InfoRoutine()
    {
        infoWindow.SetActive(true);
        yield return new WaitForSeconds(infoDuration);
        infoWindow.SetActive(false);
    }

    public void StartFalling(GameObject targetObject)
    {
        if (!isFalling && targetObject != null)
        {
            StartCoroutine(FallAnimation(targetObject.transform));
        }
    }

    private IEnumerator FallAnimation(Transform target)
    {
        isFalling = true;

        Quaternion startRotation = target.rotation;
        Quaternion endRotation = Quaternion.Euler(target.eulerAngles + new Vector3(fallAngle, 0f, 0f));

        float halfHeight = target.localScale.y / 2f;
        Vector3 localPivotOffset = -Vector3.up * halfHeight;
        Vector3 pivot = target.position + target.rotation * localPivotOffset;
        Vector3 offsetFromPivot = target.position - pivot;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            Quaternion currentRotation = Quaternion.Slerp(startRotation, endRotation, t);
            target.rotation = currentRotation;
            target.position = pivot + currentRotation * offsetFromPivot;

            elapsed += Time.deltaTime;
            yield return null;
        }

        target.rotation = endRotation;
        target.position = pivot + endRotation * offsetFromPivot;

        isFalling = false;
    }
}
