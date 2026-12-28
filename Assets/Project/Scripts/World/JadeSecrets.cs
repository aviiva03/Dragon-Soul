using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class JadeSecrets : MonoBehaviour {
    const string Seal = "Jade.Mural.Clean";
    static readonly string[] Islands = {"Изумрудный источник","Рубиновый остров","Сапфировый остров","Остров Гармонии"};
    static readonly string[][] Memories = {
        new[]{"В архиве","Она укрылась от дождя в архиве. За столом молодой архивариус сушил страницы над лампой.\n\n«Подвиньтесь. Я подержу другой край».","Потом они вдвоём встречали рассветы на мосту. По вечерам он читал ей вслух. Она всегда засыпала за страницу до конца.\n\nВ день свадьбы ветер подхватил её фату. Он поймал её за край, и оба рассмеялись."},
        new[]{"Недочитанная страница","Ещё вчера она смеялась, что он опять потерял закладку. К ночи поднялся жар. Лекарь велел дождаться утра.","Она умерла до рассвета. Архивариус открыл книгу там, где они остановились. Долго сидел рядом. Затем прочёл ей последнюю страницу."},
        new[]{"Запретная запись","В свете свечи видна только книга на столе. На полях — печать советника главы Нефритового острова.","«Осколок души дракона способен вернуть умершего в мир живых».\n\nПалец останавливается на строчке. Из-за страницы слышен шёпот.\n«Я смогу вернуть тебя». "},
        new[]{"День церемонии","Пока жители Нефритового острова склоняли головы, советник вынул кристаллы из алтаря. Он хотел снова услышать голос жены.","По площади прошёл хруст. Один за другим жители обратились в кристаллы. Архивариус попытался разжать ладонь, но было поздно."}
    };
    public static bool Reading {get; private set;}
    int island, page;
    string memoryID, mode="", hint="";
    PlayerController player;
    Transform relic, chest, lid, claw;
    RubyMemoryCocoon rubyCocoon;
    readonly Vector3 mural = new Vector3(-299,1.65f,138.6f);
    readonly List<Material> materials = new List<Material>();
    Texture2D map, dirt;
    Color32[] mask;
    int cleared;
    bool clean, cursorVisible, leftMemory=true;
    public static int MemoriesFound {
        get {
            int count=0;
            if(PlayerProgress.Instance)foreach(string name in Islands)
                if(PlayerProgress.Instance.IsObjectDestroyed("Memory."+name))count++;
            return count;
        }
    }
    CursorLockMode cursorMode;
    float phase;
    Vector2? previous;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot(){
        Reading=false;
        SceneManager.sceneLoaded-=Load;
        SceneManager.sceneLoaded+=Load;
    }
    static void Load(Scene scene,LoadSceneMode how){
        int index=System.Array.IndexOf(Islands,scene.name);
        if(index<0)return;
        var root=new GameObject("Island secrets");
        SceneManager.MoveGameObjectToScene(root,scene);
        root.AddComponent<JadeSecrets>().island=index;
    }
    Material Paint(int rgb,float glow=0){
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        Color c=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        m.color=c;
        m.SetFloat("_Smoothness",.13f);
        if(glow>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*glow);}
        materials.Add(m);return m;
    }
    Transform Part(Transform parent,Vector3 pos,Vector3 size,Material mat,PrimitiveType type=PrimitiveType.Cube){
        var t=GameObject.CreatePrimitive(type).transform;
        var col=t.GetComponent<Collider>();col.enabled=false;Destroy(col);
        t.SetParent(parent,false);t.localPosition=pos;t.localScale=size;
        t.GetComponent<Renderer>().sharedMaterial=mat;return t;
    }
    Transform Group(string label,Vector3 pos){
        var t=new GameObject(label).transform;t.SetParent(transform,false);t.position=pos;return t;
    }
    System.Collections.IEnumerator Start(){
        while(!PlayerProgress.Instance || !(player=FindObjectOfType<PlayerController>()))yield return null;
        var progress=PlayerProgress.Instance;
        memoryID="Memory."+Islands[island];
        if(island==0){
            clean=progress.IsObjectDestroyed(Seal);
            var old=FindObjectOfType<ChestAction>(true);
            if(old)old.gameObject.SetActive(false);
            var jade = new Material(Shader.Find("DragonSoul/Jade"));
            // Reuse the island's stone tile for the road and cavern generated at runtime.
            foreach (var source in Resources.FindObjectsOfTypeAll<Material>()) {
                if (source == jade || source.shader != jade.shader || source.name != "Jade") continue;
                var tile = source.GetTexture("_CliffStone");
                if (tile != null) {
                    jade.SetTexture("_CliffStone", tile);
                    break;
                }
            }
            materials.Add(jade);
            gameObject.AddComponent<PilgrimRoad>().Build(jade);
            MakeCache(progress.HasDragonClaw);
            MakeMap();
        }
        if(island==1){
            rubyCocoon=FindObjectOfType<RubyMemoryCocoon>(true);
            if(!rubyCocoon){Debug.LogError("Ruby temple memory cocoon is missing.");yield break;}
            if(progress.IsObjectDestroyed(memoryID)){rubyCocoon.SetCollected();yield break;}
            relic=Group("Remedy",rubyCocoon.RewardPosition);
            Instantiate(Resources.Load<GameObject>("MemoryVeil/Remedy"),relic,false);
            var remedyLight=relic.gameObject.AddComponent<Light>();remedyLight.color=new Color(.9f,.24f,.32f);remedyLight.range=3;remedyLight.intensity=1.5f;
            rubyCocoon.Prepare(relic);
            yield break;
        }

        if(progress.IsObjectDestroyed(memoryID))yield break;
        while(player && !player.IsGrounded)yield return null;
        if(!player)yield break;
        Vector3 origin=island==0?new Vector3(-165,0,131):player.transform.position;
        Vector3 spot=FreeSpot(origin,island==0?0:6);
        string[] objects={"WeddingVeil","Remedy","ArchiveBook","HarmonyHeart"};
        relic=Group(objects[island],spot+Vector3.up*1.1f);
        Instantiate(Resources.Load<GameObject>("MemoryVeil/"+objects[island]),relic,false);
        var light=relic.gameObject.AddComponent<Light>();light.color=new Color(1,.05f,.32f);light.range=3;light.intensity=2;
    }
    Vector3 FreeSpot(Vector3 center,float radius){
        for(int i=0;i<48;i++){
            Vector3 p=center+Quaternion.Euler(0,i*137,0)*Vector3.forward*(radius+i*.11f);
            if(Physics.Raycast(p+Vector3.up*2,Vector3.down,out var h,4,~0,QueryTriggerInteraction.Ignore)
              && h.normal.y>.84f && !Physics.CheckSphere(h.point+Vector3.up,.89f,~0,QueryTriggerInteraction.Ignore))return h.point;
        }
        return center;
    }
    void MakeCache(bool opened){
        var wood=Paint(0x5d3229);var brass=Paint(0xc49346);var jade=Paint(0x20665a);
        chest=Group("Claw cache",FreeSpot(new Vector3(-333,-4,207),0));
        var stone=Paint(0x515649);
        for(int j=-1;j<=1;j++){
            Vector3 offset=new Vector3(1.45f+j*1.35f,.48f,-2.62f+j*.7f);
            var b=Part(chest,offset,new Vector3(2.5f,3.8f-j,2.4f),stone,PrimitiveType.Sphere);
            b.gameObject.AddComponent<SphereCollider>();
        }
        Part(chest,Vector3.up*.35f,new Vector3(1.38f,.68f,.84f),wood);
        lid=Group("Jade lid",chest.position+new Vector3(0,.7f,-.41f));
        Part(lid,new Vector3(0,.13f,.41f),new Vector3(1.43f,.27f,.9f),jade);
        foreach(int s in new[]{-1,1}){
            Part(chest,new Vector3(s*.53f,.36f,0),new Vector3(.085f,.72f,.88f),brass);
            Part(lid,new Vector3(s*.53f,.14f,.41f),new Vector3(.09f,.31f,.93f),brass);
        }
        Part(chest,new Vector3(0,.56f,.44f),new Vector3(.25f,.25f,.08f),brass).Rotate(0,0,45);
        if(!opened){
            var ivory=Paint(0xffdf96,.45f);
            claw=Group("Dragon claw",chest.position+Vector3.up*.71f);
            for(int j=0;j<7;j++){
                float angle=j*.22f;
                Part(claw,new Vector3(-.25f+.53f*Mathf.Sin(angle),0,.19f-.53f*(1-Mathf.Cos(angle))),Vector3.one*(.19f-.022f*j),ivory,PrimitiveType.Sphere);
            }
        }
        if(opened)lid.localRotation=Quaternion.Euler(-105,0,0);
    }
    const int W=360,H=288;
    void MakeMap(){
        map=new Texture2D(W,H,TextureFormat.RGBA32,false);
        dirt=new Texture2D(W,H,TextureFormat.RGBA32,false);
        mask=new Color32[W*H];
        for(int y=0;y<H;y++)for(int x=0;x<W;x++){
            float n=Mathf.PerlinNoise(x*.047f,y*.047f);
            map.SetPixel(x,y,new Color(.57f,.44f,.29f)*(.75f+.4f*n)+new Color(0,0,0,1));
            mask[y*W+x]=new Color(.14f+n*.19f,.095f+n*.13f,.06f+n*.07f,1);
        }
        Color ink=new Color(.18f,.12f,.09f);
        void Stroke(int x,int y,int u,int v,int r,Color color){
            int steps=Mathf.Max(1,Mathf.Abs(x-u)+Mathf.Abs(y-v));
            for(int j=0;j<=steps;j++)for(int a=-r;a<=r;a++)for(int b=-r;b<=r;b++)
                if(a*a+b*b<=r*r)map.SetPixel(x+(u-x)*j/steps+a,y+(v-y)*j/steps+b,color);
        }
        void Path(int[] points,int width,Color color){
            for(int j=2;j<points.Length;j+=2)Stroke(points[j-2],points[j-1],points[j],points[j+1],width,color);
        }
        Path(new[]{26,27,105,18,252,23,331,33,337,130,328,256,172,267,20,255,13,136,26,27},2,ink);
        Path(new[]{108,92,218,87,224,190,106,196,108,92},2,ink);
        Path(new[]{81,59,61,62,55,89,72,114,61,126,44,142},2,new Color(.87f,.7f,.4f));
        for(int j=0;j<7;j++){
            int x=105+j*31;Path(new[]{x,49,x+9,66,x+18,49},2,ink);
            int t=88+j*35;Path(new[]{t,215,t+8,236,t+17,215},2,ink);
        }
        for(int j=0;j<6;j++){
            int x=32+j%3*21,y=162+j/3*27;
            Stroke(x,y,x,y+17,1,ink);Path(new[]{x-6,y+5,x,y+17,x+6,y+5},2,ink);
        }
        Path(new[]{68,52,68,64,76,71,86,71,94,64,94,52},3,ink);
        Stroke(81,52,81,61,5,ink);
        int cx=Mathf.RoundToInt(19+(chest.position.x+356)*1.25f);
        int cy=Mathf.RoundToInt(23+(chest.position.z-100)*1.13f);
        // The ochre trail ends at the real cache position.
        Stroke(44,142,cx,cy,2,new Color(.87f,.7f,.4f));
        for(int j=0;j<3;j++){
            int y=124+j*15;
            for(int x=130;x<194;x+=16)
                Path(new[]{x,y,x+4,y+3,x+8,y,x+12,y-3,x+16,y},1,ink);
        }
        // Village roofs on the southern shore.
        for(int j=0;j<3;j++){
            int x=212+j*29;
            Path(new[]{x-8,78,x-8,91,x+8,91,x+8,78,x-8,78},1,ink);
            Path(new[]{x-13,92,x-7,92,x,100,x+7,92,x+13,92},2,ink);
        }
        Stroke(cx,cy,cx,cy,10,new Color(.83f,.24f,.08f));
        Stroke(cx,cy,cx,cy,6,new Color(1,.83f,.17f));
        Stroke(cx,cy,cx,cy,3,Color.white);
        map.Apply();dirt.SetPixels32(mask);dirt.Apply();
        var panel=Group("Cave mural",mural);
        var rock=Paint(0x524339);
        Part(panel,new Vector3(0,0,.28f),new Vector3(3.9f,3.2f,.47f),rock);
        var pigment=new Material(Resources.Load<Shader>("JadeMural"));
        materials.Add(pigment);
        pigment.mainTexture=map;
        Part(panel,Vector3.zero,new Vector3(3.6f,2.88f,1),pigment,PrimitiveType.Quad);
        var mud=new Material(pigment);materials.Add(mud);mud.mainTexture=dirt;
        cover=Part(panel,Vector3.back*.02f,new Vector3(3.6f,2.88f,1),mud,PrimitiveType.Quad);
        cover.gameObject.SetActive(!clean);
    }
    Transform cover;
    void Enter(string view){
        if(CameraManager.Instance)CameraManager.Instance.Lock();
        mode=view;page=0;Reading=true;cursorMode=Cursor.lockState;cursorVisible=Cursor.visible;
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Time.timeScale=0;
    }
    void Close(){
        if(mode=="")return;
        if(mode=="claw" && claw)Destroy(claw.gameObject);
        if(CameraManager.Instance)CameraManager.Instance.Unlock();
        mode="";Reading=false;Time.timeScale=1;Cursor.lockState=cursorMode;Cursor.visible=cursorVisible;previous=null;
    }
    void OnDisable(){Close();}
    void OnDestroy(){
        foreach(var m in materials)Destroy(m);
        if(map)Destroy(map);if(dirt)Destroy(dirt);
    }
    Rect Board {
        get {float w=Mathf.Min(Screen.width*.82f,Screen.height*.89f);return new Rect((Screen.width-w)/2,(Screen.height-w*.8f)/2,w,w*.8f);}
    }
    void Wash(){
        var mouse=Mouse.current;
        if(mouse==null||!mouse.leftButton.isPressed){previous=null;return;}
        Vector2 point=mouse.position.ReadValue();
        var rect=Board;
        if(!rect.Contains(point)){previous=null;return;}
        point=(point-rect.position)*(W/rect.width);
        var start=previous??point;previous=point;
        int steps=1+(int)(Vector2.Distance(start,point)/8);
        for(int j=1;j<=steps;j++){
            var p=Vector2.Lerp(start,point,(float)j/steps);
            for(int y=-25;y<=25;y++)for(int x=-25;x<=25;x++){
                int u=(int)p.x+x,v=(int)p.y+y;
                if(u<0||u>=W||v<0||v>=H||x*x+y*y>625)continue;
                int index=v*W+u;
                if(mask[index].a>0){mask[index].a=0;cleared++;}
            }
        }
        dirt.SetPixels32(mask);dirt.Apply();
        if(cleared>=mask.Length*.8f){
            clean=true;cover.gameObject.SetActive(false);
            PlayerProgress.Instance.RegisterDestroyedObject(Seal);
        }
    }
    private void AdvanceMemory(){
        if(mode=="memory"&&page==0){page++;return;}
        if(mode=="memory"){PlayerProgress.Instance.RegisterDestroyedObject(memoryID);if(rubyCocoon)rubyCocoon.SetCollected();Destroy(relic.gameObject);}
        Close();
    }
    void LateUpdate(){
        var key=Keyboard.current;var progress=PlayerProgress.Instance;
        if(!player||!progress||key==null){Close();return;}
        hint="";
        if(mode!=""){
            if(key.escapeKey.wasPressedThisFrame||(mode=="map"&&key.mKey.wasPressedThisFrame)){Close();return;}
            if(mode=="map"&&!clean)Wash();
            if(mode!="map"&&key.spaceKey.wasPressedThisFrame)AdvanceMemory();
            return;
        }
        if(!player.enabled||!player.CanMove||Time.timeScale!=1||DialogueManager.Instance&&DialogueManager.Instance.IsDialogueActive)return;
        var pos=player.transform.position+Vector3.up;
        if(rubyCocoon && relic){
            float d=Vector3.Distance(pos,rubyCocoon.RewardPosition);
            if(!rubyCocoon.IsOpen){
                if(d<2.1f)hint=rubyCocoon.IsOpening?"Кокон раскрывается...":"Прикоснись к кокону";
                float horizontal=Vector2.Distance(new Vector2(pos.x,pos.z),new Vector2(relic.position.x,relic.position.z));
                if(horizontal<1.65f && Mathf.Abs(pos.y-relic.position.y)<1.25f && rubyCocoon.BeginOpen())leftMemory=false;
                return;
            }
            if(d>1.85f)leftMemory=true;
            if(d<1.8f){
                hint="E   Взять микстуру";
                if(key.eKey.wasPressedThisFrame || (d<1.65f&&leftMemory)){leftMemory=false;Enter("memory");return;}
            }
        }

        if(relic){
            relic.Rotate(0,35*Time.deltaTime,0);
            phase+=Time.deltaTime;
            relic.localScale=Vector3.one*(1+.045f*Mathf.Sin(phase*3));
            float distance=Vector3.Distance(pos,relic.position);
            if(!rubyCocoon&&distance>1.55f)leftMemory=true;
            if(!rubyCocoon&&distance<1.1f&&leftMemory){leftMemory=false;Enter("memory");return;}
        }
        if(!chest)return;
        if(clean&&key.mKey.wasPressedThisFrame){Enter("map");return;}
        if(Vector3.Distance(pos,mural)<4.8f){
            hint=clean?"M   Карта Нефритового острова":"F   Стереть грязь со стены";
            if(key.fKey.wasPressedThisFrame)Enter("map");
        }else if(!progress.HasDragonClaw&&Vector3.Distance(pos,chest.position)<2.35f){
            hint=clean?"F   Открыть сундук":"На замке знак грота. Под слоем глины скрыта печать.";
            if(clean&&key.fKey.wasPressedThisFrame){
                lid.localRotation=Quaternion.Euler(-105,0,0);
                progress.GiveDragonClaw();Enter("claw");
            }
        }
    }
    void OnGUI(){
        if(mode==""&&hint=="")return;
        GUI.depth=-100;
        float w=Screen.width,h=Screen.height;
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true,fontSize=Mathf.Clamp((int)(h*.031f),15,32)};
        style.normal.textColor=Color.white;
        void Text(string s,float y,float height){GUI.Label(new Rect(w*.14f,h*y,w*.72f,h*height),s,style);}
        GUI.color=new Color(.035f,.055f,.09f,.95f);
        GUI.DrawTexture(mode==""?new Rect(w*.12f,h*.8f,w*.76f,h*.1f):new Rect(0,0,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
        if(mode==""){Text(hint,.8f,.1f);return;}
        if(mode=="map"){
            GUI.DrawTexture(Board,map);
            if(!clean)GUI.DrawTexture(Board,dirt);
            Text(clean?"Печать снята  ·  Нефритовый остров":"Наскальная роспись",.02f,.1f);
            Text(clean?"За гротом сверни к роще  ·  M — карта  ·  Esc — закрыть":"Зажми левую кнопку мыши и протри стену  ·  "+Mathf.Min(99,125*cleared/mask.Length)+"%  ·  Esc — выйти",.87f,.11f);
        }else{
            bool story=mode=="memory";
            DialogueFrameGraphic.Draw(new Rect(w*.10f,h*.08f,w*.80f,h*.84f));
            Text(story?"Осколок памяти   /   "+Memories[island][0]:"Коготь дракона",.15f,.12f);
            Text(story?Memories[island][page+1]:"Q   Призвать Бию в бою\n\nТри секунды враг теряет по 5% максимального здоровья.\nПерезарядка — 10 секунд.",.28f,.42f);
            Text(story&&page==0?"Пробел — дальше":"Пробел — вернуться",.75f,.12f);
        }
    }
}
