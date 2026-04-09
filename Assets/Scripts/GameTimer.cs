using System.Collections;
using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [Tooltip("Total game time in seconds. You can change this freely!")]
    public float gameDuration = 60f;

    [Header("References")]
    public TextMeshProUGUI timerText;
    public EndGameUI endGameUI;
    public ClawGrabMechanic clawMechanic;

    [Header("Timer Colors")]
    public Color normalColor = new Color(1f, 1f, 1f, 1f);
    public Color warningColor = new Color(1f, 0.4f, 0.1f, 1f);
    public float warningThreshold = 10f;

    float timeRemaining;
    bool isRunning = false;
    bool gameEnded = false;
    private GameFlowController flowController;

    void Awake()
    {
        flowController = FindFirstObjectByType<GameFlowController>();
    }

    void Start()
    {
        timeRemaining = gameDuration;
        isRunning = false; // DON'T auto-start — GameFlowController calls StartTimer()
        gameEnded = false;
        RefreshDisplay();
    }

    void Update()
    {
        if (!isRunning || gameEnded) return;
        timeRemaining -= Time.deltaTime;
        if (timeRemaining < 0f) timeRemaining = 0f;
        RefreshDisplay();
        if (timeRemaining <= warningThreshold && timerText != null)
        {
            float pulse = Mathf.Abs(Mathf.Sin(Time.time * 4f));
            timerText.color = Color.Lerp(warningColor, Color.white, pulse * 0.3f);
        }
        // if (timeRemaining <= 0f && !gameEnded)
        //     TriggerEndGame();
    }

    void RefreshDisplay()
    {
        if (timerText == null) return;
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        if (timeRemaining > warningThreshold)
            timerText.color = normalColor;
    }

    void TriggerEndGame()
    {
        gameEnded = true;
        isRunning = false;
        if (clawMechanic != null) clawMechanic.enabled = false;

        // Count prizes grabbed
        int prizeCount = EndGameUI.GetPrizeCount();

        // Notify GameFlowController
        if (flowController != null)
        {
            StartCoroutine(DelayedFlowNotify(1.2f, prizeCount));
        }
        else
        {
            // Fallback: use old EndGameUI directly
            StartCoroutine(DelayedEndScreen(1.2f));
        }
    }

    IEnumerator DelayedFlowNotify(float delay, int prizeCount)
    {
        yield return new WaitForSeconds(delay);
        if (flowController != null)
            flowController.OnGameEnded(prizeCount);
    }

    IEnumerator DelayedEndScreen(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (endGameUI != null) endGameUI.ShowEndGame();
    }

    /// <summary>
    /// Called by GameFlowController to start the timer when game begins.
    /// </summary>
    public void StartTimer()
    {
        timeRemaining = gameDuration;
        gameEnded = false;
        isRunning = true;
        if (timerText != null) timerText.color = normalColor;
        RefreshDisplay();
        Debug.Log($"[Timer] Started! Duration: {gameDuration}s");
    }

    public void ResetTimer()
    {
        timeRemaining = gameDuration;
        gameEnded = false;
        isRunning = false;
        if (timerText != null) timerText.color = normalColor;
        RefreshDisplay();
        if (clawMechanic != null) clawMechanic.enabled = true;
    }

    public void PauseTimer() { isRunning = false; }
    public void ResumeTimer() { if (!gameEnded) isRunning = true; }
    public bool IsGameEnded() { return gameEnded; }
}
