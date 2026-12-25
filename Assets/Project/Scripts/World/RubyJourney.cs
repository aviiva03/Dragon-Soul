using UnityEngine;
using System;
using System.Linq;
using System.Collections;


public sealed class RubyJourney : MonoBehaviour {
    public RubySentinel[] foes;
    public RubySentinel boss;
    public Transform crystal,whisker,fragment,peace;
    public GameObject[] pauldrons;
    public GameObject pulse,needle,loom;
    public Texture2D beforeWeave,afterWeave;
    bool remembering,finished;
    const string Needle="Ruby.Weaver.Needle.2", Whisker="Ruby.Biyu.Whisker.2", Main="Ruby.Dragon.Crystal", Cloth="Ruby.Cloth";
    static PlayerProgress Progress => PlayerProgress.Instance;
    static bool Got(string id)=>Progress && Progress.IsDialogueCompleted(id);
    public static bool HasNeedle=>Got(Needle);
    Transform player;
    Health hp;
    float readyAt,flash,noticeUntil;
    bool initialized,playing,paused;
    string notice,prompt;
    string[] lines;
    int page,row,cell;
    Action after;
    float previousScale;
    // Each shuttle pass reverses the order of the warp threads.
    static readonly string[] Pattern={"00100","01010","10101","01010","00100"};
    public static int Thread(int y,int x)=>Pattern[y][y%2==0?x:4-x]-'0';
    float Distance(Transform t)=>Vector3.Distance(player.position,t.position);
    void Message(string s,float duration=6){notice=s;noticeUntil=Time.time+duration;}
    void Sync(){
        crystal.gameObject.SetActive(!Got(Main));
        whisker.gameObject.SetActive(!Got(Whisker));
        fragment.gameObject.SetActive(!Got("Ruby.Shard"));
        peace.gameObject.SetActive(Got(Cloth));
        needle.SetActive(Got(Cloth)&&!HasNeedle);
        foreach(var a in pauldrons)if(a)a.SetActive(HasNeedle);
        loom.SetActive(playing);
    }
    void Init(){
        hp=player.GetComponent<Health>();
        foreach(var f in foes)if(Progress.IsBossDefeated(f.saveKey))f.gameObject.SetActive(false);
        Sync();initialized=true;
        if(!Got(Main))Message("Бию    Здесь даже ветер скребёт, как когти. Видишь арку на верхнем плато за воротами? Думаю, статуя Дракона там.",11);
    }
    void Talk(Action done,params string[] text){
        if(!paused){previousScale=Time.timeScale;paused=true;Time.timeScale=0;}
        lines=text;page=0;after=done;
    }
    void Resume(){ if(extracting){extracting=false;ShowStones(0);}
        remembering=false;
        if(paused)Time.timeScale=previousScale;
        paused=false;lines=null;playing=false;
        if(loom)loom.SetActive(false);
    }
    void OnDisable(){Resume();}
    void Memory(){
        remembering=true;finished=false;
        Talk(()=>{playing=true;row=cell=0;loom.SetActive(true);},
            "Ткачиха    Я помню тот вечер. Песок уже занёс ступени, когда в дверь забарабанили. Мужчина держал в руках женский шарф.",
            "Незнакомец    Она уже не узнаёт меня. Прошу, сотки полотно, которое вытянет болезнь. Возьми всё, что у меня есть.",
            "Ткачиха    Оставь серебро. Дай мне одну нить из её шарфа. По ней я найду дорогу к её сердцу.");
    }
    void Weave(){
        int key=Input.GetKeyDown(KeyCode.LeftArrow)?0:Input.GetKeyDown(KeyCode.RightArrow)?1:-1;
        if(key<0)return;
        if(key!=Thread(row,cell)){flash=Time.unscaledTime+.32f;return;}
        if(++cell<5)return;
        cell=0;
        if(++row<5)return;
        finished=true;playing=false;loom.SetActive(false);
        Talk(()=>{Progress.RegisterDialogueCompleted(Cloth);Sync();Resume();Message("Настоящее    Найди ослабевшую Ткачиху у входа в храм.",9);},
             "Ткачиха    На рассвете я сняла шёлк со станка. Он был тёплым, как живая ладонь.",
             "Ткачиха    Возьми. Укрой её до первых лучей солнца. И останься рядом, даже если она не назовёт твоего имени.",
             "Незнакомец    Я буду с ней. Спасибо тебе.");
    }
    public GameObject[] sealStones;
    static readonly int[] Order={2,0,3,1};
    int removed;
    float previewStart;
    bool extracting, cracked;
    int Cue => Mathf.FloorToInt((Time.unscaledTime-previewStart)/.85f);
    void ShowStones(int count){
        if(sealStones==null)return;
        for(int i=0;i<sealStones.Length;i++)
            if(sealStones[i])sealStones[i].SetActive(Array.IndexOf(Order,i)>=count);
    }
    const float BreakDuration=.5f;
    float breakStart;
    int breaking=-1;
    Texture2D tablet, rocks;

    void DrawRock(int i, Rect area, bool lit){
        var uv=new Rect((i%2)*.5f+.003f,(1-i/2)*.5f+.003f,.494f,.494f);
        if(i!=breaking){
            var shadow=area;
            shadow.y+=8;
            GUI.color=new Color(0,0,0,.65f);
            GUI.DrawTextureWithTexCoords(shadow,rocks,uv);
            if(lit){
                for(int n=6;n>=1;n--){
                    float d=n*2;
                    GUI.color=new Color(.32f,1,1,.48f/n);
                    GUI.DrawTextureWithTexCoords(new Rect(area.x-d,area.y-d,area.width+2*d,area.height+2*d),rocks,uv);
                }
            }
            GUI.color=Color.white;
            GUI.DrawTextureWithTexCoords(area,rocks,uv);
            return;
        }
        // Keep each fragment attached to the same part of the original texture.
        float t=Mathf.Clamp01((Time.unscaledTime-breakStart)/BreakDuration);
        var matrix=GUI.matrix;
        for(int row=0;row<7;row++){
            float y=row/7f;
            for(float x=0;x<1;){
                float seed=row*37+i*113+x*457;
                float width=Mathf.Min(1-x,.09f+.11f*Mathf.Abs(Mathf.Sin(seed)));
                float spin=Mathf.Sin(seed*13);
                float u=Mathf.Clamp01((t-.12f*(1-y))/.88f);
                float shrink=1-u*u;
                Vector2 center=area.position+new Vector2((x+width/2)*area.width,(y+1/14f)*area.height);
                center.x+=((x-.45f)*90+spin*45)*u;
                center.y+=135*u*u-(40+38*Mathf.Cos(seed))*u;
                var size=new Vector2(width*area.width,area.height/7)*shrink;
                GUIUtility.RotateAroundPivot(spin*u*210,center);
                GUI.color=new Color(1,1,1,1-u*u);
                GUI.DrawTextureWithTexCoords(new Rect(center-size/2,size),rocks,
                    new Rect(uv.x+x*uv.width,uv.y+(6-row)*uv.height/7,width*uv.width,uv.height/7));
                GUI.matrix=matrix;
                x+=width;
            }
        }
        GUI.color=Color.white;
    }

    void Preview(bool mistake){
        breaking=-1;
        if(!tablet)tablet=Resources.Load<Texture2D>("RubySeal/Tablet");
        if(!rocks)rocks=Resources.Load<Texture2D>("RubySeal/Stones");
        removed=0;
        cracked=mistake;
        previewStart=Time.unscaledTime+(mistake?1.6f:.55f);
        ShowStones(0);
    }
    void Extract(){
        if(Input.GetKeyDown(KeyCode.Q)){Resume();return;}
        if(breaking>=0){
            if(Time.unscaledTime-breakStart<BreakDuration)return;
            breaking=-1;
            ShowStones(++removed);
        }
        if(Cue<Order.Length)return;
        if(removed==Order.Length){
            if(Input.GetKeyDown(KeyCode.E)){
                extracting=false;
                ClaimWhisker();
            }
            return;
        }
        if(Input.GetKeyDown(KeyCode.Space)){Preview(false);return;}
        for(int i=0;i<Order.Length;i++){
            if(!Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))&&
               !Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1+i)))continue;
            if(Array.IndexOf(Order,i)<removed)continue;
            if(i!=Order[removed])Preview(true);
            else {breaking=i;breakStart=Time.unscaledTime;}
            return;
        }
    }

    void ClaimWhisker(){
            Talk(()=>{Progress.RegisterDialogueCompleted(Whisker);Sync();Resume();Message("Память Бию   2/3     •     R   Оглушить врагов поблизости",8);},
                "Бию    Дэшэн, подожди… Я уже слышал этот звон. Тогда я был совсем маленьким. Я прятался от бури под чьим-то крылом.",
                "Бию    Теперь я вспомнил, кто меня укрыл. Дракон коснулся усом земли, и все преследователи замерли. Дай мне попробовать.");
    }
    void Update(){
        if(!player){if(!GameManager.Instance)return;player=GameManager.Instance.Player;if(!player)return;initialized=false;}
        if(!Progress)return;
        if(!initialized)Init(); if(extracting){Extract();return;}
        if(lines!=null){
            if(Input.GetKeyDown(KeyCode.Return)&&++page>=lines.Length){lines=null;var call=after;after=null;call();}
            return;
        }
        if(playing){Weave();return;}
        if(Time.timeScale<=0||!hp||!hp.IsAlive)return;
        prompt=null;
        foreach(var f in foes){
            if(!f.gameObject.activeSelf)continue;
            if(!f.Life.IsAlive){
                f.gameObject.SetActive(false);
                Progress.RegisterBossDefeated(f.saveKey);
                if(f==boss){Memory();return;}
                continue;
            }
            f.Tick(player,hp);
        }
        if(!boss.gameObject.activeSelf&&!Got(Cloth)){Memory();return;}
        if(Got(Whisker)&&Input.GetKeyDown(KeyCode.R)&&Time.time>=readyAt){
            readyAt=Time.time+20;
            foreach(var f in foes)if(f.gameObject.activeSelf&&Distance(f.transform)<11)f.Stun();
            foreach(var enemy in FindObjectsOfType<EnemyBase>())
                if(enemy.enabled&&Distance(enemy.transform)<11)enemy.gameObject.AddComponent<RubyStun>();
            StartCoroutine(Wave());
        }
        bool use=Input.GetKeyDown(KeyCode.E);
        if(!Got(Main)&&Distance(crystal)<5){
            int left=foes.Count(f=>f!=boss&&f.gameObject.activeSelf);
            prompt=left>0?"Стражей у статуи осталось  ·  "+left:"E    Забрать кристалл Дракона";
            if(left==0&&use){Progress.RegisterDialogueCompleted(Main);Sync();Message("Кристалл Дракона получен. Основная цель выполнена.");}
        }else if(!Got(Whisker)&&Distance(whisker)<3.2f){
            prompt="E    Освободить Ус Дракона";
            if(use){
                previousScale=Time.timeScale;
                paused=extracting=true;
                Time.timeScale=0;
                Preview(false);
            }
        }else if(Got(Cloth)&&!HasNeedle&&Distance(peace)<5){
            prompt="E    Поговорить с Ткачихой";
            if(use)Talk(()=>{Progress.RegisterDialogueCompleted(Needle);Sync();Resume();Message("Игла Ткачихи   2/3     •     Урон снижен на 20%",8);},
                "Ткачиха    Видела его моими глазами? Полотно не спасло его жену. Он вернулся с белым свёртком и спросил, зачем я дала ему надежду.",
                "Ткачиха    Потом он ополчился на всех, кого я когда-либо исцелила. А я так долго хранила его горе, что скверна добралась и до меня.",
                "Ткачиха    Дэшэн, я хочу помочь тебе. Возьми мою иглу. Её нить ляжет на твои плечи и примет часть удара.");
        }else if(!Got("Ruby.Shard")&&Distance(fragment)<3){
            prompt="E    Осколок воспоминания";
            if(use)Talk(()=>{Progress.RegisterDialogueCompleted("Ruby.Shard");Sync();Resume();},
                "Чужой голос    Не выбрасывай шарф. Я зашью дыру, как только ты поправишься. Слышишь меня?");
        }
    }
    IEnumerator Wave(){
        pulse.SetActive(true);
        for(float t=0;t<1;t+=Time.deltaTime*1.6f){
            pulse.transform.position=player.position+Vector3.up*.35f;
            pulse.transform.localScale=Vector3.one*(.1f+t*11);yield return null;
        }
        pulse.SetActive(false);
    }

    static void RectFill(float x,float y,float w,float h,Color c){
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void OnGUI(){
        if(!initialized)return;
        var old=GUI.matrix;var tint=GUI.color;
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,Vector3.one*scale);
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true};
        Color ink=new Color(.095f,.044f,.078f,.94f),gold=new Color(1,.79f,.43f),jade=new Color(.45f,.94f,.87f);
        void Text(string s,float x,float y,float w,float h,int size,Color color){
            style.fontSize=size;style.normal.textColor=color;GUI.Label(new Rect(x,y,w,h),s,style);
        }
        if(remembering){
            var pic=finished?afterWeave:beforeWeave;
            if(pic)GUI.DrawTexture(new Rect(-((Screen.width/scale)-1280)/2,-((Screen.height/scale)-720)/2,Screen.width/scale,Screen.height/scale),pic,ScaleMode.ScaleAndCrop);
            Text("ИГЛА ТКАЧИХИ    /    ВОСПОМИНАНИЕ",26,28,420,32,16,gold);
        }
        if(extracting){
            int cue=Cue;
            RectFill(-Screen.width/scale,-Screen.height/scale,3*Screen.width/scale,3*Screen.height/scale,new Color(.05f,.015f,.04f,.6f));
            GUI.DrawTexture(new Rect(104,92,1072,536),tablet);
            style.fontStyle=FontStyle.Bold;
            Text("Каменная печать",250,171,780,50,34,gold);
            style.fontStyle=FontStyle.Normal;
            string hint=removed==4?"Ус свободен. Осторожно вытяни его.":
                cracked&&cue<0?"Бию    Осторожно, ус трещит! Попробуем снова.":
                cue<4?"Бию    Запомни, в каком порядке загораются камни.":
                "Расколи камни в том же порядке";
            Text(hint,250,222,780,40,22,Color.white);
            for(int i=0;i<4;i++){
                float x=337+202*i;
                bool lit=cue>=0&&cue<4&&Order[cue]==i;
                bool gone=Array.IndexOf(Order,i)<removed;
                if(gone){
                    RectFill(x-15,360,30,3,jade);
                    continue;
                }
                float size=lit?156:136;
                float lift=lit?12+5*Mathf.Sin((Time.unscaledTime-previewStart)*7.39f):0;
                DrawRock(i,new Rect(x-size/2,360-size/2-lift,size,size),lit);
                if(breaking!=i){
                    RectFill(x-19,451,38,33,lit?jade:gold);
                    RectFill(x-17,453,34,29,ink);
                    Text((i+1).ToString(),x-20,450,40,34,20,lit?jade:gold);
                }
            }
            Text(removed==4?"E    Забрать Ус Дракона        Q    Отойти":
                "1–4    Выбрать камень        Пробел    Повторить        Q    Отойти",250,501,780,40,19,gold);

        }else if(playing){
            RectFill(324,56,632,608,ink);
            Text("ПАМЯТЬ ТКАЧИХИ    /    ШЁЛК КЭСЫ",344,82,592,36,19,gold);
            Text("Вытки ромб по образцу",344,127,592,45,29,Color.white);
            for(int y=0;y<5;y++)for(int x=0;x<5;x++){
                int pass=y%2==0?x:4-x;
                float px=521+x*49,py=204+y*49;
                bool next=y==row&&pass==cell;
                Color thread=Thread(y,pass)==0?gold:jade;
                if(next)RectFill(px-4,py-4,51,51,Time.unscaledTime<flash?Color.red:Color.white);
                RectFill(px,py,43,43,thread*(y<row||y==row&&pass<cell?1:.46f));
                if(next)Text(Thread(y,pass)==0?"←":"→",px,py,43,43,27,Color.white);
            }
            Text("←   Золотая нить",370,483,260,36,21,gold);
            Text("Бирюзовая нить   →",640,483,280,36,21,jade);
            Text("Выбирай нить стрелками. В каждом новом ряду челнок меняет направление.",401,538,478,77,18,Color.white);
        }else if(lines!=null){
            RectFill(177,482,926,190,ink);RectFill(177,482,926,3,gold);
            Text(lines[page],214,496,852,114,22,Color.white);
            Text((page+1)+" / "+lines.Length+"      Enter    Продолжить",220,616,840,35,17,gold);
        }else{
            if(boss.gameObject.activeSelf&&boss.Fighting){
                RectFill(424,24,432,47,ink);
                Text("Ткачиха   •   глава клана",424,26,432,30,19,gold);
                RectFill(434,58,412f*boss.Life.Current/boss.Life.Max,6,new Color(.89f,.18f,.25f));
            }
            if(prompt!=null||Time.time<noticeUntil){
                RectFill(214,529,852,87,ink);Text(prompt??notice,237,533,806,79,20,gold);
            }
            if(Got(Whisker))Text("R   Ус Дракона   "+(readyAt>Time.time?Mathf.CeilToInt(readyAt-Time.time)+" с":"готов"),920,600,310,40,18,jade);
        }
        GUI.matrix=old;GUI.color=tint;
    }
}



