using UnityEngine;

public class ClawPartDetector : MonoBehaviour
{
    [SerializeField] private string prizeTag = "Prize";
    
    private ClawGrabMechanic grabMechanic;
    private Collider myCollider;
    
    void Start()
    {
        grabMechanic = GetComponentInParent<ClawGrabMechanic>();
        myCollider = GetComponent<Collider>();
        
        // Make sure we have a trigger collider for detection
        if (myCollider != null)
        {
            myCollider.isTrigger = true;
        }
        
        Debug.Log($"[ClawPartDetector] {gameObject.name} initialized, grabMechanic={grabMechanic != null}");
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(prizeTag)) return;
        
        Debug.Log($"[ClawPartDetector] {gameObject.name} touched {other.name}");
        
        PrizeGrabHandler prize = other.GetComponent<PrizeGrabHandler>();
        if (prize != null)
        {
            if (grabMechanic != null)
            {
                grabMechanic.OnPrizeTouched(other.gameObject);
            }
        }
    }
}
