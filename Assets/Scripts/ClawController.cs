using UnityEngine;

/// <summary>
/// Moves "caple RIGH LEFT" left/right.
/// Limits are treated as OFFSETS relative to the claw's starting position.
/// Joystick slides smoothly tracking the claw.
/// </summary>
public class ClawController : MonoBehaviour
{
    public enum InputType { Mouse, Keyboard }

    [Header("Input Settings")]
    public InputType inputType = InputType.Keyboard;

    [Header("Movement Settings")]
    public float moveSpeed  = 5f;
    public float smoothTime = 0.05f;

    // ── Limits ────────────────────────────────────────────────
    [Header("Movement Limits")]
    public Transform leftLimit;
    public Transform rightLimit;
    public float     limitPadding = 0.05f;

    // ── Joystick ──────────────────────────────────────────────
    [Header("Joystick")]
    public RectTransform joystickRect;
    [Tooltip("Left boundary for joystick sliding")]
    public Transform leftJoystickLimit;
    [Tooltip("Right boundary for joystick sliding")]
    public Transform rightJoystickLimit;
    [Tooltip("Smoothing for joystick movement (higher = slower)")]
    public float joystickSmooth = 0.15f;

    // ── Mouse ─────────────────────────────────────────────────
    [Header("Mouse Settings")]
    public Camera gameCamera;

    // ── private ───────────────────────────────────────────────
    private float   vel;
    private float   targetX;
    private float   startX, startY, startZ;  // localPosition at Start
    private float   minX, maxX;              // clamping range in localPosition space
    private Vector2 joystickOrigin;
    private float   currentJoyOffset;
    private bool    limitsReady;

    void Start()
    {
        // Capture the starting LOCAL position — the claw stays here until input
        Vector3 lp = transform.localPosition;
        startX  = lp.x;
        startY  = lp.y;
        startZ  = lp.z;
        targetX = lp.x;

        AutoFindReferences();
        BuildLimits();

        if (joystickRect != null)
            joystickOrigin = joystickRect.anchoredPosition;

        Debug.Log($"[ClawCtrl] startX={startX:F2}, limits=[{minX:F2}, {maxX:F2}], ready={limitsReady}");
    }

    void Update()
    {
        if (!limitsReady) BuildLimits();

        // Auto-detect input method
        float keyVal = KeyInput();
        if (Mathf.Abs(keyVal) > 0.01f) inputType = InputType.Keyboard;
        else if (Input.GetMouseButton(0) || Input.GetAxis("Mouse X") != 0) inputType = InputType.Mouse;

        if (inputType == InputType.Mouse)
            MouseInput();
        
        Move(keyVal);
        SlideJoystick();
    }

    // ── Auto-find ─────────────────────────────────────────────
    void AutoFindReferences()
    {
        if (leftLimit == null)
        {
            // Try multiple naming variations
            string[] names = { "Left limit new", "Left limit", "left limit new", "left limit" };
            foreach (string n in names)
            {
                GameObject go = GameObject.Find(n);
                if (go != null) { leftLimit = go.transform; break; }
            }
        }
        if (rightLimit == null)
        {
            string[] names = { "right limit new", "right limit", "Right limit new", "Right limit" };
            foreach (string n in names)
            {
                GameObject go = GameObject.Find(n);
                if (go != null) { rightLimit = go.transform; break; }
            }
        }
        if (joystickRect == null)
        {
            GameObject go = GameObject.Find("joyyystickk");
            if (go != null) joystickRect = go.GetComponent<RectTransform>();
        }
        if (leftJoystickLimit == null)
        {
            GameObject go = GameObject.Find("Left limit Joystick");
            if (go != null) leftJoystickLimit = go.transform;
        }
        if (rightJoystickLimit == null)
        {
            string[] names = { "right limit Joystick (1)", "right limit Joystick", "Right limit Joystick" };
            foreach (string n in names)
            {
                GameObject go = GameObject.Find(n);
                if (go != null) { rightJoystickLimit = go.transform; break; }
            }
        }
    }

    // ── Limits (OFFSET from start position) ───────────────────
    void BuildLimits()
    {
        if (leftLimit == null || rightLimit == null) { limitsReady = false; return; }

        // The limit objects are siblings under the same parent (Machine).
        // Their localPosition.x values are treated as OFFSETS from the claw's start.
        // Example: leftLimit.localPos.x = -2.8, rightLimit.localPos.x = 2.9
        //   → claw can move from (startX + -2.8) to (startX + 2.9)
        //   → i.e., from -26.91 to -21.22 (if startX = -24.11)
        float lx = leftLimit.localPosition.x;
        float rx = rightLimit.localPosition.x;

        float lo = Mathf.Min(lx, rx);
        float hi = Mathf.Max(lx, rx);

        minX = startX + lo + limitPadding;
        maxX = startX + hi - limitPadding;

        limitsReady = true;
        Debug.Log($"[ClawCtrl] Limits built: min={minX:F2}, max={maxX:F2}, range={maxX-minX:F2}");
    }

    // ── Input ─────────────────────────────────────────────────
    float KeyInput()
    {
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) return  1f;
        if (Input.GetKey(KeyCode.LeftArrow)  || Input.GetKey(KeyCode.A)) return -1f;
        return 0f;
    }

    float MouseInput()
    {
        if (gameCamera == null) gameCamera = Camera.main;
        if (gameCamera == null) return 0f;
        float norm = (Input.mousePosition.x - Screen.width * 0.5f) / (Screen.width * 0.5f);
        if (limitsReady)
            targetX = Mathf.Lerp(minX, maxX, (norm + 1f) * 0.5f);
        return 0f;
    }

    // ── Movement (localPosition based) ────────────────────────
    void Move(float input)
    {
        if (inputType == InputType.Keyboard && Mathf.Abs(input) > 0.01f)
        {
            targetX += input * moveSpeed * Time.deltaTime;
        }

        if (limitsReady)
            targetX = Mathf.Clamp(targetX, minX, maxX);

        float newX = Mathf.SmoothDamp(transform.localPosition.x, targetX, ref vel, smoothTime);

        if (limitsReady)
            newX = Mathf.Clamp(newX, minX, maxX);

        // Only set position, keep Y and Z locked to start values
        transform.localPosition = new Vector3(newX, startY, startZ);
    }

    // ── Joystick (smoothed slide using limit GameObjects) ─────
    void SlideJoystick()
    {
        if (joystickRect == null || !limitsReady) return;
        if (leftJoystickLimit == null || rightJoystickLimit == null) return;

        float range = maxX - minX;
        if (range < 0.001f) return;

        // 0 = far left, 1 = far right (claw position normalized)
        float t = Mathf.InverseLerp(minX, maxX, transform.localPosition.x);

        // Map to joystick limit world X positions
        float joyLeftX  = leftJoystickLimit.position.x;
        float joyRightX = rightJoystickLimit.position.x;
        float targetWorldX = Mathf.Lerp(joyLeftX, joyRightX, t);

        // Convert to offset from joystick origin
        // joystickRect parent world X gives us the base
        float parentWorldX = joystickRect.parent != null 
            ? joystickRect.parent.position.x 
            : 0f;
        float targetOffset = targetWorldX - parentWorldX - joystickOrigin.x;

        // Smooth the joystick movement so it feels gentle
        currentJoyOffset = Mathf.Lerp(currentJoyOffset, targetOffset, Time.deltaTime / Mathf.Max(joystickSmooth, 0.01f));

        joystickRect.anchoredPosition = new Vector2(
            joystickOrigin.x + currentJoyOffset,
            joystickOrigin.y);
    }

    // ── Gizmos ────────────────────────────────────────────────
    void OnDrawGizmosSelected()
    {
        if (leftLimit  != null) { Gizmos.color = Color.red;   Gizmos.DrawWireSphere(leftLimit.position,  0.15f); }
        if (rightLimit != null) { Gizmos.color = Color.green; Gizmos.DrawWireSphere(rightLimit.position, 0.15f); }
    }
}
