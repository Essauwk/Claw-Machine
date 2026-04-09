using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Game Components")]
    public ClawGrabMechanic clawGrabMechanic;
    public ClawController clawController;
    public GameTimer gameTimer;
    public WinAnimationUI winAnimationUI;

    private Vector3 clawStartPosition;
    private bool isInitialized = false;

    void Start()
    {
        InitializeGame();
    }

    void InitializeGame()
    {
        if (clawController != null)
        {
            clawStartPosition = clawController.transform.localPosition;
        }
        isInitialized = true;
    }

    public void ResetGame()
    {
        if (!isInitialized) InitializeGame();

        if (clawController != null)
        {
            clawController.transform.localPosition = clawStartPosition;
            clawController.enabled = true;
        }

        if (clawGrabMechanic != null)
        {
            clawGrabMechanic.enabled = false;
            clawGrabMechanic.enabled = true;
        }

        if (gameTimer != null)
        {
            gameTimer.ResetTimer();
        }

        if (winAnimationUI != null)
        {
            winAnimationUI.Hide();
        }

        GameObject[] allPrizes = GameObject.FindGameObjectsWithTag("Prize");
        foreach (GameObject prize in allPrizes)
        {
            PrizeGrabHandler handler = prize.GetComponent<PrizeGrabHandler>();
            if (handler != null)
            {
                handler.ResetState();
            }
        }
    }
}
