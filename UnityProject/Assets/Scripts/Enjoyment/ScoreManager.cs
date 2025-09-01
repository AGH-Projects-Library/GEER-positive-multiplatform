using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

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
        }
    }

    public int GetHighScore(string gameName)
    {
        return PlayerPrefs.GetInt($"HighScore_{gameName}", 0);
    }

    public bool TrySetNewHighScore(string gameName, int newScore)
    {
        int currentHighScore = GetHighScore(gameName);
        
        if (newScore > currentHighScore)
        {
            PlayerPrefs.SetInt($"HighScore_{gameName}", newScore);
            PlayerPrefs.Save();
            
            //OnNewHighScore?.Invoke(gameName, newScore); 
            return true;
        }
        return false;
    }

    //public event Action<string, int> OnNewHighScore;
}