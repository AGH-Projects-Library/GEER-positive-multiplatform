using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class PCAimTestGame : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private GameObject startButton;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private float horizontalSpan;
    [SerializeField] private float verticalSpan;
    [SerializeField] private float minDistanceChange = 0.5f;
    [SerializeField] private GameObject hitParticlesPrefab;
    [SerializeField] private ParticleSystem confettiObjectA;
    [SerializeField] private ParticleSystem confettiObjectB;
    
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

    public void RegisterHit()
    {
        if (!gameActive) return;
        audioManager.PlaySFX(audioManager.blasterSFX);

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
        RectTransform targetRect = targetObject.GetComponent<RectTransform>();
        Canvas canvas = targetRect.GetComponentInParent<Canvas>();
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        Vector2 newPosition;
        Vector2 lastPosition = targetRect.anchoredPosition;

        float canvasWidth = canvasRect.rect.width;
        float canvasHeight = canvasRect.rect.height;

        float halfTargetWidth = targetRect.rect.width / 2f;
        float halfTargetHeight = targetRect.rect.height / 2f;

        int maxAttempts = 20;
        int attempts = 0;

        do
        {
            float x = Random.Range(-canvasWidth / 2 + halfTargetWidth, canvasWidth / 2 - halfTargetWidth);
            float y = Random.Range(-canvasHeight / 2 + halfTargetHeight, canvasHeight / 2 - halfTargetHeight);
            newPosition = new Vector2(x, y);
            attempts++;
        } while (Vector2.Distance(lastPosition, newPosition) < minDistanceChange && attempts < maxAttempts);

        targetRect.anchoredPosition = newPosition;
        targetObject.SetActive(true);
    }


    private void EndGame()
    {
        gameActive = false;
        targetObject.SetActive(false);
        startButton.SetActive(true);
        resultText.gameObject.SetActive(true);
        float averageTime = totalTime / 30;
        //resultText.text = $"Avg time: {averageTime * 1000:F0} ms.";
        audioManager.PlaySFX(audioManager.applauseSFX);
        Debug.Log("Average time was: " + averageTime * 1000);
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
