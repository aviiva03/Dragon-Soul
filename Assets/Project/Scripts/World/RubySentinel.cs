using UnityEngine;
[RequireComponent(typeof(Health))]
public sealed class RubySentinel : MonoBehaviour {
    public bool weaver;
    public string saveKey;
    public float reach=2.2f;
    public Transform body;
    public GameObject warning,stars;
    public Health Life {get; private set;}
    Vector3 home,rest;
    float recover,wind,stunned;
    bool winding;
    public bool Fighting {get;private set;}
    void Awake(){
        Life=GetComponent<Health>();
        home=transform.position;
        rest=body.localPosition;
    }
    public void Stun(){
        stunned=Time.time+3;
        winding=false;
        warning.SetActive(false);
        stars.SetActive(true);
        recover=stunned+.35f;
    }
    public void Tick(Transform player, Health target){
        var delta=player.position-transform.position;
        delta.y=0;
        float range=delta.magnitude;
        bool near=Mathf.Abs(player.position.y-home.y+GetComponent<Collider>().bounds.extents.y)<3;
        Fighting=near && range<(weaver?17:14) && target.IsAlive && (transform.position-home).sqrMagnitude<324;
        if(Time.time<stunned){
            stars.transform.Rotate(Vector3.up,155*Time.deltaTime,Space.World);
            return;
        }
        stars.SetActive(false);
        if(!Fighting){
            winding=false;
            warning.SetActive(false);
            transform.position=Vector3.MoveTowards(transform.position,home,3*Time.deltaTime);
            body.localPosition=rest;
            return;
        }
        if(delta.sqrMagnitude>.001f)
            transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),210*Time.deltaTime);
        if(winding){
            body.localPosition=rest+Vector3.up*(.27f/transform.lossyScale.y);
            if(Time.time<wind)return;
            winding=false;
            warning.SetActive(false);
            if(range<reach+.6f)target.TakeDamage(weaver?21:8,player.position);
            recover=Time.time+(weaver?1.6f:1.9f);
        }
        body.localPosition=rest+Vector3.up*(.055f*Mathf.Sin(Time.time*11)/transform.lossyScale.y);
        if(range>reach){
            transform.position+=delta.normalized*(weaver?2.35f:3.1f)*Time.deltaTime;
        }else if(Time.time>=recover){
            wind=Time.time+(weaver?1.08f:.72f);
            winding=true;
            warning.SetActive(true);
        }
    }
}
