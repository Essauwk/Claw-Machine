using UnityEngine;

public class PrizeGrabHandler : MonoBehaviour
{
    [Header("Settings")]
    public float smoothSpeed = 10f;
    
    [Header("Limited Mode")]
    [Tooltip("How many times this prize can be grabbed in Limited mode. Decrements each grab.")]
    public int quantity = 1;
    
    private bool isGrabbed = false;
    private Transform trackTarget;
    private float prizeStartY;
    private float clawStartY;
    private Rigidbody rb;
    
    public Vector3 initialWorldPosition;
    public Quaternion initialWorldRotation;

    void Start()
    {
        initialWorldPosition = transform.position;
        initialWorldRotation = transform.rotation;

        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }
    }
    

    
    public void OnGrabbed(Transform clawPart)
    {
        if (isGrabbed) return;
        
        isGrabbed = true;
        trackTarget = clawPart;
        
        // Store BOTH positions when grabbed
        prizeStartY = transform.position.y;
        clawStartY = clawPart.position.y;
        
        Debug.Log($"[Prize] {gameObject.name} grabbed at Y={prizeStartY}");
    }
    
    public void OnReleased()
    {
        if (!isGrabbed) return;
        
        Debug.Log($"[Prize] {gameObject.name} released - hiding");
        isGrabbed = false;
        trackTarget = null;
        gameObject.SetActive(false);
    }
    
    public bool IsGrabbed()
    {
        return isGrabbed;
    }

    public void ResetState()
    {
        isGrabbed = false;
        trackTarget = null;
    }

    /// <summary>Decrease quantity by 1 (clamped to 0). Used by Limited mode.</summary>
    public void DecrementQuantity()
    {
        quantity = Mathf.Max(0, quantity - 1);
        Debug.Log($"[Prize] {gameObject.name} quantity now: {quantity}");
    }

    /// <summary>Returns true if this prize still has quantity remaining.</summary>
    public bool IsAvailable()
    {
        return quantity > 0;
    }
}
