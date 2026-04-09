using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Win animation: the actual 3D prize flies to the center of the screen,
/// spins and scales up with a bounce, shows the prize name below,
/// then fades out and hides.
/// </summary>
public class WinAnimationUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject winPanel;
    public Image      prizeDisplayImage;
    public TextMeshProUGUI prizeNameText;
    public TextMeshProUGUI congratsText;

    [Header("3D Prize Animation")]
    public float flyToCenterDuration = 0.6f;   // time to fly prize to center
    public float prizeSpinSpeed = 360f;         // degrees per second spin
    public float prizeScaleMultiplier = 2.5f;   // how big the prize gets at center
    public float prizeDisplayTime = 2.0f;       // how long to show at center
    public float prizeFlyAwayDuration = 0.5f;   // time to shrink and disappear

    [Header("UI Timing")]
    public float popDuration     = 0.4f;
    public float textFadeDuration = 0.5f;
    public float fadeOutDuration = 0.6f;

    [Tooltip("عدد الثواني للانتظار بعد الأنيميشن وقبل إعادة اللعبة")]
    public float delayBeforeRestart = 2.0f;

    [Header("Text")]
    public string congratsPrefix = "You Won!";
    public Color  congratsColor  = new Color(1f, 0.84f, 0f, 1f);

    [Header("Particles")]
    public bool           enableParticles     = true;
    public ParticleSystem celebrationParticles;

    // ── private ───────────────────────────────────────────────
    private GameTimer gameTimer;
    private ClawGrabMechanic clawGrabMechanic;
    private Camera mainCam;
    private Vector3 prizeNameOriginalScale = Vector3.one;
    private Vector3 winPanelOriginalScale = Vector3.one;

    void Awake()
    {
        if (winPanel != null)
        {
            RectTransform rt = winPanel.GetComponent<RectTransform>();
            if (rt != null) winPanelOriginalScale = rt.localScale;
            winPanel.SetActive(false);
        }
        
        gameTimer = FindFirstObjectByType<GameTimer>();
        clawGrabMechanic = FindFirstObjectByType<ClawGrabMechanic>();
        mainCam = Camera.main;
        if (prizeNameText != null)
            prizeNameOriginalScale = prizeNameText.rectTransform.localScale;
    }

    // ── Public API ────────────────────────────────────────────
    public void ShowWin(string prizeName, Sprite prizeSprite = null, GameObject prize3DObj = null)
    {
        StopAllCoroutines();
        StartCoroutine(WinSequence(prizeName, prizeSprite, prize3DObj));
    }

    public void Hide()
    {
        StopAllCoroutines();
        ResetAndHide();
    }

    // ── Main sequence ─────────────────────────────────────────
    IEnumerator WinSequence(string prizeName, Sprite prizeSprite, GameObject prize3DObj)
    {
        // Pause game timer
        if (gameTimer != null) gameTimer.PauseTimer();

        // ══════════════════════════════════════════════════════
        // STEP 1: Animate the 3D prize to screen center
        // ══════════════════════════════════════════════════════
        if (prize3DObj != null && mainCam != null)
        {
            yield return StartCoroutine(AnimatePrize3D(prize3DObj));
        }

        // ══════════════════════════════════════════════════════
        // STEP 2: Show UI panel with prize name
        // ══════════════════════════════════════════════════════
        winPanel.SetActive(true);

        CanvasGroup cg = winPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = winPanel.AddComponent<CanvasGroup>();
        cg.alpha = 1f;
        cg.blocksRaycasts = true;

        RectTransform panelRT = winPanel.GetComponent<RectTransform>();

        // Set congrats text
        if (congratsText != null)
        {
            congratsText.text  = congratsPrefix;
            congratsText.color = congratsColor;
        }

        // Set prize name immediately visible
        if (prizeNameText != null)
        {
            prizeNameText.text = prizeName;
            Color c = prizeNameText.color; c.a = 0f; prizeNameText.color = c;
        }

        // Hide prize image (we used the 3D object instead)
        if (prizeDisplayImage != null)
        {
            prizeDisplayImage.enabled = false;
        }

        // ── Pop-in panel ──────────────────────────────────
        if (panelRT != null)
        {
            panelRT.localScale = Vector3.zero;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / popDuration;
                float s = EaseOutBack(Mathf.Clamp01(t));
                panelRT.localScale = winPanelOriginalScale * s;
                yield return null;
            }
            panelRT.localScale = winPanelOriginalScale;
        }

        // ── Reveal prize name ─────────────────────────────
        if (prizeNameText != null)
        {
            Color c = prizeNameText.color; c.a = 0f; prizeNameText.color = c;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / textFadeDuration;
                c.a = Mathf.Clamp01(t);
                prizeNameText.color = c;

                if (prizeNameText.rectTransform != null)
                {
                    float s = Mathf.Lerp(0.8f, 1f, Mathf.Clamp01(t));
                    prizeNameText.rectTransform.localScale = prizeNameOriginalScale * s;
                }

                yield return null;
            }
        }

        // ── Particles ─────────────────────────────────────
        if (enableParticles && celebrationParticles != null)
            celebrationParticles.Play();

        // ── Display for a bit ─────────────────────────────
        yield return new WaitForSeconds(prizeDisplayTime);

        // ── Fade out panel ────────────────────────────────
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / fadeOutDuration;
                cg.alpha = 1f - Mathf.Clamp01(t);

                if (panelRT != null)
                    panelRT.localScale = winPanelOriginalScale * Mathf.Lerp(1f, 0.85f, Mathf.Clamp01(t));

                yield return null;
            }
        }

        // ── Cleanup ──────────────────────────────────────
        ResetAndHide();

        // ── Delay before restarting ──────────────────────
        if (delayBeforeRestart > 0)
        {
            yield return new WaitForSeconds(delayBeforeRestart);
        }

        // Restart the game instead of resuming
        GameFlowController flowController = FindFirstObjectByType<GameFlowController>();
        if (flowController != null)
        {
            if (clawGrabMechanic != null) clawGrabMechanic.OnWinAnimationComplete(); // Reset mechanic state
            flowController.RestartToStartScreen();
        }
        else
        {
            if (gameTimer != null) gameTimer.ResumeTimer();
            if (clawGrabMechanic != null) clawGrabMechanic.OnWinAnimationComplete();
        }

        Debug.Log("[WinUI] Animation complete, restarting game.");
    }

    // ══════════════════════════════════════════════════════════
    // 3D Prize Animation: fly to center, spin, bounce, then hide
    // ══════════════════════════════════════════════════════════
    IEnumerator AnimatePrize3D(GameObject prize)
    {
        // Save original state
        Vector3 startPos = prize.transform.position;
        Vector3 startScale = prize.transform.localScale;
        Quaternion startRot = prize.transform.rotation;

        // Calculate center of screen in world space (in front of camera)
        float distFromCam = 5f;
        Vector3 screenCenter = mainCam.ViewportToWorldPoint(new Vector3(0.5f, 0.55f, distFromCam));

        // Target scale (bigger so user can see it clearly)
        Vector3 targetScale = startScale * prizeScaleMultiplier;

        // ── Phase 1: Fly to center with spin & scale up ──────
        float elapsed = 0f;
        while (elapsed < flyToCenterDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flyToCenterDuration);

            // Smooth ease-out curve
            float eased = EaseOutBack(t);

            // Move towards screen center
            prize.transform.position = Vector3.Lerp(startPos, screenCenter, eased);

            // Scale up with bounce
            prize.transform.localScale = Vector3.Lerp(startScale, targetScale, eased);

            // Spin
            prize.transform.Rotate(Vector3.up, prizeSpinSpeed * Time.deltaTime, Space.World);

            yield return null;
        }

        prize.transform.position = screenCenter;
        prize.transform.localScale = targetScale;

        // ── Phase 2: Keep spinning at center for display time ──
        float displayElapsed = 0f;
        while (displayElapsed < prizeDisplayTime * 0.5f)
        {
            displayElapsed += Time.deltaTime;

            // Gentle floating bounce
            float bobY = Mathf.Sin(displayElapsed * 3f) * 0.15f;
            prize.transform.position = screenCenter + Vector3.up * bobY;

            // Continue spinning (slower)
            prize.transform.Rotate(Vector3.up, prizeSpinSpeed * 0.5f * Time.deltaTime, Space.World);

            yield return null;
        }

        // ── Phase 3: Shrink and disappear ─────────────────────
        Vector3 finalPos = prize.transform.position;
        Vector3 finalScale = prize.transform.localScale;
        elapsed = 0f;

        while (elapsed < prizeFlyAwayDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / prizeFlyAwayDuration);

            // Shrink to zero
            float shrink = 1f - t;
            prize.transform.localScale = finalScale * shrink;

            // Spin faster as it disappears
            prize.transform.Rotate(Vector3.up, prizeSpinSpeed * 2f * Time.deltaTime, Space.World);

            // Float up slightly
            prize.transform.position = finalPos + Vector3.up * (t * 1.5f);

            yield return null;
        }

        // Hide the prize
        PrizeGrabHandler handler = prize.GetComponent<PrizeGrabHandler>();
        if (handler != null)
        {
            handler.OnReleased();
        }
        else
        {
            prize.SetActive(false);
        }

        // Reset scale in case it's needed later
        prize.transform.localScale = startScale;
        prize.transform.rotation = startRot;

        Debug.Log($"[WinUI] 3D prize animation complete, prize hidden: {prize.name}");
    }

    // ── Reset everything and hide ─────────────────────────────
    void ResetAndHide()
    {
        if (winPanel == null) return;

        CanvasGroup cg = winPanel.GetComponent<CanvasGroup>();
        if (cg != null) { cg.alpha = 1f; cg.blocksRaycasts = false; }

        RectTransform rt = winPanel.GetComponent<RectTransform>();
        if (rt != null) rt.localScale = winPanelOriginalScale;

        if (prizeNameText != null)
        {
            prizeNameText.rectTransform.localScale = prizeNameOriginalScale;
            Color c = prizeNameText.color; c.a = 1f; prizeNameText.color = c;
        }

        winPanel.SetActive(false);
    }

    // ── Easing: overshoot bounce for pop-in ───────────────────
    float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}
