using UnityEngine;

public class ClawTipDetector : MonoBehaviour
{
    [SerializeField] private string prizeTag = "Prize";
    
    private ClawGrabMechanic grabMechanic;
    
    private void Start()
    {
        grabMechanic = GetComponentInParent<ClawGrabMechanic>();
        Debug.Log($"ClawTipDetector: grabMechanic found = {grabMechanic != null}");
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(prizeTag))
        {
            if (grabMechanic != null)
            {
                grabMechanic.OnPrizeTouched(other.gameObject);
            }
        }
    }
    
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(prizeTag) && grabMechanic != null)
        {
            grabMechanic.OnPrizeTouched(other.gameObject);
        }
    }
}
