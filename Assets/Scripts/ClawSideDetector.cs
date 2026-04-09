using UnityEngine;

public class ClawSideDetector : MonoBehaviour
{
    public enum Side { Left, Right }
    
    [SerializeField] private Side side;
    [SerializeField] private string prizeTag = "Prize";
    
    private RealisticClawGrab clawGrab;
    private GameObject currentPrize;
    
    void Start()
    {
        clawGrab = GetComponentInParent<RealisticClawGrab>();
        Debug.Log($"[ClawSide] {side} initialized, clawGrab={clawGrab != null}");
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(prizeTag)) return;
        
        currentPrize = other.gameObject;
        Debug.Log($"[ClawSide] {side} touching {other.name}");
        
        if (clawGrab != null)
        {
            clawGrab.OnSideContact(side, other.gameObject, true);
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(prizeTag)) return;
        
        Debug.Log($"[ClawSide] {side} released {other.name}");
        
        if (clawGrab != null && currentPrize == other.gameObject)
        {
            clawGrab.OnSideContact(side, other.gameObject, false);
            currentPrize = null;
        }
    }
    
    public GameObject GetCurrentPrize()
    {
        return currentPrize;
    }
}
