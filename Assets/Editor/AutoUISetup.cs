using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;

// [InitializeOnLoad]
public class AutoUISetup 
{
    static AutoUISetup()
    {
        // Removed auto-execution to prevent wiping user UI edits
        // EditorApplication.delayCall += RunSetup;
    }

    static void RunSetup()
    {

        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("GameCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // Cleanup existing if they are dummy
        var w = GameObject.Find("WinAnimationPanel"); if (w) Object.DestroyImmediate(w);
        var t = GameObject.Find("TimerText"); if (t) Object.DestroyImmediate(t);
        var e = GameObject.Find("EndGamePanel"); if (e) Object.DestroyImmediate(e);
        var p = GameObject.Find("PrizeCardPrefab"); if (p) Object.DestroyImmediate(p);

        // --- A. Timer UI ---
        GameObject timerObj = new GameObject("TimerText");
        timerObj.transform.SetParent(canvas.transform, false);
        TextMeshProUGUI timerText = timerObj.AddComponent<TextMeshProUGUI>();
        timerText.text = "01:00";
        timerText.fontSize = 80;
        timerText.alignment = TextAlignmentOptions.TopRight;
        timerText.color = Color.white;
        timerText.enableWordWrapping = false;
        
        RectTransform timerRt = timerObj.GetComponent<RectTransform>();
        timerRt.anchorMin = new Vector2(1, 1);
        timerRt.anchorMax = new Vector2(1, 1);
        timerRt.pivot = new Vector2(1, 1);
        timerRt.anchoredPosition = new Vector2(-50, -50);
        timerRt.sizeDelta = new Vector2(300, 100);

        // --- B. Win Animation UI ---
        GameObject winPanelObj = new GameObject("WinAnimationPanel");
        winPanelObj.transform.SetParent(canvas.transform, false);
        Image winPanelBg = winPanelObj.AddComponent<Image>();
        winPanelBg.color = new Color(0, 0, 0, 0.4f);
        RectTransform winRt = winPanelObj.GetComponent<RectTransform>();
        winRt.anchorMin = Vector2.zero;
        winRt.anchorMax = Vector2.one;
        winRt.sizeDelta = Vector2.zero;
        winRt.anchoredPosition = Vector2.zero;

        GameObject winImgObj = new GameObject("PrizeImage");
        winImgObj.transform.SetParent(winPanelObj.transform, false);
        Image prizeImg = winImgObj.AddComponent<Image>();
        RectTransform wImgRt = winImgObj.GetComponent<RectTransform>();
        wImgRt.sizeDelta = new Vector2(400, 400);
        wImgRt.anchoredPosition = new Vector2(0, 50);

        GameObject winTextObj = new GameObject("CongratsText");
        winTextObj.transform.SetParent(winPanelObj.transform, false);
        TextMeshProUGUI congratsText = winTextObj.AddComponent<TextMeshProUGUI>();
        congratsText.text = "Congrats! You win\nPrize";
        congratsText.fontSize = 70;
        congratsText.alignment = TextAlignmentOptions.Center;
        congratsText.color = new Color(1f, 0.84f, 0f);
        RectTransform wTxtRt = winTextObj.GetComponent<RectTransform>();
        wTxtRt.anchorMin = new Vector2(0.5f, 0.5f);
        wTxtRt.anchorMax = new Vector2(0.5f, 0.5f);
        wTxtRt.pivot = new Vector2(0.5f, 0.5f);
        wTxtRt.sizeDelta = new Vector2(1000, 300);
        wTxtRt.anchoredPosition = new Vector2(0, -250);

        // --- C. End Game UI ---
        GameObject endPanelObj = new GameObject("EndGamePanel");
        endPanelObj.transform.SetParent(canvas.transform, false);
        Image endPanelBg = endPanelObj.AddComponent<Image>();
        endPanelBg.color = new Color(0, 0.1f, 0.3f, 0.95f);
        RectTransform endRt = endPanelObj.GetComponent<RectTransform>();
        endRt.anchorMin = Vector2.zero;
        endRt.anchorMax = Vector2.one;
        endRt.sizeDelta = Vector2.zero;

        GameObject endTitleObj = new GameObject("Title");
        endTitleObj.transform.SetParent(endPanelObj.transform, false);
        TextMeshProUGUI endTitleTxt = endTitleObj.AddComponent<TextMeshProUGUI>();
        endTitleTxt.text = "You Won X Prizes!";
        endTitleTxt.fontSize = 100;
        endTitleTxt.alignment = TextAlignmentOptions.Center;
        endTitleTxt.color = Color.yellow;
        RectTransform eTitleRt = endTitleObj.GetComponent<RectTransform>();
        eTitleRt.anchorMin = new Vector2(0.5f, 1);
        eTitleRt.anchorMax = new Vector2(0.5f, 1);
        eTitleRt.pivot = new Vector2(0.5f, 1);
        eTitleRt.sizeDelta = new Vector2(1200, 200);
        eTitleRt.anchoredPosition = new Vector2(0, -100);

        GameObject prizesGridObj = new GameObject("PrizesGrid");
        prizesGridObj.transform.SetParent(endPanelObj.transform, false);
        GridLayoutGroup grid = prizesGridObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(300, 300);
        grid.spacing = new Vector2(50, 50);
        grid.childAlignment = TextAnchor.MiddleCenter;
        RectTransform eGridRt = prizesGridObj.GetComponent<RectTransform>();
        eGridRt.anchorMin = new Vector2(0.1f, 0.2f);
        eGridRt.anchorMax = new Vector2(0.9f, 0.7f);
        eGridRt.sizeDelta = Vector2.zero;
        eGridRt.anchoredPosition = Vector2.zero;

        GameObject btnObj = new GameObject("PlayAgainBtn");
        btnObj.transform.SetParent(endPanelObj.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.8f, 0.2f);
        Button playBtn = btnObj.AddComponent<Button>();
        RectTransform eBtnRt = btnObj.GetComponent<RectTransform>();
        eBtnRt.anchorMin = new Vector2(0.5f, 0);
        eBtnRt.anchorMax = new Vector2(0.5f, 0);
        eBtnRt.pivot = new Vector2(0.5f, 0);
        eBtnRt.sizeDelta = new Vector2(400, 120);
        eBtnRt.anchoredPosition = new Vector2(0, 100);

        GameObject btnTxtObj = new GameObject("Text");
        btnTxtObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI btnTxt = btnTxtObj.AddComponent<TextMeshProUGUI>();
        btnTxt.text = "PLAY AGAIN";
        btnTxt.fontSize = 50;
        btnTxt.alignment = TextAlignmentOptions.Center;
        btnTxt.color = Color.white;
        RectTransform bTxtRt = btnTxtObj.GetComponent<RectTransform>();
        bTxtRt.anchorMin = Vector2.zero;
        bTxtRt.anchorMax = Vector2.one;
        bTxtRt.sizeDelta = Vector2.zero;

        // --- D. Create Prize Card Prefab ---
        GameObject cardObj = new GameObject("PrizeCardPrefab");
        cardObj.SetActive(false); 
        cardObj.transform.SetParent(canvas.transform, false);
        cardObj.transform.localPosition = new Vector3(10000, 10000); // Hide it away
        Image cardBg = cardObj.AddComponent<Image>();
        cardBg.color = new Color(1, 1, 1, 0.2f);
        RectTransform cardRt = cardObj.GetComponent<RectTransform>();
        cardRt.sizeDelta = new Vector2(300, 300);

        GameObject cardImgObj = new GameObject("Icon");
        cardImgObj.transform.SetParent(cardObj.transform, false);
        Image cardIcon = cardImgObj.AddComponent<Image>();
        cardIcon.preserveAspect = true;
        RectTransform cImgRt = cardImgObj.GetComponent<RectTransform>();
        cImgRt.anchorMin = new Vector2(0.1f, 0.3f);
        cImgRt.anchorMax = new Vector2(0.9f, 0.9f);
        cImgRt.sizeDelta = Vector2.zero;
        cImgRt.anchoredPosition = Vector2.zero;

        GameObject cardTxtObj = new GameObject("Name");
        cardTxtObj.transform.SetParent(cardObj.transform, false);
        TextMeshProUGUI cardNameTxt = cardTxtObj.AddComponent<TextMeshProUGUI>();
        cardNameTxt.text = "Prize Name";
        cardNameTxt.fontSize = 30;
        cardNameTxt.alignment = TextAlignmentOptions.Center;
        cardNameTxt.color = Color.white;
        RectTransform cTxtRt = cardTxtObj.GetComponent<RectTransform>();
        cTxtRt.anchorMin = new Vector2(0, 0);
        cTxtRt.anchorMax = new Vector2(1, 0.3f);
        cTxtRt.sizeDelta = Vector2.zero;
        cTxtRt.anchoredPosition = Vector2.zero;

        // --- E. Connect Components ---
        var winComponent = canvas.gameObject.GetComponent<WinAnimationUI>();
        if (!winComponent) winComponent = canvas.gameObject.AddComponent<WinAnimationUI>();
        winComponent.winPanel = winPanelObj;
        winComponent.prizeDisplayImage = prizeImg;
        winComponent.congratsText = congratsText;

        var timerComponent = canvas.gameObject.GetComponent<GameTimer>();
        if (!timerComponent) timerComponent = canvas.gameObject.AddComponent<GameTimer>();
        timerComponent.timerText = timerText;

        var endComponent = canvas.gameObject.GetComponent<EndGameUI>();
        if (!endComponent) endComponent = canvas.gameObject.AddComponent<EndGameUI>();
        endComponent.endPanel = endPanelObj;
        endComponent.titleText = endTitleTxt;
        endComponent.prizesGridParent = prizesGridObj.transform;
        endComponent.prizeIconPrefab = cardObj;
        endComponent.playAgainButton = playBtn;

        timerComponent.endGameUI = endComponent;

        ClawGrabMechanic mechanic = Object.FindObjectOfType<ClawGrabMechanic>();
        if (mechanic != null)
        {
            mechanic.winAnimationUI = winComponent;
            timerComponent.clawMechanic = mechanic;
        }

        Debug.Log("[AutoUISetup] Executed UI hierarchy generation!");
        
        // Ensure UI stays hidden until triggered
        winPanelObj.SetActive(false);
        endPanelObj.SetActive(false);
    }
}
#endif
