using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIEnhancer : MonoBehaviour
{
    [Header("UI Elements to Enhance")]
    public GameObject winPanel;
    public GameObject endGamePanel;
    public TextMeshProUGUI congratsText;
    public TextMeshProUGUI prizeNameText;
    public Image panelBackground;
    public Image glowEffect;

    [Header("Colors")]
    public Color goldColor = new Color(1f, 0.84f, 0f, 1f);
    public Color glowColor = new Color(1f, 1f, 0.5f, 0.3f);
    public Gradient rainbowGradient;

    [Header("Effects")]
    public bool enableRainbowText = true;
    public bool enableGlow = true;
    public float glowPulseSpeed = 2f;
    public float textScalePulse = 1.1f;

    private float glowTimer = 0f;
    private Vector3 originalTextScale;

    void Start()
    {
        if (congratsText != null)
            originalTextScale = congratsText.transform.localScale;

        SetupGradient();
    }

    void SetupGradient()
    {
        rainbowGradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[7];
        colorKeys[0] = new GradientColorKey(new Color(1f, 0f, 0f), 0f);      // Red
        colorKeys[1] = new GradientColorKey(new Color(1f, 0.5f, 0f), 0.16f); // Orange
        colorKeys[2] = new GradientColorKey(new Color(1f, 1f, 0f), 0.33f);   // Yellow
        colorKeys[3] = new GradientColorKey(new Color(0f, 1f, 0f), 0.5f);    // Green
        colorKeys[4] = new GradientColorKey(new Color(0f, 0.5f, 1f), 0.66f); // Blue
        colorKeys[5] = new GradientColorKey(new Color(0.5f, 0f, 1f), 0.83f); // Indigo
        colorKeys[6] = new GradientColorKey(new Color(1f, 0f, 1f), 1f);      // Violet

        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(1f, 0f);
        alphaKeys[1] = new GradientAlphaKey(1f, 1f);

        rainbowGradient.SetKeys(colorKeys, alphaKeys);
    }

    void Update()
    {
        if (winPanel != null && winPanel.activeSelf)
        {
            UpdateWinPanelEffects();
        }
    }

    void UpdateWinPanelEffects()
    {
        glowTimer += Time.deltaTime;

        // Glow pulse effect
        if (enableGlow && glowEffect != null)
        {
            float pulse = Mathf.Sin(glowTimer * glowPulseSpeed) * 0.5f + 0.5f;
            Color glowCol = glowColor;
            glowCol.a = pulse * 0.5f;
            glowEffect.color = glowCol;
        }

        // Rainbow text effect
        if (enableRainbowText && congratsText != null)
        {
            float t = Mathf.PingPong(glowTimer * 0.5f, 1f);
            congratsText.color = rainbowGradient.Evaluate(t);
        }

        // Text scale pulse
        if (congratsText != null)
        {
            float scalePulse = Mathf.Sin(glowTimer * 2f) * 0.05f + 1f;
            congratsText.transform.localScale = originalTextScale * scalePulse;
        }
    }

    public void ResetEffects()
    {
        glowTimer = 0f;
        if (congratsText != null)
            congratsText.transform.localScale = originalTextScale;
    }
}
