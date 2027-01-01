using System;
using TMPro;
using UnityEngine;

// Panel of the pause menu with the data of the current run
public class PauseRunInfo : MonoBehaviour
{
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text seedText;

    // The time doesn't advance while paused, so writing it once is enough
    private void Start()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            gameObject.SetActive(false);
            return;
        }

        TimeSpan time = TimeSpan.FromSeconds(gameManager.runManager.PlayTime);
        timeText.text = time.TotalHours >= 1
            ? $"TIME {(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
            : $"TIME {time.Minutes:00}:{time.Seconds:00}";
        seedText.text = $"SEED {gameManager.runManager.Seed}";
    }
}
