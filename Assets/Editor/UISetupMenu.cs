using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class UISetupMenu 
{
    [MenuItem("Tools/Generate Game UI")]
    public static void GenerateUI()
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

        var w = GameObject.Find("WinAnimationPanel"); if (w) Object.DestroyImmediate(w);
        var t = GameObject.Find("TimerText"); if (t) Object.DestroyImmediate(t);
        var e = GameObject.Find("EndGamePanel"); if (e) Object.DestroyImmediate(e);
        var p = GameObject.Find("PrizeCardPrefab"); if (p) Object.DestroyImmediate(p);

        // Helper to load default UI Sprite
        Sprite defaultUISprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        Sprite backgroundSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");

        // A. Timer UI
        GameObject timerObj = new GameObject("TimerText");
        timerObj.transform.SetParent(canvas.transform, false);
        TextMeshProUGUI timerText = timerObj.AddComponent<TextMeshProUGUI>();
        timerText.text = "01:00";
        timerText.fontSize = 80;
        timerText.fontStyle = FontStyles.Bold;
        timerText.alignment = TextAlignmentOptions.TopRight;
        timerText.color = new Color(1f, 0.95f, 0.8f);
        Outline tOutline = timerObj.AddComponent<Outline>();
        tOutline.effectColor = Color.black;
        tOutline.effectDistance = new Vector2(2, -2);
        RectTransform timerRt = timerObj.GetComponent<RectTransform>();
        timerRt.anchorMin = new Vector2(1, 1);
        timerRt.anchorMax = new Vector2(1, 1);
        timerRt.pivot = new Vector2(1, 1);
        timerRt.anchoredPosition = new Vector2(-50, -50);
        timerRt.sizeDelta = new Vector2(300, 100);

        // B. Win Animation UI
        GameObject winPanelObj = new GameObject("WinAnimationPanel");
        winPanelObj.transform.SetParent(canvas.transform, false);
        Image winPanelBg = winPanelObj.AddComponent<Image>();
        winPanelBg.sprite = backgroundSprite;
        winPanelBg.type = Image.Type.Sliced;
        winPanelBg.color = new Color(0, 0, 0, 0.6f); // Darker for better contrast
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
        congratsText.fontSize = 90;
        congratsText.fontStyle = FontStyles.Bold;
        congratsText.alignment = TextAlignmentOptions.Center;
        congratsText.color = new Color(1f, 0.88f, 0.2f);
        Shadow cShadow = winTextObj.AddComponent<Shadow>();
        cShadow.effectColor = new Color(0, 0, 0, 0.8f);
        cShadow.effectDistance = new Vector2(3, -3);
        RectTransform wTxtRt = winTextObj.GetComponent<RectTransform>();
        wTxtRt.anchorMin = new Vector2(0.5f, 0.5f);
        wTxtRt.anchorMax = new Vector2(0.5f, 0.5f);
        wTxtRt.pivot = new Vector2(0.5f, 0.5f);
        wTxtRt.sizeDelta = new Vector2(1200, 300);
        wTxtRt.anchoredPosition = new Vector2(0, -350);

        // C. End Game UI
        GameObject endPanelObj = new GameObject("EndGamePanel");
        endPanelObj.transform.SetParent(canvas.transform, false);
        Image endPanelBg = endPanelObj.AddComponent<Image>();
        endPanelBg.color = new Color(0.05f, 0.1f, 0.2f, 0.98f);
        RectTransform endRt = endPanelObj.GetComponent<RectTransform>();
        endRt.anchorMin = Vector2.zero;
        endRt.anchorMax = Vector2.one;
        endRt.sizeDelta = Vector2.zero;

        GameObject endTitleObj = new GameObject("Title");
        endTitleObj.transform.SetParent(endPanelObj.transform, false);
        TextMeshProUGUI endTitleTxt = endTitleObj.AddComponent<TextMeshProUGUI>();
        endTitleTxt.text = "EPIC CATCHES!";
        endTitleTxt.fontSize = 110;
        endTitleTxt.fontStyle = FontStyles.Bold;
        endTitleTxt.alignment = TextAlignmentOptions.Center;
        endTitleTxt.color = new Color(1f, 0.85f, 0.1f);
        Shadow eShadow = endTitleObj.AddComponent<Shadow>();
        eShadow.effectColor = Color.black;
        eShadow.effectDistance = new Vector2(4, -4);
        RectTransform eTitleRt = endTitleObj.GetComponent<RectTransform>();
        eTitleRt.anchorMin = new Vector2(0.5f, 1);
        eTitleRt.anchorMax = new Vector2(0.5f, 1);
        eTitleRt.pivot = new Vector2(0.5f, 1);
        eTitleRt.sizeDelta = new Vector2(1200, 200);
        eTitleRt.anchoredPosition = new Vector2(0, -120);

        GameObject prizesGridObj = new GameObject("PrizesGrid");
        prizesGridObj.transform.SetParent(endPanelObj.transform, false);
        GridLayoutGroup grid = prizesGridObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(250, 250);
        grid.spacing = new Vector2(40, 40);
        grid.childAlignment = TextAnchor.MiddleCenter;
        RectTransform eGridRt = prizesGridObj.GetComponent<RectTransform>();
        eGridRt.anchorMin = new Vector2(0.1f, 0.25f);
        eGridRt.anchorMax = new Vector2(0.9f, 0.75f);
        eGridRt.sizeDelta = Vector2.zero;
        eGridRt.anchoredPosition = Vector2.zero;

        GameObject btnObj = new GameObject("PlayAgainBtn");
        btnObj.transform.SetParent(endPanelObj.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.sprite = defaultUISprite;
        btnImg.type = Image.Type.Sliced;
        btnImg.color = new Color(0.15f, 0.7f, 0.35f);
        Button playBtn = btnObj.AddComponent<Button>();
        RectTransform eBtnRt = btnObj.GetComponent<RectTransform>();
        eBtnRt.anchorMin = new Vector2(0.5f, 0);
        eBtnRt.anchorMax = new Vector2(0.5f, 0);
        eBtnRt.pivot = new Vector2(0.5f, 0);
        eBtnRt.sizeDelta = new Vector2(450, 130);
        eBtnRt.anchoredPosition = new Vector2(0, 120);

        GameObject btnTxtObj = new GameObject("Text");
        btnTxtObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI btnTxt = btnTxtObj.AddComponent<TextMeshProUGUI>();
        btnTxt.text = "PLAY AGAIN";
        btnTxt.fontSize = 55;
        btnTxt.fontStyle = FontStyles.Bold;
        btnTxt.alignment = TextAlignmentOptions.Center;
        btnTxt.color = Color.white;
        Shadow btnTxtShad = btnTxtObj.AddComponent<Shadow>();
        btnTxtShad.effectColor = new Color(0,0,0,0.5f);
        btnTxtShad.effectDistance = new Vector2(2,-2);
        RectTransform bTxtRt = btnTxtObj.GetComponent<RectTransform>();
        bTxtRt.anchorMin = Vector2.zero;
        bTxtRt.anchorMax = Vector2.one;
        bTxtRt.sizeDelta = Vector2.zero;

        // D. Create Prize Card Prefab
        GameObject cardObj = new GameObject("PrizeCardPrefab");
        cardObj.SetActive(false); 
        cardObj.transform.SetParent(canvas.transform, false);
        cardObj.transform.localPosition = new Vector3(10000, 10000); 
        Image cardBg = cardObj.AddComponent<Image>();
        cardBg.sprite = defaultUISprite;
        cardBg.type = Image.Type.Sliced;
        cardBg.color = new Color(0.2f, 0.3f, 0.5f, 0.8f);
        RectTransform cardRt = cardObj.GetComponent<RectTransform>();
        cardRt.sizeDelta = new Vector2(250, 250);

        GameObject cardImgObj = new GameObject("Icon");
        cardImgObj.transform.SetParent(cardObj.transform, false);
        Image cardIcon = cardImgObj.AddComponent<Image>();
        cardIcon.preserveAspect = true;
        // Don't draw the icon if sprite missing
        cardIcon.enabled = false;
        RectTransform cImgRt = cardImgObj.GetComponent<RectTransform>();
        cImgRt.anchorMin = new Vector2(0.1f, 0.35f);
        cImgRt.anchorMax = new Vector2(0.9f, 0.9f);
        cImgRt.sizeDelta = Vector2.zero;
        cImgRt.anchoredPosition = Vector2.zero;

        GameObject cardTxtObj = new GameObject("Name");
        cardTxtObj.transform.SetParent(cardObj.transform, false);
        TextMeshProUGUI cardNameTxt = cardTxtObj.AddComponent<TextMeshProUGUI>();
        cardNameTxt.text = "Prize Name";
        cardNameTxt.fontSize = 28;
        cardNameTxt.fontStyle = FontStyles.Bold;
        cardNameTxt.alignment = TextAlignmentOptions.Center;
        cardNameTxt.color = new Color(1f, 0.9f, 0.8f);
        RectTransform cTxtRt = cardTxtObj.GetComponent<RectTransform>();
        cTxtRt.anchorMin = new Vector2(0, 0);
        cTxtRt.anchorMax = new Vector2(1, 0.35f);
        cTxtRt.sizeDelta = Vector2.zero;
        cTxtRt.anchoredPosition = Vector2.zero;

        // E. Connect Components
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
            EditorUtility.SetDirty(mechanic);
        }

        winPanelObj.SetActive(false);
        endPanelObj.SetActive(false);
        
        Debug.Log("Game UI Generated successfully!");
    }
}
