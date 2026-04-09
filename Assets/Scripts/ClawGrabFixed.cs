using UnityEngine;
public class ClawGrabFixed : MonoBehaviour
{
    public Transform cable, clawHead, clawTip, bottomLimit;
    public Transform[] clawFingers;
    public float downSpeed=3f, upSpeed=2f, grabWait=0.5f;
    public float openAngle=30f, closedAngle=5f, angleSpeed=5f;
    public float detectRadius=0.8f;
    public string detectTag="Prize";
    public bool useY=true;

    int phase=0; float dist=0f,maxDist=5f,timer=0f,angle=30f;
    bool ready=false;
    GameObject held=null;
    Vector3 hS,cS;
    ClawController mover;

    void Start()
    {
        mover=GetComponent<ClawController>();
        angle=openAngle;
        if(clawHead)hS=clawHead.localPosition;
        if(cable)cS=cable.localScale;
        Invoke("Calc",0.2f);
    }

    void Calc()
    {
        if(bottomLimit&&clawHead)
            maxDist=useY?Mathf.Abs(clawHead.position.y-bottomLimit.position.y):Mathf.Abs(clawHead.position.z-bottomLimit.position.z);
        ready=true;
        Debug.Log("[Claw]Ready maxDist="+maxDist);
    }

    void Update()
    {
        if(!ready)return;
        if(phase==0&&(Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))){phase=1;dist=0f;held=null;angle=openAngle;if(mover)mover.enabled=false;}
        if(phase==1){
            dist+=downSpeed*Time.deltaTime;
            if(held==null){
                Transform pt=clawTip?clawTip:clawHead;
                if(pt){
                    Collider[]h3=Physics.OverlapSphere(pt.position,detectRadius);
                    foreach(Collider c in h3)if(!c.transform.IsChildOf(transform)&&c.CompareTag(detectTag)){held=c.gameObject;break;}
                    if(held==null){Collider2D[]h2=Physics2D.OverlapCircleAll(pt.position,detectRadius);foreach(Collider2D c in h2)if(!c.transform.IsChildOf(transform)&&c.CompareTag(detectTag)){held=c.gameObject;break;}}
                }
            }
            if(dist>=maxDist){dist=maxDist;phase=2;timer=0f;}
            if(clawHead){Vector3 p=hS;if(useY)p.y-=dist;else p.z-=dist;clawHead.localPosition=p;}
            if(cable&&maxDist>0){Vector3 s=cS;float f=1f+(dist/maxDist)*2f;if(useY)s.y*=f;else s.z*=f;cable.localScale=s;}
        }
        if(phase==2){
            timer+=Time.deltaTime;
            angle=Mathf.Lerp(angle,closedAngle,Time.deltaTime*angleSpeed);
            if(timer>=grabWait){
                if(held){Rigidbody rb=held.GetComponent<Rigidbody>();if(rb)rb.isKinematic=true;Rigidbody2D rb2=held.GetComponent<Rigidbody2D>();if(rb2)rb2.bodyType=RigidbodyType2D.Kinematic;held.transform.SetParent(clawHead);}
                phase=3;
            }
        }
        if(phase==3){
            dist-=upSpeed*Time.deltaTime;
            if(dist<=0f){
                dist=0f;
                if(clawHead)clawHead.localPosition=hS;
                if(cable)cable.localScale=cS;
                if(held){held.transform.SetParent(null);held.SetActive(false);held=null;}
                angle=openAngle;phase=0;if(mover)mover.enabled=true;
            }else{
                if(clawHead){Vector3 p=hS;if(useY)p.y-=dist;else p.z-=dist;clawHead.localPosition=p;}
                if(cable&&maxDist>0){Vector3 s=cS;float f=1f+(dist/maxDist)*2f;if(useY)s.y*=f;else s.z*=f;cable.localScale=s;}
            }
        }
        if(phase==0||phase==3)angle=Mathf.Lerp(angle,openAngle,Time.deltaTime*angleSpeed);
        if(clawFingers!=null)for(int i=0;i<clawFingers.Length;i++){if(!clawFingers[i])continue;float a=(i%2==0)?angle:-angle;Vector3 r=clawFingers[i].localEulerAngles;r.z=a;clawFingers[i].localEulerAngles=r;}
    }

    void OnDrawGizmosSelected()
    {
        Transform pt=clawTip?clawTip:clawHead;
        if(pt){Gizmos.color=Color.cyan;Gizmos.DrawWireSphere(pt.position,detectRadius);}
        if(bottomLimit){Gizmos.color=Color.magenta;Gizmos.DrawWireSphere(bottomLimit.position,0.3f);}
    }
}
