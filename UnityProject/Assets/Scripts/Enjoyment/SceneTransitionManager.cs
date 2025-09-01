using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField] private Material fadeMaterial;
    [SerializeField] private float fadeDuration = 1.5f;
    private MeshRenderer fadeRenderer;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        fadeRenderer = GetComponentInChildren<MeshRenderer>();
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void LoadScene(string sceneName)
    {
        //StartCoroutine(FadeOutAndLoad(sceneName));
        Time.timeScale = 1;
        StopAllCoroutines();
        Debug.Log( "Loading scene: " + sceneName);
        if (sceneName == "SimonSaysGameScene" || sceneName == "PCSimonSaysGameScene")
        {
            EnjoymentMusicManager.Instance.PauseMusic();
        }
        else EnjoymentMusicManager.Instance.ResumeMusic();
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOutAndLoad(string sceneName)
    {
        yield return StartCoroutine(FadeTo(1)); 
        SceneManager.LoadScene(sceneName);
        yield return new WaitForSeconds(0.1f); 
        yield return StartCoroutine(FadeTo(0));
    }

    private IEnumerator FadeIn()
    {
        yield return StartCoroutine(FadeTo(0));
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = fadeMaterial.color.a;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            fadeMaterial.color = new Color(1, 1, 1, alpha);
            yield return null;
        }

        fadeMaterial.color = new Color(1, 1, 1, targetAlpha);
    }
}