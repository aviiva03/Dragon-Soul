using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using static UnityEngine.Vector3;

// Index order matches the four destinations, independent of Build Settings order.
public sealed class CloudRoutes : MonoBehaviour
{
    static readonly string[] Scenes={"Изумрудный источник","Остров Гармонии","Рубиновый остров","Сапфировый остров"};
    static readonly string[] Names={"Изумрудный","Храм Единства","Рубиновый","Сапфировый"};
    static readonly string[] Ids={"Island_01","HarmonyIsland","RubyIsland","SapphireIsland"};
    static readonly Color[] Colors={new Color(.14f,.54f,.38f),new Color(.7f,.45f,.13f),new Color(.77f,.19f,.14f),new Color(.12f,.4f,.79f)};
    readonly Dictionary<int,Transform> gates=new Dictionary<int,Transform>();
    int island, nearby=-1;
    PlayerController hero;
    bool crossing;
    string notice;
    float until;
    static PlayerProgress Progress=>PlayerProgress.Instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded-=Load;
        SceneManager.sceneLoaded+=Load;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureInitialScene() => Load(SceneManager.GetActiveScene(),LoadSceneMode.Single);

    static void Load(Scene scene,LoadSceneMode mode)
    {
        int i=System.Array.IndexOf(Scenes,scene.name);
        if(i<0 || mode!=LoadSceneMode.Single || FindObjectOfType<CloudRoutes>())return;
        var routes=new GameObject("Облачные мосты").AddComponent<CloudRoutes>();
        routes.island=i;
        routes.Setup();
    }

    static PlayerController FindTraveller() {
        var players=FindObjectsOfType<PlayerController>();
        foreach(var p in players)if(p.gameObject.scene.name=="DontDestroyOnLoad")return p;
        return players.Length>0?players[0]:null;
    }

    void Setup()
    {
        hero=FindTraveller();
        if(!hero && (island==1 || island==3))
        {
            var root=Instantiate(Resources.Load<GameObject>("BridgeTraveller"));
            hero=root.GetComponentInChildren<PlayerController>();
            CursorUtils.Lock();
        }
        if(!hero){enabled=false;return;}
        if(island==1 || island==3){
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.58f,.64f,.70f);
            RenderSettings.ambientIntensity=1f;
        }
        if(!Progress)new GameObject("Player progress").AddComponent<PlayerProgress>();
        var manager=GameManager.Instance;
        if(!manager)manager=new GameObject("Route game manager").AddComponent<GameManager>();
        manager.BindTraveller(hero.transform);
        manager.enabled=true;
        switch(island)
        {
            case 0:
                // The old greybox trigger jumped directly from spawn to Ruby.
                foreach(var old in FindObjectsOfType<IslandTravelAction>(true))
                    if(old.name=="Bridge trigger")old.gameObject.SetActive(false);
                break;
            case 1:
                Gate(0,new Vector3(-39,.05f,-56),left);
                Gate(2,new Vector3(-26,.05f,-69),back);
                Gate(3,new Vector3(-13,.05f,-56),right);
                break;
            case 2: Gate(1,new Vector3(118,12.12f,124),back);break;
            case 3:
                var plane=GameObject.Find("Plane");
                if(plane)plane.layer=LayerMask.NameToLayer("Ground");
                Gate(1,new Vector3(30,.05f,-119),back);
                break;
        }
    }

    IEnumerator Start()
    {
        yield return null;
        hero=FindTraveller(); if(!hero)yield break;
        if(GameManager.Instance)GameManager.Instance.BindTraveller(hero.transform);
        if(island==0 && JadeGiantEntrance.Defeated)OpenJadeBridge();
        if(gates.Count==0)yield break;
        int from=island==1?0:1;
        foreach(var pair in gates)
            if(Progress.SpawnPointID=="From"+pair.Key)from=pair.Key;
        var gate=gates[from];
        var spawn=new GameObject("Прибытие").transform;
        spawn.SetParent(transform,false);
        spawn.position=gate.position-gate.forward*5+up*.15f;
        spawn.rotation=Quaternion.LookRotation(-gate.forward);
        if(island==1)
        {
            spawn.rotation=Quaternion.LookRotation((gates[2].position-spawn.position).normalized);
            if(from==0)Say("Бию    Мы у Храма Единства. Давай сначала на Рубиновый остров. Видишь красный указатель?",10);
        }
        bool arriving=Progress.SpawnPointID=="From"+from;
        if(arriving || island==1 || island==3 || (island==2 && !Progress.TryGetPlayerPosition(out _,out _)))
        {
            if(!arriving && Progress.TryGetPlayerPosition(out var p,out var q))
                spawn.SetPositionAndRotation(p,q);
            TeleportUtils.Teleport(hero.transform,spawn.position,spawn.rotation);
            hero.ForceStopForCinematic();
            var orbit=FindObjectOfType<CinemachineFreeLook>();
            if(orbit){orbit.m_XAxis.Value=SignedAngle(forward,spawn.forward,up);orbit.PreviousStateIsValid=false;}
            GameManager.Instance.SetRespawnPoint(spawn);
            if(arriving)
            {
                Progress.SetNextIsland(Ids[island],"BridgeArrival");
                GameManager.Instance.SavePlayerLocation();
            }
        }
        else if(Progress.SpawnPointID=="BridgeArrival")GameManager.Instance.SetRespawnPoint(spawn);
    }

    void Say(string line,float duration){notice=line;until=Time.time+duration;}

    public void OpenJadeBridge()
    {
        if(gates.ContainsKey(1))return;
        Gate(1,new Vector3(-185,.05f,300),forward);
        Say("Бию    Там, где стоял храм, появился мост! Он ведёт к Храму Единства.",8);
    }

    void Gate(int destination,Vector3 position,Vector3 direction)
    {
        var gate=Instantiate(Resources.Load<GameObject>("CloudSpan"),position,Quaternion.LookRotation(direction),transform).transform;
        gate.name="Мост • "+Names[destination];
        gates.Add(destination,gate);
        var deck=gate.gameObject.AddComponent<BoxCollider>();
        deck.center=new Vector3(0,-.05f,2);
        deck.size=new Vector3(3.2f,.3f,4);
        gate.gameObject.layer=3;
        var stop=gate.gameObject.AddComponent<BoxCollider>();
        stop.center=new Vector3(0,1.8f,3.8f);stop.size=new Vector3(3.3f,4,.2f);
        Sign(gate,destination);
    }

    void Sign(Transform gate,int id)
    {
        var sign=new GameObject("Указатель").transform;
        sign.SetParent(gate,false);
        sign.localPosition=new Vector3(-2,0,-.7f);
        sign.localRotation=Quaternion.Euler(0,-15,0);
        void Board(Vector3 p,Vector3 size, Color color)
        {
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.SetParent(sign,false);
            cube.transform.localPosition=p;
            cube.transform.localScale=size;
            cube.GetComponent<Collider>().enabled=false;
            var renderer=cube.GetComponent<Renderer>();
            renderer.sharedMaterial=Resources.Load<Material>("RoutePaint");
            var block=new MaterialPropertyBlock();
            block.SetColor("_BaseColor",color);renderer.SetPropertyBlock(block);
        }
        Board(up*1.35f,new Vector3(.16f,2.7f,.17f),new Color(.28f,.14f,.08f));
        Board(up*2,new Vector3(3.45f,.86f,.23f),new Color(.36f,.18f,.09f));
        Board(up*2+back*.1f,new Vector3(3.3f,.69f,.12f),Colors[id]);
        var label=new GameObject(Names[id]).AddComponent<TextMesh>();
        label.transform.SetParent(sign,false);
        label.transform.localPosition=up*2+back*.18f;
        label.anchor=TextAnchor.MiddleCenter;
        label.characterSize=.054f;label.fontSize=64;
        label.text=Names[id];
        label.color=new Color(1,.95f,.77f);
    }

    void Update()
    {
        nearby=-1;
        if(crossing || !hero || !hero.enabled || Time.timeScale==0)return;
        foreach(var pair in gates)
        {
            if(Distance(hero.transform.position,pair.Value.position)>4.4f)continue;
            nearby=pair.Key;
            var keys=Keyboard.current;
            if(keys!=null && (keys.fKey.wasPressedThisFrame || keys.eKey.wasPressedThisFrame))Travel(nearby);
            break;
        }
    }

    public void Travel(int destination)
    {
        if(crossing || !gates.TryGetValue(destination,out var gate) || !hero.enabled ||
           Distance(hero.transform.position,gate.position)>4.4f)return;
        if(!Application.CanStreamedLevelBeLoaded(Scenes[destination])){Say("Остров недоступен",4);return;}
        StartCoroutine(Cross(gate,destination));
    }

    IEnumerator Cross(Transform gate,int destination)
    {
        var cam=Camera.main;
        if(!cam)yield break;
        crossing=true;
        hero.ForceStopForCinematic();
        hero.enabled=false;
        hero.CharacterController.enabled=false;
        var brain=cam.GetComponent<CinemachineBrain>();
        if(brain)brain.enabled=false;
        var canvases = FindObjectsOfType<Canvas>();
        var enabledCanvases = new List<Canvas>();
        foreach(var canvas in canvases)if(canvas.enabled){enabledCanvases.Add(canvas);canvas.enabled=false;}
        var savedLayers=new Dictionary<GameObject,int>();
        foreach(var t in hero.GetComponentsInChildren<Transform>(true))savedLayers[t.gameObject]=t.gameObject.layer;
        int savedMask=cam.cullingMask;
        var savedFlags=cam.clearFlags;
        var savedColor=cam.backgroundColor;
        float savedFov=cam.fieldOfView;
        var savedHero=hero;
        UnityEngine.Events.UnityAction<Scene,LoadSceneMode> restore=null;
        restore=(next,mode)=>{
            SceneManager.sceneLoaded-=restore;
            foreach(var pair in savedLayers)if(pair.Key)pair.Key.layer=pair.Value;
            foreach(var canvas in enabledCanvases)if(canvas)canvas.enabled=true;
            if(cam){cam.cullingMask=savedMask;cam.clearFlags=savedFlags;cam.backgroundColor=savedColor;cam.fieldOfView=savedFov;}
            if(brain)brain.enabled=true;
            if(savedHero){savedHero.CharacterController.enabled=true;savedHero.enabled=true;savedHero.ForceStopForCinematic();savedHero.Animator.SetSpeed(0);}
        };
        SceneManager.sceneLoaded+=restore;
        gate.Find("Указатель").gameObject.SetActive(false);
        // Show only the traveller and the bridge while the next island streams.
        const int stage=30;
        foreach(var t in gate.GetComponentsInChildren<Transform>())t.gameObject.layer=stage;
        foreach(var t in hero.GetComponentsInChildren<Transform>())t.gameObject.layer=stage;
        cam.cullingMask=1<<stage;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.78f,.88f,.94f);
        cam.fieldOfView=52;
        hero.Animator.SetGrounded(true);
        var load=SceneManager.LoadSceneAsync(Scenes[destination]);
        load.allowSceneActivation=false;
        float elapsed=0;
        while(elapsed<4.2f || load.progress<.9f)
        {
            elapsed+=Time.unscaledDeltaTime;
            float z=Mathf.Min(12,1+elapsed*2.35f);
            float height=.11f-.98f*Mathf.Sin(Mathf.PI*z/36)+z*.085f;
            hero.transform.SetPositionAndRotation(gate.TransformPoint(new Vector3(0,height,z)),gate.rotation);
            hero.Animator.SetSpeed(z<12?.48f:0);
            var eye=hero.transform.position-gate.forward*4.4f+up*2.1f+gate.right*(.85f+.14f*Mathf.Sin(elapsed));
            cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(hero.transform.position+up*1.2f+gate.forward*1.5f-eye));
            yield return null;
        }
        Progress.SetNextIsland(Ids[destination],"From"+island);
        SaveSystem.SaveGame(Scenes[destination]);
        load.allowSceneActivation=true;
    }

    void OnGUI()
    {
        if(crossing)return;
        string line=nearby>=0?"E / F    •    "+Scenes[nearby]:Time.time<until?notice:null;
        if(string.IsNullOrEmpty(line))return;
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Clamp(Screen.width/66,14,24),wordWrap=true};
        style.normal.textColor=new Color(1,.95f,.78f);
        var rect=new Rect(Screen.width*.13f,Screen.height*.72f,Screen.width*.74f,74);
        DialogueFrameGraphic.Draw(rect);GUI.Label(new Rect(rect.x+22,rect.y+14,rect.width-44,rect.height-28),line,style);
    }
}
