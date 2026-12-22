using UnityEngine;

namespace RazorCrest
{
    public class CockpitExperience : MonoBehaviour
    {
        public Camera sceneCamera;
        public RazorProfile profile;
        public GroguActor grogu;
        public PilotArm arm;
        public Transform toy, toyDestination, overhead, jumpLever, jumpGrip;
        public Transform exteriorShip, exteriorView, exteriorLook;
        enum Phase { Idle, Opening, Open, Closing }
        Phase phase;
        bool introActive=true;
        float introTime;
        const float IntroDuration=6.6f;
        int section=-1, homeMask;
        int subIndex=-1;
        bool subReturning;
        float subTime;
        Vector2 recordListScroll, recordDetailScroll;
        float time, clock, scale=1, width=1050, height=660;
        Vector3 homePos, toyHome, shipHome, keyHome;
        Quaternion homeRot, leverHome;
        Transform overheadKey;
        PilotMotion pilotMotion;
        CockpitAudio audioDirector;
        Color homeBackground;
        Vector2 scroll;
        GUIStyle heading, body, small, button, record, navLabel, introTitle, skillLabel;
        static readonly Color Ink=new Color(.025f,.045f,.055f,.97f);
        static readonly Color Panel=new Color(.045f,.12f,.15f,.95f);
        static readonly Color Cyan=new Color(.42f,.89f,.96f);
        static readonly Color Amber=new Color(1,.69f,.30f);
        static readonly Color White=new Color(.90f,.95f,.96f);
        static readonly Color Muted=new Color(.62f,.77f,.80f);
        static readonly float[] OpeningTimes={3.1f,2.95f,1.7f};
        static readonly float[] ClosingTimes={3.2f,3.65f,1.85f};
        public bool ExternalView => introActive ? introTime<5.45f : section==0 && (phase==Phase.Open ||
            phase==Phase.Opening && time>=1.04f || phase==Phase.Closing && time<2.28f);
        public float WarpStrength => section!=0 ? 0 :
            phase==Phase.Open ? 1 :
            phase==Phase.Opening ? Smooth((time-1.1f)/.85f) :
            phase==Phase.Closing ? 1-Smooth((time-.55f)/1.1f) : 0;
        public float TransitionFlash
        {
            get
            {
                if(introActive) return Mathf.Clamp01(1-Mathf.Abs(introTime-5.45f)/.30f)*.95f;
                if(section!=0) return 0;
                if(phase==Phase.Opening) return Mathf.Clamp01(1-Mathf.Abs(time-1.04f)/.21f)*.88f;
                if(phase==Phase.Closing) return Mathf.Clamp01(1-Mathf.Abs(time-2.28f)/.23f)*.88f;
                return 0;
            }
        }
        float Reveal
        {
            get
            {
                if(phase==Phase.Open) return 1;
                if(phase==Phase.Idle) return 0;
                if(phase==Phase.Opening)
                    return section==0 ? Smooth((time-2.22f)/.88f) :
                           section==1 ? Smooth((time-2.23f)/.72f) : Smooth((time-.85f)/.85f);
                return section==0 ? 1-Smooth(time/.58f) :
                       section==1 ? 1-Smooth((time-2.85f)/.80f) : 1-Smooth((time-.70f)/.70f);
            }
        }
        static float Smooth(float x) { x=Mathf.Clamp01(x); return x*x*(3-2*x); }
        void Start()
        {
            homePos=sceneCamera.transform.position; homeRot=sceneCamera.transform.rotation;
            homeMask=sceneCamera.cullingMask; homeBackground=sceneCamera.backgroundColor;
            toyHome=toy.position; shipHome=exteriorShip.position;
            overheadKey=overhead.Find("Overhead key");
            if(overheadKey) keyHome=overheadKey.localPosition;
            leverHome=jumpLever.localRotation;
            pilotMotion=gameObject.AddComponent<PilotMotion>();
            pilotMotion.Initialize(arm);
            sceneCamera.gameObject.AddComponent<HyperspaceRenderer>().experience=this;
            audioDirector=gameObject.AddComponent<CockpitAudio>();
            audioDirector.Initialize(this);
        }
        public void Select(int index)
        {
            if(introActive || phase!=Phase.Idle || index<0 || index>2) return;
            section=index; phase=Phase.Opening; time=0; scroll=Vector2.zero;
            subIndex=-1; subReturning=false; subTime=0; recordListScroll=recordDetailScroll=Vector2.zero;
            if(audioDirector) audioDirector.Begin(index,false);
            grogu.Perform(index==1?GroguAction.Force:GroguAction.Idle);
        }
        public void Close()
        {
            if(phase!=Phase.Open) return;
            phase=Phase.Closing; time=0;
            subIndex=-1; subReturning=false;
            if(audioDirector) audioDirector.Begin(section,true);
        }
        public void OpenRecord(int index)
        {
            if(phase!=Phase.Open || section<0 || section>1 || subIndex>=0 || !profile ||
                profile.sections==null || section>=profile.sections.Length ||
                profile.sections[section]==null || profile.sections[section].records==null ||
                index<0 || index>=profile.sections[section].records.Length) return;
            if(profile.sections[section].records[index]==null || profile.sections[section].records[index].hideSubmenu) return;
            subIndex=index; subTime=0; subReturning=false; recordDetailScroll=Vector2.zero;
            if(audioDirector) audioDirector.Submenu(true);
        }
        void BackToRecords()
        {
            if(subIndex<0 || subReturning) return;
            subReturning=true; subTime=0;
            if(audioDirector) audioDirector.Submenu(false);
        }
        void EndIntro()
        {
            introActive=false;
            if(audioDirector) audioDirector.EndIntro();
            sceneCamera.cullingMask=homeMask;
            sceneCamera.backgroundColor=homeBackground;
            sceneCamera.transform.SetPositionAndRotation(homePos,homeRot);
        }
        void PlayIntro()
        {
            introTime+=Time.unscaledDeltaTime;
            if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape) || introTime>=IntroDuration)
            {
                EndIntro(); return;
            }
            if(ExternalView)
            {
                sceneCamera.cullingMask=1<<8;
                sceneCamera.backgroundColor=new Color(.004f,.009f,.025f);
                Vector3 first=new Vector3(13,5,-19), mid=new Vector3(6.2f,2.6f,-8.6f);
                Vector3 last=new Vector3(.5f,1.1f,-4.55f);
                float a=Smooth(introTime/3.65f), b=Smooth((introTime-3.05f)/2.40f);
                Vector3 offset=Vector3.Lerp(Vector3.Lerp(first,mid,a),last,b);
                Vector3 pos=exteriorShip.TransformPoint(offset);
                Vector3 look=exteriorShip.TransformPoint(Vector3.Lerp(new Vector3(0,0,0),new Vector3(0,.55f,-2.45f),b));
                sceneCamera.transform.SetPositionAndRotation(pos,
                    Quaternion.LookRotation(look-pos)*Quaternion.Euler(0,0,Mathf.Lerp(-7,0,a)));
            }
            else
            {
                float push=Smooth((introTime-5.45f)/(IntroDuration-5.45f));
                sceneCamera.cullingMask=homeMask; sceneCamera.backgroundColor=homeBackground;
                sceneCamera.transform.SetPositionAndRotation(
                    Vector3.Lerp(homePos+new Vector3(0,.05f,-.65f),homePos,push),homeRot);
            }
            arm.SetTarget(arm.rest.position); arm.other.SetTarget(arm.other.rest.position);
        }
        void Update()
        {
            if(!sceneCamera || !grogu || !arm || !arm.other || !toy || !exteriorShip) return;
            clock+=Time.unscaledDeltaTime;
            if(pilotMotion)
            {
                Vector3 gaze=grogu.head.position;
                float attention=.38f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(clock*.43f-1)),8);
                if(section==1)
                {
                    attention=1;
                    if(phase==Phase.Closing && time>.95f)
                        gaze=time<2f ? transform.TransformPoint(new Vector3(0,1.50f,-.82f)) : toyHome;
                    else gaze=toy.position;
                }
                else if(section==2) { gaze=overhead.position; attention=1; }
                else if(section==0) { gaze=jumpGrip.position; attention=1; }
                pilotMotion.Focus(gaze,attention);
            }
            if(introActive) { PlayIntro(); return; }
            if(phase==Phase.Opening || phase==Phase.Closing) time+=Time.unscaledDeltaTime;
            if(audioDirector && (phase==Phase.Opening || phase==Phase.Closing)) audioDirector.Tick(time);
            if(phase==Phase.Idle)
            {
                if(Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
                else if(Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
                else if(Input.GetKeyDown(KeyCode.Alpha3)) Select(2);
                if(Input.GetMouseButtonDown(0) && scale>0)
                {
                    float y=(Screen.height-Input.mousePosition.y)/scale;
                    if(y>64 && y<height-112 && Physics.Raycast(sceneCamera.ScreenPointToRay(Input.mousePosition),out var hit,50))
                    {
                        var control=hit.collider.GetComponentInParent<CockpitControl>();
                        if(control) Select(control.action);
                    }
                }
            }
            if(subIndex>=0)
            {
                subTime+=Time.unscaledDeltaTime;
                if(subReturning && subTime>=.22f)
                {
                    subIndex=-1; subReturning=false; subTime=0;
                }
            }
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(subIndex>=0) BackToRecords();
                else Close();
            }
            float leftReach=0, keyPress=0, lever=0;
            Vector3 leftGoal=arm.rest.position, rightGoal=arm.other.rest.position;
            if(phase==Phase.Idle)
            {
                leftGoal+=new Vector3(.009f*Mathf.Sin(clock*1.3f),.009f*Mathf.Sin(clock*1.55f),0);
                rightGoal+=new Vector3(.009f*Mathf.Sin(clock*1.1f+1),.009f*Mathf.Sin(clock*1.55f+.5f),0);
            }
            Vector3 handoff=transform.TransformPoint(new Vector3(0,1.50f,-.82f));
            Vector3 toyPos=toyHome;
            if(section==1 && phase!=Phase.Idle)
            {
                if(phase==Phase.Opening || phase==Phase.Open)
                {
                    float pull=phase==Phase.Open?1:Smooth((time-.35f)/1.60f);
                    toyPos=Vector3.Lerp(toyHome,toyDestination.position,pull)+Vector3.up*(Mathf.Sin(pull*Mathf.PI)*.42f);
                }
                else
                {
                    float take=Smooth(time/.80f);
                    float pass=Smooth((time-.95f)/.90f);
                    float dock=Smooth((time-2.0f)/.90f);
                    float rightReturn=Smooth((time-1.90f)/.75f);
                    float leftReachHandoff=Smooth((time-1.10f)/.75f);
                    float leftReturn=Smooth((time-2.95f)/.70f);
                    rightGoal=Vector3.Lerp(arm.other.rest.position,toyDestination.position,take);
                    rightGoal=Vector3.Lerp(rightGoal,handoff,pass);
                    rightGoal=Vector3.Lerp(rightGoal,arm.other.rest.position,rightReturn);
                    leftGoal=Vector3.Lerp(arm.rest.position,handoff,leftReachHandoff);
                    leftGoal=Vector3.Lerp(leftGoal,toyHome,dock);
                    leftGoal=Vector3.Lerp(leftGoal,arm.rest.position,leftReturn);
                    toyPos=Vector3.Lerp(toyDestination.position,handoff,pass)+Vector3.up*(Mathf.Sin(pass*Mathf.PI)*.12f);
                    if(time>=2) toyPos=Vector3.Lerp(handoff,toyHome,dock)+Vector3.up*(Mathf.Sin(dock*Mathf.PI)*.12f);
                    if(time>.78f && grogu.Action!=GroguAction.Idle) grogu.Perform(GroguAction.Idle);
                }
            }
            if(section==2)
            {
                if(phase==Phase.Opening)
                {
                    leftReach=Smooth(time/.70f)*(1-Smooth((time-1.03f)/.67f));
                    keyPress=Smooth((time-.70f)/.18f)*(1-Smooth((time-1.0f)/.20f));
                }
                else if(phase==Phase.Closing)
                {
                    leftReach=Smooth(time/.65f)*(1-Smooth((time-1.12f)/.73f));
                    keyPress=Smooth((time-.65f)/.18f)*(1-Smooth((time-1.03f)/.20f));
                }
                leftGoal=Vector3.Lerp(arm.rest.position,arm.overhead.position,leftReach);
            }
            if(section==0)
            {
                float reach=phase==Phase.Opening?Smooth(time/.68f) :
                    phase==Phase.Open?1 : phase==Phase.Closing?1-Smooth((time-2.70f)/.50f):0;
                lever=phase==Phase.Opening?Smooth((time-.68f)/.36f) :
                    phase==Phase.Open?1 : phase==Phase.Closing?1-Smooth((time-2.38f)/.32f):0;
                leftGoal=Vector3.Lerp(arm.rest.position,jumpGrip.position,reach);
            }
            arm.SetTarget(leftGoal); arm.other.SetTarget(rightGoal);
            toy.position=toyPos;
            jumpLever.localRotation=leverHome*Quaternion.Euler(-52*lever,0,0);
            if(overheadKey) overheadKey.localPosition=keyHome+Vector3.up*(-.045f*keyPress);
            float zoom=section==1 ? phase==Phase.Opening?Smooth((time-1.85f)/.85f) :
                phase==Phase.Open?1 : phase==Phase.Closing?1-Smooth((time-.15f)/1.05f):0 : 0;
            Vector3 focusPos=homePos+new Vector3(1.10f,.08f,.85f);
            Vector3 insidePos=Vector3.Lerp(homePos,focusPos,zoom);
            Quaternion insideRot=Quaternion.Slerp(homeRot,
                Quaternion.LookRotation(toyDestination.position+new Vector3(-.30f,.23f,0)-focusPos),zoom*.75f);
            float warp=WarpStrength;
            exteriorShip.position=shipHome+Vector3.back*(warp*2.2f);
            if(ExternalView)
            {
                sceneCamera.cullingMask=1<<8; sceneCamera.backgroundColor=new Color(.004f,.009f,.025f);
                Vector3 look=exteriorLook.position;
                Vector3 offset=exteriorView.position-look;
                float orbit=Mathf.Sin(clock*.35f)*3f;
                Vector3 pos=look+Quaternion.Euler(0,orbit,0)*offset*(1+warp*.10f);
                sceneCamera.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(look-pos));
            }
            else
            {
                sceneCamera.cullingMask=homeMask; sceneCamera.backgroundColor=homeBackground;
                sceneCamera.transform.SetPositionAndRotation(insidePos,insideRot);
            }
            if(phase==Phase.Opening && time>=OpeningTimes[section]) { phase=Phase.Open; time=0; }
            else if(phase==Phase.Closing && time>=ClosingTimes[section])
            {
                phase=Phase.Idle; section=-1; time=0; grogu.Perform(GroguAction.Idle);
            }
        }
        static void Fill(Rect r,Color c)
        {
            var old=GUI.color; GUI.color=c; GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=old;
        }
        static void Line(Vector2 a,Vector2 b,float thickness,Color c)
        {
            var matrix=GUI.matrix;
            float angle=Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg;
            GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(a.x,a.y,0),Quaternion.Euler(0,0,angle),Vector3.one);
            Fill(new Rect(0,-thickness*.5f,Vector2.Distance(a,b),thickness),c);
            GUI.matrix=matrix;
        }
        void Styles()
        {
            if(heading!=null) return;
            heading=new GUIStyle(GUI.skin.label){fontSize=24,fontStyle=FontStyle.Bold};
            body=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
            small=new GUIStyle(GUI.skin.label){fontSize=12,fontStyle=FontStyle.Bold};
            button=new GUIStyle(GUI.skin.label){fontSize=15,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
            record=new GUIStyle(body){fontSize=19,fontStyle=FontStyle.Bold};
            navLabel=new GUIStyle(button){fontSize=19,alignment=TextAnchor.MiddleLeft};
            skillLabel=new GUIStyle(navLabel){fontSize=16,wordWrap=true};
            introTitle=new GUIStyle(heading){fontSize=38};
        }
        static void Label(Rect r,string value,GUIStyle style,Color color)
        {
            var old=style.normal.textColor; style.normal.textColor=color;
            GUI.Label(r,value??"",style); style.normal.textColor=old;
        }
        bool Btn(Rect r,string label)
        {
            Fill(r,Panel); Fill(new Rect(r.x,r.y,r.width,2),Cyan);
            Label(r,label,button,White);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        bool NavigationButton(Rect r,int number,string label)
        {
            bool hover=r.Contains(Event.current.mousePosition);
            Fill(new Rect(r.x+2,r.y+3,r.width,r.height),new Color(0,0,0,.45f));
            Fill(r,hover?new Color(.13f,.29f,.33f):new Color(.065f,.16f,.19f));
            Fill(new Rect(r.x,r.y,r.width,2),hover?Amber:Cyan);
            var key=new Rect(r.x+10,r.y+9,36,r.height-18);
            Fill(key,Amber);
            Label(key,number.ToString(),button,Ink);
            Label(new Rect(r.x+58,r.y,r.width-84,r.height),label,navLabel,White);
            Label(new Rect(r.xMax-27,r.y,22,r.height),"›",button,Cyan);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void IntroOverlay()
        {
            float bars=Smooth(introTime/.5f)*(1-Smooth((introTime-5.45f)/.85f));
            float barH=52*bars;
            Fill(new Rect(0,0,width,barH),new Color(.015f,.025f,.035f,.94f));
            Fill(new Rect(0,height-barH,width,barH),new Color(.015f,.025f,.035f,.94f));
            float titleAlpha=Smooth((introTime-.30f)/.65f)*(1-Smooth((introTime-2.75f)/.65f));
            if(titleAlpha>0)
            {
                var gold=new Color(Amber.r,Amber.g,Amber.b,titleAlpha);
                var white=new Color(White.r,White.g,White.b,titleAlpha);
                Fill(new Rect(38,height-151,4,67),gold);
                Label(new Rect(54,height-164,450,48),"RAZOR CREST",introTitle,white);
                Label(new Rect(55,height-116,450,25),"KİŞİSEL PORTFOLYO  /  KOKPİT BAĞLANTISI",small,gold);
            }
            float status=Smooth((introTime-3.15f)/.55f)*(1-Smooth((introTime-5.25f)/.35f));
            if(status>0)
                Label(new Rect(38,height-104,450,25),"KOKPİTE YAKLAŞILIYOR",small,
                    new Color(Cyan.r,Cyan.g,Cyan.b,status));
            var skip=new Rect(width-178,10,155,34);
            if(Btn(skip,"Atla  ·  Boşluk")) EndIntro();
            Fill(new Rect(0,height-3,width,3),new Color(.10f,.20f,.23f));
            Fill(new Rect(0,height-3,width*Mathf.Clamp01(introTime/IntroDuration),3),Amber);
            if(introTime<.35f) Fill(new Rect(0,0,width,height),new Color(0,0,0,1-Smooth(introTime/.35f)));
        }
        Vector2 ScreenPoint(Vector3 p)
        {
            var v=sceneCamera.WorldToScreenPoint(p);
            return new Vector2(v.x/scale,(Screen.height-v.y)/scale);
        }
        void RecordPages(float panelWidth,float panelHeight,RecordSection data)
        {
            var entries=data.records;
            int count=entries==null?0:entries.Length;
            float areaWidth=panelWidth-26, areaHeight=Mathf.Max(40,panelHeight-102);
            float page=subIndex<0?0:subReturning?1-Smooth(subTime/.22f):Smooth(subTime/.26f);
            if(page<.99f)
            {
                int clicked=-1;
                GUI.BeginGroup(new Rect(13,88,areaWidth,areaHeight));
                recordListScroll=GUI.BeginScrollView(new Rect(0,0,areaWidth,areaHeight),recordListScroll,
                    new Rect(0,0,areaWidth-17,Mathf.Max(areaHeight,count*55)));
                for(int i=0;i<count;i++)
                {
                    if(entries[i]==null) continue;
                    var row=new Rect(0,i*55,areaWidth-19,48);
                    bool interactive=!entries[i].hideSubmenu;
                    bool hover=interactive && row.Contains(Event.current.mousePosition);
                    Fill(row,hover?new Color(.11f,.27f,.30f):Panel);
                    Fill(new Rect(row.x,row.y,3,row.height),Cyan);
                    Label(new Rect(9,row.y,27,row.height),(i+1).ToString("00"),button,Amber);
                    Label(new Rect(42,row.y+2,row.width-65,row.height-4),entries[i].title,skillLabel,White);
                    if(interactive) Label(new Rect(row.xMax-23,row.y,20,row.height),"›",button,Cyan);
                    if(interactive && subIndex<0 && phase==Phase.Open &&
                        GUI.Button(row,GUIContent.none,GUIStyle.none)) clicked=i;
                }
                GUI.EndScrollView(); GUI.EndGroup();
                if(clicked>=0) OpenRecord(clicked);
            }
            if(subIndex<0 || subIndex>=count || entries[subIndex]==null || page<=0) return;
            var entry=entries[subIndex];
            float offset=(1-page)*(areaWidth+14);
            GUI.BeginGroup(new Rect(13+offset,88,areaWidth,areaHeight));
            Fill(new Rect(0,0,areaWidth,areaHeight),new Color(.05f,.17f,.20f,1));
            Fill(new Rect(0,0,3,areaHeight),Cyan);
            if(!subReturning && phase==Phase.Open && Btn(new Rect(12,8,114,31),"‹  Geri")) BackToRecords();
            Label(new Rect(12,49,areaWidth-24,20),(section==0?"YETENEK":"DENEYİM")+"  /  "+(subIndex+1).ToString("00"),small,Amber);
            float titleHeight=Mathf.Max(34,record.CalcHeight(new GUIContent(entry.title??""),areaWidth-26));
            Label(new Rect(12,72,areaWidth-26,titleHeight),entry.title,record,Cyan);
            float top=78+titleHeight;
            Fill(new Rect(12,top,areaWidth-24,1),Cyan);
            float detailHeight=body.CalcHeight(new GUIContent(entry.detail??""),areaWidth-42);
            bool link=!string.IsNullOrWhiteSpace(entry.link);
            recordDetailScroll=GUI.BeginScrollView(new Rect(10,top+10,areaWidth-17,Mathf.Max(25,areaHeight-top-16)),
                recordDetailScroll,new Rect(0,0,areaWidth-36,Mathf.Max(30,detailHeight+(link?42:12))));
            Label(new Rect(3,3,areaWidth-42,detailHeight+5),entry.detail,body,White);
            if(link && Btn(new Rect(3,detailHeight+12,145,28),"Bağlantıyı aç"))
                if(entry.link.StartsWith("https://") || entry.link.StartsWith("http://") || entry.link.StartsWith("mailto:"))
                    Application.OpenURL(entry.link);
            GUI.EndScrollView(); GUI.EndGroup();
        }
        void Details()
        {
            float reveal=Reveal;
            if(reveal<.015f || section<0 || !profile || profile.sections==null || section>=profile.sections.Length) return;
            var data=profile.sections[section];
            if(data==null) return;
            float rw=Mathf.Min(370,width*.36f), rh=height-110;
            var r=new Rect(width-rw-20,65,rw,rh);
            Vector3 origin=section==1?toy.position:section==2?overhead.position:
                exteriorShip.TransformPoint(new Vector3(0,0,1.55f));
            var p=ScreenPoint(origin); var end=new Vector2(r.x,r.y+46);
            Line(p,Vector2.Lerp(p,end,reveal),2,new Color(.36f,.88f,1,.75f*reveal));
            Fill(new Rect(p.x-3,p.y-3,6,6),Cyan);
            GUI.BeginGroup(new Rect(r.x,r.y,r.width*reveal,r.height));
            Fill(new Rect(0,0,r.width,r.height),new Color(.05f,.17f,.20f,.94f));
            Fill(new Rect(0,0,3,r.height),Cyan);
            for(int i=0;i<r.height;i+=5) Fill(new Rect(3,i,r.width-3,1),new Color(.35f,.78f,.86f,.045f));
            Fill(new Rect(r.width*reveal-2,0,2,r.height),Cyan);
            if(reveal>.70f)
            {
                Label(new Rect(16,12,r.width-50,22),phase==Phase.Closing ?
                    "KAYIT KAPATILIYOR" : "HOLOGRAFİK KAYIT  /  0"+(section+1),small,Cyan);
                if(phase==Phase.Open && Btn(new Rect(r.width-40,10,28,28),"×")) Close();
                Label(new Rect(16,39,r.width-30,36),data.title,heading,White);
                if(section==0 || section==1) RecordPages(r.width,r.height,data);
                else
                {
                float introH=body.CalcHeight(new GUIContent(data.introduction??""),r.width-32);
                Label(new Rect(16,80,r.width-32,introH+4),data.introduction,body,Muted);
                float top=86+introH;
                Fill(new Rect(16,top,r.width-32,1),Cyan);
                var view=new Rect(13,top+12,r.width-24,Mathf.Max(30,r.height-top-20));
                float total=8;
                if(data.records!=null) foreach(var entry in data.records)
                {
                    if(entry==null) continue;
                    bool icon=section==2 && ContactIcons.FromLink(entry.link)!=ContactIcons.Kind.None;
                    total+=58+body.CalcHeight(new GUIContent(entry.detail??""),r.width-(icon?99:57))+
                        (string.IsNullOrEmpty(entry.link)?0:36);
                }
                scroll=GUI.BeginScrollView(view,scroll,new Rect(0,0,r.width-45,total));
                float y=0;
                if(data.records!=null) foreach(var entry in data.records)
                {
                    if(entry==null) continue;
                    var kind=section==2?ContactIcons.FromLink(entry.link):ContactIcons.Kind.None;
                    bool hasIcon=kind!=ContactIcons.Kind.None;
                    float inset=hasIcon?42:0;
                    float th=body.CalcHeight(new GUIContent(entry.detail??""),r.width-57-inset);
                    bool link=!string.IsNullOrEmpty(entry.link);
                    float ch=48+th+(link?36:0);
                    Fill(new Rect(0,y,r.width-46,ch),new Color(.07f,.21f,.24f,.92f));
                    if(hasIcon)
                    {
                        var icon=ContactIcons.Get(kind);
                        if(icon) GUI.DrawTexture(new Rect(9,y+9,32,32),icon,ScaleMode.ScaleToFit,true);
                    }
                    Label(new Rect(9+inset,y+5,r.width-64-inset,29),entry.title,record,Cyan);
                    Label(new Rect(9+inset,y+34,r.width-63-inset,th+4),entry.detail,body,White);
                    string action=kind==ContactIcons.Kind.Mail?"E-posta gönder":
                        kind==ContactIcons.Kind.GitHub?"GitHub’ı aç":"Bağlantıyı aç";
                    if(link && Btn(new Rect(9+inset,y+37+th,145,27),action))
                        if(entry.link.StartsWith("https://") || entry.link.StartsWith("http://") || entry.link.StartsWith("mailto:")) Application.OpenURL(entry.link);
                    y+=ch+9;
                }
                GUI.EndScrollView();
                }
            }
            GUI.EndGroup();
        }
        void OnGUI()
        {
            if(!sceneCamera || !grogu) return;
            scale=Mathf.Max(.25f,Mathf.Min(Screen.width/1050f,Screen.height/660f));
            width=Screen.width/scale; height=Screen.height/scale;
            var matrix=GUI.matrix; GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            Styles();
            if(introActive) IntroOverlay();
            else if(phase==Phase.Idle)
            {
                Fill(new Rect(0,0,width,61),Ink); Fill(new Rect(0,59,width,2),Amber);
                Label(new Rect(20,5,330,29),"RAZOR CREST",heading,White);
                Label(new Rect(21,34,330,20),"KOKPİT  /  KİŞİSEL PORTFOLYO",small,Amber);
                if(audioDirector && Btn(new Rect(width-145,14,125,34),audioDirector.Muted?"Ses kapalı":"Ses açık"))
                    audioDirector.Toggle();
                if(profile && !string.IsNullOrWhiteSpace(profile.displayName))
                {
                    Label(new Rect(width*.5f-135,5,270,29),profile.displayName,heading,White);
                    Label(new Rect(width*.5f-135,34,270,20),profile.role,small,Muted);
                }
                Fill(new Rect(0,height-112,width,112),Ink); Fill(new Rect(0,height-112,width,3),Amber);
                var instruction=new GUIStyle(button){fontSize=18};
                Label(new Rect(0,height-106,width,30),"Bölüm seçmek için düğmeye tıkla veya 1 / 2 / 3 tuşuna bas",instruction,White);
                float bw=Mathf.Min(260,(width-100)/3), x=(width-(3*bw+28))*.5f;
                string[] labels={"Yetenekler","Deneyimler","İletişim"};
                for(int i=0;i<3;i++)
                    if(NavigationButton(new Rect(x+i*(bw+14),height-70,bw,54),i+1,labels[i])) Select(i);
            }
            else
            {
                Label(new Rect(20,12,340,24),ExternalView?"RAZOR CREST  /  HİPERUZAY":"RAZOR CREST  /  KONTROL",small,Amber);
                Details();
            }
            GUI.matrix=matrix;
        }
    }
}
