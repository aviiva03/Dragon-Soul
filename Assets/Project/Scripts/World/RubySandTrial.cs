using UnityEngine;
public sealed class RubySandTrial : MonoBehaviour {
    public Transform[] stones;
    public Transform beacon;
    public MeshRenderer sand;
    public Collider stairs;
    const string Key="Ruby.Footprints";
    public float grace=1.5f;
    float elapsed;
    bool nearby,returning,started;
    int passed;
    Vector3 checkpoint;
    public int Passed=>passed;
    public bool Complete=>passed==stones.Length;
    public int Next=>Complete ? -1 : returning ? stones.Length-1-passed : passed;
    public bool Inside(Vector3 feet){
        Vector3 p=sand.transform.InverseTransformPoint(feet)*2f;
        return Mathf.Abs(feet.y-sand.transform.position.y)<2f && Mathf.Pow(Mathf.Abs(p.x),6)+Mathf.Pow(Mathf.Abs(p.y),6)<1f;
    }
    void Mark(){
        beacon.gameObject.SetActive(!Complete);
        if(!Complete)beacon.position=stones[Next].position+Vector3.up*.21f;
    }
    void Begin(bool back){
        returning=back;started=true;passed=0;elapsed=0;
        checkpoint=new Vector3(stones[0].position.x,transform.position.y,sand.bounds.min.z-1.1f);
        if(back){
            checkpoint=stones[stones.Length-1].position;
            var ray=new Ray(new Vector3(checkpoint.x,transform.position.y+5,checkpoint.z+4.1f),Vector3.down);
            if(stairs && stairs.Raycast(ray,out var hit,6))checkpoint=hit.point;
        }
        Mark();
    }
    bool OnSteps(Vector3 feet){
        return stairs && stairs.Raycast(new Ray(feet+Vector3.up*.26f,Vector3.down),out var hit,.42f);
    }
    void Update(){
        if(Time.timeScale<=0||!GameManager.Instance||!GameManager.Instance.Player)return;
        var player=GameManager.Instance.Player;
        var motor=player.GetComponent<PlayerController>();
        Vector3 feet=player.position;
        bool grounded=!motor||motor.IsGrounded;
        if(!started)Begin(feet.z>stones[stones.Length-1].position.z+1.5f);
        bool inSand=Inside(feet);
        bool steps=OnSteps(feet);
        nearby=inSand||(feet-stones[0].position).sqrMagnitude<36||(feet-stones[stones.Length-1].position).sqrMagnitude<36;
        if(steps||!inSand){
            elapsed=0;
            if(grounded){
                if(steps||feet.z>=sand.bounds.max.z){if(!returning||passed!=0)Begin(true);}
                else if(feet.z<=sand.bounds.min.z && (returning||passed!=0))Begin(false);
            }
            return;
        }
        int pad=PadAt(feet);
        if(pad>=0){
            elapsed=0;
            if(grounded&&pad==Next){
                checkpoint=stones[pad].position;
                passed++;Mark();
                if(Complete&&!returning&&PlayerProgress.Instance&&!PlayerProgress.Instance.IsDialogueCompleted(Key))
                    PlayerProgress.Instance.RegisterDialogueCompleted(Key);
            }
            return;
        }
        if(feet.y>sand.transform.position.y+.18f)return;
        elapsed+=Time.deltaTime;
        if(elapsed<grace)return;
        elapsed=0;
        TeleportUtils.Teleport(player,checkpoint+Vector3.up*.39f,player.rotation);
        if(motor)motor.SetVerticalVelocity(0);
    }
    public int PadAt(Vector3 feet){
        for(int i=0;i<stones.Length;i++){
            Vector3 p=feet-stones[i].position;
            if(p.y>=-.04f&&p.y<.34f&&p.x*p.x+p.z*p.z<1.17f*1.17f)return i;
        }
        return -1;
    }
    void OnGUI(){
        if(Time.timeScale<=0||!nearby)return;
        float w=Mathf.Min(Screen.width*.88f,580),x=(Screen.width-w)*.5f,y=Screen.height*.16f;
        string text=elapsed>0?"Зыбучий песок! Прыгни на камень":Complete?(returning?"Прыгай на берег":"Прыгай на ступени храма"):(returning?"Обратный путь   •   ":"К храму   •   ")+passed+" / "+stones.Length+"     Прыгай к золотому кольцу";
        GUI.Box(new Rect(x,y,w,42),GUIContent.none);
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Clamp(Screen.width/75,13,20)};
        style.normal.textColor=new Color(1,.87f,.56f);GUI.Label(new Rect(x,y,w,40),text,style);
        if(elapsed>0){var prior=GUI.color;GUI.color=new Color(1,.58f,.21f);GUI.DrawTexture(new Rect(x,y+39,w*Mathf.Clamp01(elapsed/grace),3),Texture2D.whiteTexture);GUI.color=prior;}
    }
}




