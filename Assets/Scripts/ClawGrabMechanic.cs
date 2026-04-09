using UnityEngine;
using System.Collections.Generic;

public class ClawGrabMechanic : MonoBehaviour
{
    public enum GrabState { Idle, Descending, Closing, Grabbing, Opening, Ascending, ShowingWin }
    
    [Header("References")]
    public Transform cable;
    public Transform line;
    public Transform catchPart;   // drag "Catch part" here - LINE will track its Y
    public Transform clawHead;
    public Transform clawTip;
    public Transform bottomLimit;
    public Transform[] clawFingers;
    
    [Header("Grab Positioning")]
    [Tooltip("If set, the prize will snap and lock to this position exactly instead of hanging.")]
    public Transform grabReferencePoint;
    
    [Tooltip("Small Y lift (in Unity units) applied on top of the grab reference point. 0.02 ≈ 2 cm.")]
    public float cableYOffset = 0.02f;
    
    [Tooltip("Speed at which the prize snaps to cable center during ascent.")]
    public float prizeCenterSnapSpeed = 20f;
    
    [Header("Claw Parts (for Z ordering)")]
    public float prizeZOffset = 0.8f; // How far behind claw parts the prize should be
    
    [Header("Movement")]
    public float descendSpeed = 2f;
    public float ascendSpeed = 1.5f;
    
    [Header("Claw Animation")]
    public float clawOpenAngle = 30f;
    public float clawClosedAngle = 5f;
    public float clawAnimSpeed = 5f;
    public float closeDuration = 0.6f;
    public float openDuration = 0.4f;
    public float grabHoldTime = 0.3f;
    
    [Header("Detection")]
    public float grabRadius = 1.5f;
    public string prizeTag = "Prize";

    [Header("UI")]
    public WinAnimationUI winAnimationUI;

    private GrabState currentState = GrabState.Idle;
    private Vector3 clawHeadStartLocalPos;
    private Vector3 cableStartLocalScale;
    private float cableStartY;
    private Vector3 lineStartWorldPos;
    private Vector3 lineStartLocalPos;
    private Vector3 lineStartLocalScale;
    private float initialLineDist;
    private float maxDescendDistance = 5f;
    private float currentDescendDistance = 0f;
    private float stateTimer = 0f;
    private float currentClawAngle = 0f;
    private GameObject grabbedPrize = null;
    private ClawController clawController;
    private Vector3[] fingerStartRotations;
    private bool hasTouchedPrizeDuringDescent = false;
    private List<GameObject> touchedPrizes = new List<GameObject>();
    
    [Header("Prize Lift After Grab")]
    [Tooltip("How many units to lift the prize on Y when grabbed. 0.02 = 2 cm. Adjust freely!")]
    public float prizeGrabLiftY = 0.02f;
    
    void Start()
    {
        clawController = GetComponent<ClawController>();
        currentClawAngle = 0f; // Start at 0 (no extra rotation)

        if (line == null)
        {
            Transform autoLine = transform.Find("LINE");
            if (autoLine != null)
                line = autoLine;
        }
        
        if (clawHead != null)
            clawHeadStartLocalPos = clawHead.localPosition;
        if (cable != null)
        {
            cableStartLocalScale = cable.localScale;
            cableStartY = cable.position.y;
        }
        if (line != null)
        {
            lineStartWorldPos = line.position;
            lineStartLocalPos = line.localPosition;
            lineStartLocalScale = line.localScale;
            if (catchPart != null)
                initialLineDist = Mathf.Abs(line.position.y - catchPart.position.y);
        }
        
        // Store original rotations of fingers
        if (clawFingers != null && clawFingers.Length > 0)
        {
            fingerStartRotations = new Vector3[clawFingers.Length];
            for (int i = 0; i < clawFingers.Length; i++)
            {
                if (clawFingers[i] != null)
                    fingerStartRotations[i] = clawFingers[i].localEulerAngles;
            }
        }
            
        Invoke("LateInit", 0.3f);
    }
    
    void LateInit()
    {
        if (bottomLimit != null && clawHead != null)
        {
            maxDescendDistance = Mathf.Abs(clawHead.position.y - bottomLimit.position.y);
            Debug.Log($"[Claw] Init: clawHead.y={clawHead.position.y}, limit.y={bottomLimit.position.y}, maxDist={maxDescendDistance}");
        }
    }
    
    void Update()
    {
        HandleInput();
        
        switch (currentState)
        {
            case GrabState.Descending:
                UpdateDescending();
                break;
            case GrabState.Closing:
                UpdateClosing();
                break;
            case GrabState.Grabbing:
                UpdateGrabbing();
                break;
            // Opening state removed - no opening animation
            case GrabState.Ascending:
                UpdateAscending();
                break;
        }
        
        TrackLine();
        UpdateClawAnimation();
        KeepPrizesBehindClaw();
    }
    
    // Keep ALL prizes behind the claw parts at all times
    void KeepPrizesBehindClaw()
    {
        if (catchPart == null) return;
        
        // Get target Z position (behind catch part)
        float targetZ = catchPart.position.z + prizeZOffset;
        
        // Find all prizes and keep them behind
        GameObject[] prizes = GameObject.FindGameObjectsWithTag(prizeTag);
        foreach (GameObject prize in prizes)
        {
            Vector3 pos = prize.transform.position;
            if (pos.z < targetZ)
            {
                pos.z = targetZ;
                prize.transform.position = pos;
            }
        }
    }
    
    void HandleInput()
    {
        if (currentState == GrabState.Idle && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            StartGrab();
        }
    }
    
    void StartGrab()
    {
        currentState = GrabState.Descending;
        currentDescendDistance = 0f;
        grabbedPrize = null;
        hasTouchedPrizeDuringDescent = false;
        touchedPrizes.Clear();
        currentClawAngle = 0f; // Stay in original position (not opening)
        
        if (clawController != null)
            clawController.enabled = false;
            
        Debug.Log("[Claw] Started descending");
    }
    
    void UpdateDescending()
    {
        currentDescendDistance += descendSpeed * Time.deltaTime;
        
        // If prize detected, start closing immediately (don't wait for bottom)
        if (hasTouchedPrizeDuringDescent)
        {
            currentState = GrabState.Closing;
            stateTimer = 0f;
            Debug.Log($"[Claw] Prize touched during descent, starting to close");
            MoveHead();
            ScaleCable();
            return;
        }
        
        // Reached bottom → start closing
        if (currentDescendDistance >= maxDescendDistance)
        {
            currentDescendDistance = maxDescendDistance;
            currentState = GrabState.Closing;
            stateTimer = 0f;
            Debug.Log("[Claw] Reached bottom, starting to close");
        }
        
        MoveHead();
        ScaleCable();
    }
    
    void UpdateClosing()
    {
        stateTimer += Time.deltaTime;
        float t = stateTimer / closeDuration;
        // Negative angle to close inward
        currentClawAngle = Mathf.Lerp(0f, -clawClosedAngle, t);
        
        if (stateTimer >= closeDuration)
        {
            // At the end of closing, we assess what we ACTUALLY grabbed (closest to center)
            grabbedPrize = DetectBestPrize();
            
            // Check if we grabbed a prize
            if (grabbedPrize != null)
            {
                // SUCCESS - got a prize, hold it
                currentState = GrabState.Grabbing;
                stateTimer = 0f;
                AttachPrize();
                Debug.Log($"[Claw] Closed on best prize: {grabbedPrize.name}");
            }
            else
            {
                // FAILED - no prize, stay closed briefly then ascend
                currentClawAngle = -clawClosedAngle;
                currentState = GrabState.Ascending;
                Debug.Log("[Claw] Closed on empty, ascending");
            }
        }
    }
    
    void UpdateGrabbing()
    {
        stateTimer += Time.deltaTime;
        currentClawAngle = -clawClosedAngle; // Stay closed (negative)
        
        SmoothCenterPrize(); // Make it visually slide into the claw
        
        if (stateTimer >= grabHoldTime)
        {
            currentState = GrabState.Ascending;
            Debug.Log("[Claw] Started ascending with prize");
        }
    }
    
    void UpdateOpening()
    {
        stateTimer += Time.deltaTime;
        float t = stateTimer / openDuration;
        currentClawAngle = Mathf.Lerp(clawClosedAngle, 0f, t);
        
        if (stateTimer >= openDuration)
        {
            currentClawAngle = 0f; // Back to original
            currentState = GrabState.Ascending;
            Debug.Log("[Claw] Opened, ascending empty");
        }
    }
    
    void UpdateAscending()
    {
        // Keep closed if has prize
        if (grabbedPrize != null)
            currentClawAngle = -clawClosedAngle;
        
        float prevDistance = currentDescendDistance;
        currentDescendDistance -= ascendSpeed * Time.deltaTime;
        
        // Move prize up with claw
        if (grabbedPrize != null)
        {
            float deltaY = (prevDistance - currentDescendDistance);
            Vector3 prizePos = grabbedPrize.transform.position;
            prizePos.y += deltaY;
            grabbedPrize.transform.position = prizePos;
            
            SmoothCenterPrize();
        }
        
        if (currentDescendDistance <= 0f)
        {
            currentDescendDistance = 0f;
            
            if (clawHead != null)
                clawHead.localPosition = clawHeadStartLocalPos;
            if (cable != null)
                cable.localScale = cableStartLocalScale;
                
            currentClawAngle = 0f; // Back to normal position
            
            if (grabbedPrize != null)
            {
                // Hide prize FIRST, then show win animation
                ReleasePrize();
                // Block input until win animation finishes
                currentState = GrabState.ShowingWin;
                Debug.Log("[Claw] Prize released, showing win animation (input blocked)");
            }
            else
            {
                // No prize — go back to idle immediately
                currentState = GrabState.Idle;
                if (clawController != null)
                    clawController.enabled = true;
                Debug.Log("[Claw] Back to idle (no prize)");
            }
        }
        else
        {
            MoveHead();
            ScaleCable();
        }
    }
    
    GameObject DetectBestPrize()
    {
        Transform detectPoint = catchPart != null ? catchPart : (clawTip != null ? clawTip : clawHead);
        if (detectPoint == null || touchedPrizes.Count == 0) return null;
        
        Vector3 detectPos = detectPoint.position;
        GameObject bestPrize = null;
        float minDistance = float.MaxValue;
        
        foreach (GameObject hitPrize in touchedPrizes)
        {
            if (hitPrize == null || !hitPrize.activeInHierarchy) continue;
            
            // Calculate distance to Catch part Center
            float dist = Vector3.Distance(detectPos, hitPrize.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                bestPrize = hitPrize;
            }
        }
        
        if (bestPrize != null)
        {
            Debug.Log($"[Claw] Best closest prize selected: {bestPrize.name} at dist={minDistance}");
            
            // Mark it as grabbed to prevent other detectors from ignoring further interactions if logic relied on it
            PrizeGrabHandler handler = bestPrize.GetComponent<PrizeGrabHandler>();
            if (handler != null)
                handler.OnGrabbed(catchPart);
        }
        
        return bestPrize;
    }
    
    void AttachPrize()
    {
        if (grabbedPrize == null) return;
        
        Rigidbody rb = grabbedPrize.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        
        // One-time visual lift: nudge the prize up by ~2 cm so it sits
        // centred inside the cable fingers rather than hanging at the bottom.
        Vector3 pos = grabbedPrize.transform.position;
        pos.y += prizeGrabLiftY;
        grabbedPrize.transform.position = pos;
        
        Debug.Log($"[Claw] Attached, starting smooth center: {grabbedPrize.name}");
    }
    
    void SmoothCenterPrize()
    {
        if (grabbedPrize == null) return;
        
        if (grabReferencePoint != null)
        {
            // Lock onto the exact reference point in XYZ during Grabbing
            grabbedPrize.transform.position = Vector3.Lerp(
                grabbedPrize.transform.position, 
                grabReferencePoint.position, 
                Time.deltaTime * 25f // Much faster lerp to snap it before ascending
            );
        }
        else
        {
            if (cable == null) return;
            Vector3 prizePos = grabbedPrize.transform.position;
            float targetX = cable.position.x;
            float targetZ = cable.position.z + 0.5f;
            
            prizePos.x = Mathf.Lerp(prizePos.x, targetX, Time.deltaTime * 12f);
            prizePos.z = Mathf.Lerp(prizePos.z, targetZ, Time.deltaTime * 12f);
            
            grabbedPrize.transform.position = prizePos;
        }
    }
    
    /// <summary>
    /// During ascent: snaps the grabbed prize to the cable's XZ centre
    /// and lifts it slightly above the cable pivot by cableYOffset.
    /// Keeps the prize centred on the cable as it moves left/right.
    /// </summary>
    void SnapPrizeToCable()
    {
        if (grabbedPrize == null || cable == null) return;

        // Target: cable world position + small upward nudge + z offset
        Vector3 target = cable.position;
        target.y += cableYOffset;
        target.z = cable.position.z + prizeZOffset;

        // Smooth snap every frame — fast enough that it never lags during lateral moves
        grabbedPrize.transform.position = Vector3.Lerp(
            grabbedPrize.transform.position,
            target,
            Time.deltaTime * prizeCenterSnapSpeed
        );
    }
    
    void ReleasePrize()
    {
        if (grabbedPrize == null) return;
        
        // Find Sprite if available (fallback)
        Sprite prizeSprite = null;
        SpriteRenderer sr = grabbedPrize.GetComponentInChildren<SpriteRenderer>();
        if (sr != null) prizeSprite = sr.sprite;
        
        // Find initial transform for EndGame resets
        Vector3 initialPos = grabbedPrize.transform.position;
        Quaternion initialRot = grabbedPrize.transform.rotation;
        
        PrizeGrabHandler handler = grabbedPrize.GetComponent<PrizeGrabHandler>();
        if (handler != null)
        {
            initialPos = handler.initialWorldPosition;
            initialRot = handler.initialWorldRotation;
        }

        EndGameUI.RegisterPrize(grabbedPrize.name, prizeSprite, initialPos, initialRot, grabbedPrize);
        
        // Decrement prize quantity (tracked for Limited mode)
        if (handler != null)
            handler.DecrementQuantity();

        string prizeName = grabbedPrize.name;
        
        Debug.Log($"[Claw] Released, starting win animation with 3D prize: {prizeName}");
        
        // Show Win Animation with the ACTUAL 3D prize object (don't hide it yet!)
        if (winAnimationUI != null)
        {
            winAnimationUI.ShowWin(prizeName, prizeSprite, grabbedPrize);
        }
        else
        {
            // No animation UI — hide and go straight to idle
            if (handler != null) handler.OnReleased();
            else grabbedPrize.SetActive(false);
            OnWinAnimationComplete();
        }
        
        grabbedPrize = null;
    }
    
    void MoveHead()
    {
        if (clawHead == null) return;
        Vector3 pos = clawHeadStartLocalPos;
        
        // Check if we need to go down (negative) or up (positive) in local space
        // by comparing world positions
        if (bottomLimit != null)
        {
            float targetWorldY = bottomLimit.position.y;
            float startWorldY = clawHead.parent != null ? 
                clawHead.parent.TransformPoint(clawHeadStartLocalPos).y : clawHeadStartLocalPos.y;
            
            // If target is below start, we need to decrease local Y (or increase depending on parent rotation)
            float direction = (targetWorldY < startWorldY) ? 1f : -1f;
            pos.y = clawHeadStartLocalPos.y + (currentDescendDistance * direction);
        }
        else
        {
            pos.y += currentDescendDistance;
        }
        
        clawHead.localPosition = pos;
    }
    
    void ScaleCable()
    {
        if (maxDescendDistance <= 0) return;
        float factor = 1f + (currentDescendDistance / maxDescendDistance) * 2f;
        
        // Scale cable
        if (cable != null)
        {
            Vector3 scale = cableStartLocalScale;
            scale.y *= factor;
            cable.localScale = scale;
        }
        
        // LINE tracking is handled by TrackLine() - nothing here
    }
    // LINE tracks cable's Y movement using LOCAL position (X follows parent automatically)
    void TrackLine()
    {
        if (line == null || cable == null) return;

        // Calculate how much cable moved from its start Y position
        float cableDeltaY = cable.position.y - cableStartY;
        
        // Use LOCAL position - X/Z stay at original local values, only adjust local Y
        // Invert the delta (negative) because LINE rotation changed
        Vector3 localPos = lineStartLocalPos;
        localPos.y -= cableDeltaY;
        line.localPosition = localPos;

        // Stretch Y scale only if catchPart is assigned
        if (catchPart != null && initialLineDist > 0)
        {
            float currentDist = Mathf.Abs(line.position.y - catchPart.position.y);
            float stretchFactor = currentDist / initialLineDist;
            Vector3 newScale = lineStartLocalScale;
            newScale.y *= stretchFactor;
            line.localScale = newScale;
        }
    }

    
    void UpdateClawAnimation()
    {
        if (clawFingers == null || fingerStartRotations == null) return;
        
        for (int i = 0; i < clawFingers.Length; i++)
        {
            if (clawFingers[i] == null) continue;
            if (i >= fingerStartRotations.Length) continue;
            
            // Rotate on X axis to close inward
            Vector3 rot = fingerStartRotations[i];
            rot.x += currentClawAngle;
            clawFingers[i].localEulerAngles = rot;
        }
    }
    
    public void OnPrizeTouched(GameObject prize)
    {
        if (currentState == GrabState.Descending || currentState == GrabState.Closing)
        {
            hasTouchedPrizeDuringDescent = true;
            if (!touchedPrizes.Contains(prize))
            {
                touchedPrizes.Add(prize);
                Debug.Log($"[Claw] Added to potential prizes: {prize.name}");
            }
        }
    }
    
    /// <summary>
    /// Called by WinAnimationUI when the win animation finishes.
    /// Transitions back to Idle and re-enables claw movement.
    /// </summary>
    public void OnWinAnimationComplete()
    {
        currentState = GrabState.Idle;
        if (clawController != null)
            clawController.enabled = true;
        Debug.Log("[Claw] Win animation complete, back to idle");
    }
    
    /// <summary>
    /// Returns true if the claw already has a grabbed prize (for single-prize enforcement).
    /// </summary>
    public bool HasGrabbedPrize()
    {
        return grabbedPrize != null;
    }
    
    public void ResetMechanic()
    {
        currentState = GrabState.Idle;
        if (clawHead != null) clawHead.localPosition = clawHeadStartLocalPos;
        if (cable != null) cable.localScale = cableStartLocalScale;
        currentDescendDistance = 0f;
        currentClawAngle = 0f;
        grabbedPrize = null;
        hasTouchedPrizeDuringDescent = false;
        touchedPrizes.Clear();
        if (clawController != null) clawController.enabled = true;
    }

    void OnDrawGizmosSelected()
    {
        Transform pt = clawTip != null ? clawTip : clawHead;
        if (pt != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(pt.position, grabRadius);
        }
        if (bottomLimit != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(bottomLimit.position, 0.3f);
        }
    }
}
