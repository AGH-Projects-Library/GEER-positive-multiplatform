using UnityEngine;
using TMPro;

public class TopDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chanceText;
    [SerializeField] private TextMeshProUGUI messageText;

    private readonly int[] chancePercentages = new int[]
    {
        100, 
        96,
        91,
        82,
        77,
        71,
        66,
        60,
        52,
        44,
        35,
        28,
        20,
        13,
        8,
        4,
        2 
    };

    private void Start()
    {
        int unlockedCount = CountUnlockedMedals();
        unlockedCount = Mathf.Clamp(unlockedCount, 0, 16);

        if (chanceText != null)
        {
            int chance = chancePercentages[unlockedCount];
            chanceText.text = $"{chance}%";
        }

        if (messageText != null)
        {
            if (unlockedCount == 16)
            {
                messageText.text =
                    @"Congratulations! Test subject number


                    Your are truly best of the best
                    when it comes to your reflexes and
                    memory. Your results placed you at
                    a top 


                    of all the players. Good job!
                    Your test is complete.";
            }
        }
    }

    private int CountUnlockedMedals()
    {
        int count = 0;
        for (int category = 0; category < 4; category++)
        {
            for (int index = 0; index < 4; index++)
            {
                if (PlayerPrefs.GetInt($"unlock_{category}_{index}", 0) == 1)
                {
                    count++;
                }
            }
        }
        return count;
    }
}