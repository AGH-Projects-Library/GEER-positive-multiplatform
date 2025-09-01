using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }


    private int[,] baseThresholds = new int[4, 4]
    {
        { 400, 200, 150, 130 }, 
        { 1000, 800, 600, 500 }, 
        { 3, 6, 8, 11 },                   
        { 3, 7, 9, 10 }                    
    };

    private int[,] dynamicThresholds = new int[4, 4];
    private bool[,] unlockedItems = new bool[4, 4];

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            PlayerPrefs.DeleteAll();

            LoadProgress();
            InitializeThresholds();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeThresholds()
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                dynamicThresholds[i, j] = PlayerPrefs.GetInt($"threshold_{i}_{j}", baseThresholds[i, j]);
            }
        }
    }

 public void TryUnlock(int category, int score)
{
    bool anyUnlocked = false;
    bool isFirstTry = true;

    // Check if it's the first try
    for (int i = 0; i < 4; i++)
    {
        if (unlockedItems[category, i])
        {
            isFirstTry = false;
            break;
        }
    }

    if (isFirstTry)
    {
        bool isWorseThanAll = true;

        for (int i = 0; i < 4; i++)
        {
            if ((category <= 1 && score <= dynamicThresholds[category, i]) ||
                (category > 1 && score >= dynamicThresholds[category, i]))
            {
                isWorseThanAll = false;
                break;
            }
        }

        if (isWorseThanAll)
        {
            int index = 0;
            dynamicThresholds[category, index] = category <= 1
                ? score + 5 // much smaller bump
                : Mathf.Max(score - 1, 1);

            unlockedItems[category, index] = true;
            Debug.Log($"First try unlock fallback: unlocked [{category}, {index}] with adjusted threshold {dynamicThresholds[category, index]}");

            SaveProgress();
            return;
        }
    }

    int unlockedThisRound = 0;
    for (int i = 0; i < 4; i++)
    {
        if (!unlockedItems[category, i])
        {
            bool unlockCondition = (category <= 1) 
                ? score <= dynamicThresholds[category, i] 
                : score >= dynamicThresholds[category, i];

            if (unlockCondition)
            {
                unlockedItems[category, i] = true;
                anyUnlocked = true;
                unlockedThisRound++;
                Debug.Log($"Unlocked: [{category}, {i}]");

                if (unlockedThisRound >= 1)
                    break; 
            }
            else
            {
                if (category <= 1)
                {
                    dynamicThresholds[category, i] = Mathf.Min(dynamicThresholds[category, i] + 30, baseThresholds[category, i] * 3);
                }
                else
                {
                    int decreased = Mathf.FloorToInt(dynamicThresholds[category, i] * 0.95f);
                    dynamicThresholds[category, i] = Mathf.Max(decreased, baseThresholds[category, i] / 3);
                }

                Debug.Log($"Threshold updated for [{category}, {i}] to {dynamicThresholds[category, i]}");
            }
        }
    }

    if (anyUnlocked)
        SaveProgress();

    Debug.Log("Unlocking ended");
}



    public bool IsUnlocked(int category, int index)
    {
        return unlockedItems[category, index];
    }

    private void SaveProgress()
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                PlayerPrefs.SetInt($"unlock_{i}_{j}", unlockedItems[i, j] ? 1 : 0);
                PlayerPrefs.SetInt($"threshold_{i}_{j}", dynamicThresholds[i, j]);
            }
        }

        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                unlockedItems[i, j] = PlayerPrefs.GetInt($"unlock_{i}_{j}", 0) == 1;
            }
        }
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Progress reset.");
    }
}
