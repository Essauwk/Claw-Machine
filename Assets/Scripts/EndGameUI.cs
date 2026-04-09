using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// End-of-game screen that shows all won prizes and a Play Again button.
/// Keeps track of prizes won during the session.
/// </summary>
public class EndGameUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject endPanel;

    [Header("UI Elements")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;
    public Transform prizesGridParent;    // Grid layout parent for prize icons
    public GameObject prizeIconPrefab;    // Prefab: Image + optional name text
    public Button playAgainButton;

    [Header("References")]
    public GameTimer gameTimer;
    public GameManager gameManager;

    [Header("Animation")]
    public float cardStaggerDelay = 0.15f;

    // Static list so ClawGrabMechanic can register prizes from anywhere
    static List<PrizeRecord> sessionPrizes = new List<PrizeRecord>();

    // Per-prize data
    public struct PrizeRecord
    {
        public string name;
        public Sprite sprite;
        public Vector3 originalWorldPosition;
        public Quaternion originalWorldRotation;
        public GameObject prizeObject;
    }

    void Awake()
    {
        if (endPanel != null) endPanel.SetActive(false);
        if (playAgainButton != null) playAgainButton.onClick.AddListener(OnPlayAgain);
        sessionPrizes.Clear();
    }

    // ─── Called by ClawGrabMechanic when a prize is released ───────────────────
    public static void RegisterPrize(string prizeName, Sprite sprite, Vector3 worldPos, Quaternion worldRot, GameObject prizeObj)
    {
        sessionPrizes.Add(new PrizeRecord
        {
            name = prizeName,
            sprite = sprite,
            originalWorldPosition = worldPos,
            originalWorldRotation = worldRot,
            prizeObject = prizeObj
        });
    }

    public static int GetPrizeCount()
    {
        return sessionPrizes.Count;
    }

    public static void ClearPrizes()
    {
        sessionPrizes.Clear();
    }

    public static List<GameObject> GetWonPrizeObjects()
    {
        List<GameObject> objs = new List<GameObject>();
        foreach (var p in sessionPrizes)
        {
            if (p.prizeObject != null) objs.Add(p.prizeObject);
        }
        return objs;
    }

    // ─── Show the end screen ───────────────────────────────────────────────────
    public void ShowEndGame(int totalPossiblePrizes = -1)
    {
        if (endPanel == null) return;
        endPanel.SetActive(true);

        // Set title
        if (titleText != null)
        {
            if (totalPossiblePrizes > 0 && sessionPrizes.Count >= totalPossiblePrizes)
                titleText.text = "WINNER! You got EVERYTHING!";
            else if (sessionPrizes.Count == 0)
                titleText.text = "Game Over!";
            else if (sessionPrizes.Count == 1)
                titleText.text = "You Won 1 Prize!";
            else
                titleText.text = "You Won " + sessionPrizes.Count + " Prizes!";
        }

        if (subtitleText != null)
        {
            subtitleText.text = sessionPrizes.Count > 0
                ? "Amazing! Here's what you grabbed:"
                : "Better luck next time!";
        }

        // Clear old prize icons
        if (prizesGridParent != null)
        {
            foreach (Transform child in prizesGridParent)
                Destroy(child.gameObject);
        }

        // Spawn prize cards (staggered)
        StartCoroutine(SpawnPrizeCards());
    }

    IEnumerator SpawnPrizeCards()
    {
        for (int i = 0; i < sessionPrizes.Count; i++)
        {
            if (prizeIconPrefab != null && prizesGridParent != null)
            {
                GameObject card = Instantiate(prizeIconPrefab, prizesGridParent);
                // Set sprite
                Image img = card.GetComponentInChildren<Image>();
                if (img != null && sessionPrizes[i].sprite != null)
                    img.sprite = sessionPrizes[i].sprite;

                // Set name label
                TextMeshProUGUI[] texts = card.GetComponentsInChildren<TextMeshProUGUI>();
                foreach (var t in texts)
                    t.text = sessionPrizes[i].name;

                // Pop-in animation
                StartCoroutine(PopIn(card));
            }
            yield return new WaitForSeconds(cardStaggerDelay);
        }
    }

    IEnumerator PopIn(GameObject card)
    {
        RectTransform rt = card.GetComponent<RectTransform>();
        if (rt == null) yield break;
        rt.localScale = Vector3.zero;
        float dur = 0.4f;
        float t2 = 0f;
        while (t2 < 1f)
        {
            t2 += Time.deltaTime / dur;
            rt.localScale = Vector3.one * BounceOut(Mathf.Clamp01(t2));
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    float BounceOut(float t)
    {
        if (t < 1f / 2.75f) return 7.5625f * t * t;
        else if (t < 2f / 2.75f) { t -= 1.5f / 2.75f; return 7.5625f * t * t + 0.75f; }
        else if (t < 2.5f / 2.75f) { t -= 2.25f / 2.75f; return 7.5625f * t * t + 0.9375f; }
        else { t -= 2.625f / 2.75f; return 7.5625f * t * t + 0.984375f; }
    }

    // ─── Play Again ────────────────────────────────────────────────────────────
    void OnPlayAgain()
    {
        // Restore all won prizes to their original positions
        foreach (var rec in sessionPrizes)
        {
            if (rec.prizeObject != null)
            {
                rec.prizeObject.SetActive(true);
                rec.prizeObject.transform.position = rec.originalWorldPosition;
                rec.prizeObject.transform.rotation = rec.originalWorldRotation;
                rec.prizeObject.transform.localScale = Vector3.one;

                Rigidbody rb = rec.prizeObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }

                // Reset PrizeGrabHandler state
                PrizeGrabHandler handler = rec.prizeObject.GetComponent<PrizeGrabHandler>();
                if (handler != null) handler.ResetState();
            }
        }

        // Clear list for new session
        sessionPrizes.Clear();

        // Hide panel
        endPanel.SetActive(false);

        // Use GameManager to reset everything
        if (gameManager != null)
        {
            gameManager.ResetGame();
        }
        else if (gameTimer != null)
        {
            // Fallback if no GameManager
            gameTimer.ResetTimer();
        }
    }
}
