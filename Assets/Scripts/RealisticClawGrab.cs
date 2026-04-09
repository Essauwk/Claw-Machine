using UnityEngine;

public class RealisticClawGrab : MonoBehaviour
{
    public enum ClawState { Idle, Descending, Closing, Grabbing, Lifting }
    
    [Header("References")]
    public Transform cable;
    public Transform clawHead;
    public Transform catchPart;
    public Transform attachedRight;
    public Transform attachedLeft;
    public Transform bottomLimit;
    
    [Header("Movement")]
    public float descendSpeed = 2f;
    public float liftSpeed = 1.5f;
    public float closeSpeed = 3f;
    
    [Header("Claw Animation")]
    public float clawOpenAngle = 30f;
    public float clawClosedAngle = 5f;
    
    [Header("Timing")]
    public float closeTime = 0.8f;
    public float grabHoldTime = 0.3f;
    
    private ClawState currentState = ClawState.Idle;
    private Vector3 clawHeadStartPos;
    private Vector3 cableStartScale;
    private float maxDescendDistance = 5f;
    private float currentDescendDistance = 0f;
    private float stateTimer = 0f;
    private float currentClawAngle;
    
    private GameObject leftPrize;
    private GameObject rightPrize;
    private GameObject grabbedPrize;
    
    private ClawController clawController;
    
    void Start()
    {
        clawController = GetComponent<ClawController>();
        currentClawAngle = clawOpenAngle;
        
        if (clawHead != null)
            clawHeadStartPos = clawHead.localPosition;
        if (cable != null)
            cableStartScale = cable.localScale;
            
        Invoke("CalculateMaxDescend", 0.3f);
    }
    
    void CalculateMaxDescend()
    {
        if (bottomLimit != null && clawHead != null)
        {
            maxDescendDistance = Mathf.Abs(clawHead.position.y - bottomLimit.position.y);
            Debug.Log($"[Claw] MaxDescend: {maxDescendDistance}");
        }
    }
    
    void Update()
    {
        HandleInput();
        
        switch (currentState)
        {
            case ClawState.Descending:
                UpdateDescending();
                break;
            case ClawState.Closing:
                UpdateClosing();
                break;
            case ClawState.Grabbing:
                UpdateGrabbing();
                break;
            case ClawState.Lifting:
                UpdateLifting();
                break;
        }
        
        UpdateClawVisuals();
    }
    
    void HandleInput()
    {
        if (currentState == ClawState.Idle && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            StartDescend();
        }
    }
    
    void StartDescend()
    {
        currentState = ClawState.Descending;
        currentDescendDistance = 0f;
        leftPrize = null;
        rightPrize = null;
        grabbedPrize = null;
        currentClawAngle = clawOpenAngle;
        
        if (clawController != null)
            clawController.enabled = false;
            
        Debug.Log("[Claw] Started descending");
    }
    
    void UpdateDescending()
    {
        currentDescendDistance += descendSpeed * Time.deltaTime;
        
        if (currentDescendDistance >= maxDescendDistance)
        {
            currentDescendDistance = maxDescendDistance;
            StartClosing();
        }
        
        MoveClawHead();
        ScaleCable();
    }
    
    void StartClosing()
    {
        currentState = ClawState.Closing;
        stateTimer = 0f;
        Debug.Log("[Claw] Started closing");
    }
    
    void UpdateClosing()
    {
        stateTimer += Time.deltaTime;
        
        // Animate claw closing
        float t = stateTimer / closeTime;
        currentClawAngle = Mathf.Lerp(clawOpenAngle, clawClosedAngle, t);
        
        if (stateTimer >= closeTime)
        {
            // Check if BOTH sides grabbed the same prize
            CheckGrab();
        }
    }
    
    void CheckGrab()
    {
        if (leftPrize != null && rightPrize != null && leftPrize == rightPrize)
        {
            // SUCCESS - both sides have the same prize
            grabbedPrize = leftPrize;
            AttachPrize();
            currentState = ClawState.Grabbing;
            stateTimer = 0f;
            Debug.Log($"[Claw] GRAB SUCCESS: {grabbedPrize.name}");
        }
        else
        {
            // FAIL - start lifting without prize
            Debug.Log($"[Claw] GRAB FAILED: left={leftPrize?.name ?? "none"}, right={rightPrize?.name ?? "none"}");
            currentState = ClawState.Lifting;
        }
    }
    
    void UpdateGrabbing()
    {
        stateTimer += Time.deltaTime;
        
        if (stateTimer >= grabHoldTime)
        {
            currentState = ClawState.Lifting;
            Debug.Log("[Claw] Started lifting with prize");
        }
    }
    
    void UpdateLifting()
    {
        currentDescendDistance -= liftSpeed * Time.deltaTime;
        
        if (currentDescendDistance <= 0f)
        {
            currentDescendDistance = 0f;
            FinishGrab();
        }
        
        MoveClawHead();
        ScaleCable();
    }
    
    void FinishGrab()
    {
        if (clawHead != null)
            clawHead.localPosition = clawHeadStartPos;
        if (cable != null)
            cable.localScale = cableStartScale;
            
        if (grabbedPrize != null)
        {
            ReleasePrize();
        }
        
        currentClawAngle = clawOpenAngle;
        currentState = ClawState.Idle;
        
        if (clawController != null)
            clawController.enabled = true;
            
        Debug.Log("[Claw] Back to idle");
    }
    
    void AttachPrize()
    {
        if (grabbedPrize == null) return;
        
        Rigidbody rb = grabbedPrize.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        
        grabbedPrize.transform.SetParent(clawHead);
        Debug.Log($"[Claw] Attached: {grabbedPrize.name}");
    }
    
    void ReleasePrize()
    {
        if (grabbedPrize == null) return;
        
        grabbedPrize.transform.SetParent(null);
        grabbedPrize.SetActive(false);
        Debug.Log($"[Claw] Released: {grabbedPrize.name}");
        grabbedPrize = null;
    }
    
    void MoveClawHead()
    {
        if (clawHead == null) return;
        Vector3 pos = clawHeadStartPos;
        pos.y += currentDescendDistance;
        clawHead.localPosition = pos;
    }
    
    void ScaleCable()
    {
        if (cable == null || maxDescendDistance <= 0) return;
        Vector3 scale = cableStartScale;
        float factor = 1f + (currentDescendDistance / maxDescendDistance) * 2f;
        scale.y *= factor;
        cable.localScale = scale;
    }
    
    void UpdateClawVisuals()
    {
        // Rotate attached right and left based on currentClawAngle
        if (attachedRight != null)
        {
            Vector3 rot = attachedRight.localEulerAngles;
            rot.z = currentClawAngle;
            attachedRight.localEulerAngles = rot;
        }
        if (attachedLeft != null)
        {
            Vector3 rot = attachedLeft.localEulerAngles;
            rot.z = -currentClawAngle;
            attachedLeft.localEulerAngles = rot;
        }
    }
    
    // Called by ClawSideDetector
    public void OnSideContact(ClawSideDetector.Side side, GameObject prize, bool isEntering)
    {
        // Only register contacts during Closing state
        if (currentState != ClawState.Closing && currentState != ClawState.Descending)
            return;
            
        if (side == ClawSideDetector.Side.Left)
        {
            leftPrize = isEntering ? prize : null;
            Debug.Log($"[Claw] Left contact: {(isEntering ? prize.name : "none")}");
        }
        else
        {
            rightPrize = isEntering ? prize : null;
            Debug.Log($"[Claw] Right contact: {(isEntering ? prize.name : "none")}");
        }
    }
    
    public ClawState GetCurrentState()
    {
        return currentState;
    }
    
    void OnDrawGizmosSelected()
    {
        if (bottomLimit != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(bottomLimit.position, 0.3f);
        }
    }
}
