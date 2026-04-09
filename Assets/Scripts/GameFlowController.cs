using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class GameFlowController : MonoBehaviour
{
    public enum FlowState { StartScreen, Loading, PrizeDrop, Playing, EndScreen, Restarting }
    public enum PrizeMode { Unlimited, Limited }

    [Header("Start Screen")]
    public GameObject startPanel;
    public RawImage hoverLoadImage;
    public float loadDuration = 2f;

    [Header("Loading Colors")]
    public Color loadIdleColor = new Color(1f, 1f, 1f, 0.6f);
    public Color loadFilledColor = new Color(0.2f, 1f, 0.4f, 1f);

    [Header("Gameplay References")]
    public Transform prizesContainer;
    public GameTimer gameTimer;
    public ClawGrabMechanic clawMechanic;
    public ClawController clawController;
    public WinAnimationUI winAnimationUI;
    public TextMeshProUGUI timerText;

    [Header("UI Elements")]
    public GameObject bgObject;
    public GameObject logoObject;
    public GameObject bgbgObject;
    public GameObject joyBgObject;

    [Header("End Screen")]
    public EndGameUI endGameUI;
    public float endScreenDuration = 5f;

    [Header("Prize Mode")]
    public PrizeMode prizeMode = PrizeMode.Unlimited;

    [Header("Prize Drop Animation")]
    public float prizeDropHeight = 800f;
    public float prizeDropDuration = 0.8f;
    public float prizeDropStagger = 0.12f;

    private FlowState currentState = FlowState.StartScreen;
    private float loadProgress = 0f;

    private struct PrizeData
    {
        public GameObject obj;
        public Vector3 originalPos;
        public Quaternion originalRot;
        public Vector3 originalScale;
    }
    private List<PrizeData> prizeDataList = new List<PrizeData>();
    private Vector3 clawStartPos;

    void Start()
    {
        if (clawController != null)
            clawStartPos = clawController.transform.localPosition;

        StorePrizeData();
        EnterStartScreen();
    }

    void Update()
    {
        if (currentState == FlowState.StartScreen || currentState == FlowState.Loading)
            UpdateLoading();
        else if (currentState == FlowState.Playing)
            CheckForEarlyWin();
    }

    void CheckForEarlyWin()
    {
        int totalAvailable = GetAvailablePrizeCount();
        if (totalAvailable > 0 && EndGameUI.GetPrizeCount() >= totalAvailable)
        {
            Debug.Log("[Flow] All available prizes collected!");
            if (gameTimer != null) gameTimer.ResetTimer();
            OnGameEnded(EndGameUI.GetPrizeCount());
        }
    }

    void EnterStartScreen()
    {
        currentState = FlowState.StartScreen;
        loadProgress = 0f;

        if (startPanel != null) startPanel.SetActive(true);
        if (bgObject != null) bgObject.SetActive(true);
        if (logoObject != null) logoObject.SetActive(true);
        if (bgbgObject != null) bgbgObject.SetActive(true);
        if (joyBgObject != null) joyBgObject.SetActive(true);

        if (prizesContainer != null) prizesContainer.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);

        if (clawMechanic != null) clawMechanic.enabled = false;
        if (clawController != null) clawController.enabled = false;

        if (hoverLoadImage != null)
            hoverLoadImage.color = loadIdleColor;

        Debug.Log("[Flow] Entered StartScreen");
    }

    void UpdateLoading()
    {
        if (hoverLoadImage == null) return;

        bool mouseOver = IsMouseOverUI(hoverLoadImage.gameObject);

        if (mouseOver)
        {
            if (currentState == FlowState.StartScreen)
                currentState = FlowState.Loading;

            loadProgress += Time.deltaTime / loadDuration;
            loadProgress = Mathf.Clamp01(loadProgress);
            hoverLoadImage.color = Color.Lerp(loadIdleColor, loadFilledColor, loadProgress);

            if (loadProgress >= 1f)
            {
                Debug.Log("[Flow] Loading complete!");
                StartCoroutine(TransitionToPrizeDrop());
            }
        }
        else
        {
            if (loadProgress > 0f)
            {
                loadProgress -= Time.deltaTime * 2f;
                loadProgress = Mathf.Max(0f, loadProgress);
                hoverLoadImage.color = Color.Lerp(loadIdleColor, loadFilledColor, loadProgress);

                if (loadProgress <= 0f)
                    currentState = FlowState.StartScreen;
            }
        }
    }

    bool IsMouseOverUI(GameObject target)
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == target)
                return true;
        }
        return false;
    }

    IEnumerator TransitionToPrizeDrop()
    {
        currentState = FlowState.PrizeDrop;

        if (startPanel != null) startPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(true);
        if (prizesContainer != null) prizesContainer.gameObject.SetActive(true);

        RestoreAllPrizes();

        foreach (var data in prizeDataList)
        {
            if (data.obj == null) continue;

            // Limited mode: skip depleted prizes
            if (prizeMode == PrizeMode.Limited)
            {
                PrizeGrabHandler h = data.obj.GetComponent<PrizeGrabHandler>();
                if (h != null && !h.IsAvailable())
                {
                    data.obj.SetActive(false);
                    continue;
                }
            }

            Vector3 highPos = data.originalPos;
            highPos.y += prizeDropHeight;
            data.obj.transform.position = highPos;
            data.obj.SetActive(true);
        }

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < prizeDataList.Count; i++)
        {
            if (prizeDataList[i].obj == null) continue;
            if (!prizeDataList[i].obj.activeSelf) continue; // skip hidden (depleted) prizes
            StartCoroutine(DropPrize(prizeDataList[i]));
            yield return new WaitForSeconds(prizeDropStagger);
        }

        yield return new WaitForSeconds(prizeDropDuration);

        EnterPlaying();
    }

    IEnumerator DropPrize(PrizeData data)
    {
        if (data.obj == null) yield break;

        Vector3 startPos = data.obj.transform.position;
        Vector3 targetPos = data.originalPos;
        float elapsed = 0f;

        while (elapsed < prizeDropDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / prizeDropDuration);
            float eased = SmoothLanding(t);
            data.obj.transform.position = Vector3.LerpUnclamped(startPos, targetPos, eased);
            yield return null;
        }

        data.obj.transform.position = targetPos;
    }

    void EnterPlaying()
    {
        currentState = FlowState.Playing;

        if (clawMechanic != null) clawMechanic.enabled = true;
        if (clawController != null) clawController.enabled = true;
        if (gameTimer != null) gameTimer.StartTimer();

        Debug.Log("[Flow] Game started!");
    }

    public void OnGameEnded(int prizeCount)
    {
        if (currentState != FlowState.Playing) return;
        currentState = FlowState.EndScreen;

        Debug.Log("[Flow] Game ended! Prizes: " + prizeCount);

        if (endGameUI != null) endGameUI.ShowEndGame(GetAvailablePrizeCount());

        StartCoroutine(AutoRestart());
    }

    IEnumerator AutoRestart()
    {
        currentState = FlowState.Restarting;

        yield return new WaitForSeconds(endScreenDuration);

        Debug.Log("[Flow] Auto-restarting...");

        if (endGameUI != null && endGameUI.endPanel != null)
            endGameUI.endPanel.SetActive(false);

        FullReset();
        EnterStartScreen();
    }

    public void RestartToStartScreen()
    {
        StopAllCoroutines();
        if (endGameUI != null && endGameUI.endPanel != null)
            endGameUI.endPanel.SetActive(false);
            
        FullReset();
        EnterStartScreen();
    }

    void FullReset()
    {
        RestoreAllPrizes();
        EndGameUI.ClearPrizes();

        if (clawController != null)
        {
            clawController.transform.localPosition = clawStartPos;
            clawController.enabled = false;
        }

        if (clawMechanic != null)
        {
            clawMechanic.enabled = true;
            clawMechanic.enabled = false;
        }

        if (gameTimer != null) gameTimer.ResetTimer();
        if (winAnimationUI != null) winAnimationUI.Hide();

        Debug.Log("[Flow] Full reset complete");
    }

    void RestoreAllPrizes()
    {
        foreach (var data in prizeDataList)
        {
            if (data.obj == null) continue;

            // Limited mode: keep depleted prizes hidden
            if (prizeMode == PrizeMode.Limited)
            {
                PrizeGrabHandler h = data.obj.GetComponent<PrizeGrabHandler>();
                if (h != null && !h.IsAvailable())
                {
                    data.obj.SetActive(false);
                    continue;
                }
            }

            data.obj.SetActive(true);
            data.obj.transform.position = data.originalPos;
            data.obj.transform.rotation = data.originalRot;
            data.obj.transform.localScale = data.originalScale;

            Rigidbody rb = data.obj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            PrizeGrabHandler handler = data.obj.GetComponent<PrizeGrabHandler>();
            if (handler != null) handler.ResetState();
        }
    }

    void StorePrizeData()
    {
        prizeDataList.Clear();
        if (prizesContainer == null) return;

        foreach (Transform child in prizesContainer)
        {
            prizeDataList.Add(new PrizeData
            {
                obj = child.gameObject,
                originalPos = child.position,
                originalRot = child.rotation,
                originalScale = child.localScale
            });
        }

        Debug.Log("[Flow] Stored " + prizeDataList.Count + " prizes");
    }

    float SmoothLanding(float t)
    {
        float f = t - 1f;
        return f * f * f + 1f;
    }

    /// <summary>In Unlimited mode returns all prizes. In Limited mode returns only prizes with quantity > 0.</summary>
    int GetAvailablePrizeCount()
    {
        if (prizeMode == PrizeMode.Unlimited)
            return prizeDataList.Count;

        int count = 0;
        foreach (var data in prizeDataList)
        {
            if (data.obj == null) continue;
            PrizeGrabHandler handler = data.obj.GetComponent<PrizeGrabHandler>();
            if (handler == null || handler.IsAvailable())
                count++;
        }
        return count;
    }
}
