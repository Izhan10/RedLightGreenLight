using UnityEngine;
using TMPro; // Assuming TextMeshPro, but will use standard UI if not available or fall back to finding standard Text
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] GameObject winScreen;
    [SerializeField] GameObject gameOverScreen;
    [SerializeField] Text timerText;

    void OnEnable()
    {
        EventManager.Instance.Subscribe("PlayerWon", OnPlayerWon);
        EventManager.Instance.Subscribe("TimerExpired", OnTimerExpired);
        EventManager.Instance.Subscribe("TimeUpdated", OnTimeUpdated);
        
        if (winScreen != null) winScreen.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
    }

    void OnDisable()
    {
        EventManager.Instance.Unsubscribe("PlayerWon", OnPlayerWon);
        EventManager.Instance.Unsubscribe("TimerExpired", OnTimerExpired);
        EventManager.Instance.Unsubscribe("TimeUpdated", OnTimeUpdated);
    }

    void OnTimeUpdated(object data)
    {
        if (timerText != null && data is float timeRemaining)
        {
            // Format time as 00:00
            int minutes = Mathf.FloorToInt(timeRemaining / 60F);
            int seconds = Mathf.FloorToInt(timeRemaining % 60F);
            timerText.text = $"{minutes:00}:{seconds:00}";
            
            // Optional: Turn red if low time
            if (timeRemaining <= 10f) timerText.color = Color.red;
            else timerText.color = Color.white;
        }
    }

    void OnPlayerWon(object data)
    {
        ShowWinScreen();
    }

    void OnTimerExpired(object data)
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
            Debug.Log("[GameUI] Time Expired - Game Over Screen Activated");
        }
        else
        {
             Debug.Log("[GameUI] Game Over (Time Expired)");
        }
    }

    void ShowWinScreen()
    {
        if (gameOverScreen != null && gameOverScreen.activeSelf) return; // Don't show win if already lost

        if (winScreen != null)
        {
            winScreen.SetActive(true);
            Debug.Log("[GameUI] Win Screen Activated");
        }
        else
        {
            Debug.LogWarning("[GameUI] Win Screen GameObject is not assigned!");
        }
    }
}
