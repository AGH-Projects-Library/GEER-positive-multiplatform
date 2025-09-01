using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class AimTestGame : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private GameObject startButton;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private XRRayInteractor leftControllerRay;
    [SerializeField] private XRRayInteractor rightControllerRay;
    [SerializeField] private float horizontalSpan;
    [SerializeField] private float verticalSpan;
    [SerializeField] private float minDistanceChange = 0.5f;
    [SerializeField] private GameObject hitParticlesPrefab;
    [SerializeField] private ParticleSystem confettiObjectA;
    [SerializeField] private ParticleSystem confettiObjectB;
    
    public InputActionReference rightPinchAction;
    public InputActionReference leftPinchAction;
    
    AudioManager audioManager;

    private int hits = 0;
    private float totalTime = 0f;
    private float startTime;
    private bool gameActive = false;
    
    private bool leftCanClick = true;
    private bool rightCanClick = true;
    private bool leftPressed = false;
    private bool rightPressed = false;

    void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
        StopAllCoroutines();
        SetGameInactive();
    }
    
    void Update()
    {
        leftPressed = CheckPinchPressed(leftPinchAction);
        rightPressed = CheckPinchPressed(rightPinchAction);

        if (gameActive && leftPressed && leftCanClick)
        {
            TryRegisterHit(leftControllerRay);
            leftCanClick = false;
        }
        else if (!leftPressed)
        {
            leftCanClick = true;
        }

        if (gameActive && rightPressed && rightCanClick)
        {
            TryRegisterHit(rightControllerRay);
            rightCanClick = false;
        }
        else if (!rightPressed)
        {
            rightCanClick = true;
        }
    }
    
    private bool CheckPinchPressed(InputActionReference pinchAction)
    {
        return pinchAction.action.ReadValue<float>() > 0.85f;
    }

    public void StartGame()
    {
        hits = 0;
        totalTime = 0f;
        startButton.SetActive(false);
        resultText.gameObject.SetActive(false);
        gameActive = true;
        SpawnTarget();
        startTime = Time.time;
    }
    
    private void TryRegisterHit(XRRayInteractor interactor)
    {
        if (interactor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            if (hit.collider.gameObject == targetObject)
            {
                RegisterHit();
                SpawnHitEffect(hit.point);
                audioManager.PlaySFX(audioManager.blasterSFX);
            }
            else
            {
                Debug.Log("You missed");
            }
        }
    }

    public void RegisterHit()
    {
        if (!gameActive) return;

        float reactionTime = Time.time - startTime;
        totalTime += reactionTime;
        hits++;

        if (hits < 30)
        {
            SpawnTarget();
            startTime = Time.time;
        }
        else
        {
            EndGame();
        }
    }

    private void SpawnTarget()
    {
        targetObject.SetActive(true);
        Vector3 newPosition;
        do
        {
            newPosition = new Vector3(
                Random.Range(-horizontalSpan, horizontalSpan),
                Random.Range(-verticalSpan, verticalSpan),
                targetObject.transform.position.z
            );
        } while (Vector3.Distance(targetObject.transform.position, newPosition) < minDistanceChange);
        
        targetObject.transform.position = newPosition;
    }

    private void EndGame()
    {
        gameActive = false;
        targetObject.SetActive(false);
        startButton.SetActive(true);
        resultText.gameObject.SetActive(true);
        float averageTime = totalTime / 30;
        //resultText.text = $"Avg time: {averageTime * 1000:F0} ms.";
        SaveManager.Instance.TryUnlock(1, (int)(averageTime * 1000));
        audioManager.PlaySFX(audioManager.applauseSFX);
        SpawnConfetti();
    }

    private void SetGameInactive()
    {
        gameActive = false;
        targetObject.SetActive(false);
        startButton.SetActive(true);
        resultText.gameObject.SetActive(false);
        
        hits = 0;
        totalTime = 0f;
        startTime = 0f;
        gameActive = false;
        
        leftCanClick = true;
        rightCanClick = true;
        leftPressed = false;
        rightPressed = false;
    }
    
    public void SpawnHitEffect(Vector3 spawnPosition)
    {
        if (hitParticlesPrefab != null)
        {
            GameObject effect = Instantiate(hitParticlesPrefab, spawnPosition, Quaternion.identity);
            effect.GetComponent<ParticleSystem>().Play();
            Destroy(effect, 2f);
        }
    }
    
    private void SpawnConfetti()
    {
        confettiObjectA.Play();
        confettiObjectB.Play();
    }
}
