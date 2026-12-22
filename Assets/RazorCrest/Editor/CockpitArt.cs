using UnityEngine;
using static RazorCrest.Editor.Model;

namespace RazorCrest.Editor
{
    internal static class CockpitArt
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static Vector2 P(float x,float y)=>new Vector2(x,y);
        static Material hull,panel,edge,black,leather,steel,cloth,amber,cyan,red;
        static void Materials()
        {
            hull=Mat("Cockpit graphite",new Color(.095f,.115f,.12f),.55f,.37f);
            panel=Mat("Cockpit worn panels",new Color(.22f,.245f,.24f),.5f,.4f);
            edge=Mat("Cockpit edges",new Color(.32f,.36f,.36f),.68f,.5f);
            black=Mat("Cockpit rubber",new Color(.035f,.045f,.045f),.12f,.25f);
            leather=Mat("Pilot worn leather",new Color(.16f,.085f,.047f),.12f,.35f);
            steel=Mat("Pilot beskar",new Color(.55f,.61f,.63f),.82f,.72f);
            cloth=Mat("Pilot dark weave",new Color(.075f,.085f,.085f),.08f,.2f);
            amber=Mat("Cockpit amber",new Color(1,.56f,.20f),0,0,false);
            cyan=Mat("Cockpit cyan",new Color(.32f,.83f,.88f),0,0,false);
            red=Mat("Cockpit red",new Color(.95f,.19f,.08f),0,0,false);
        }
        static void Arch(Transform root,float z,float radius,float height,Material m,float thickness)
        {
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                Vector3 p=V(radius*Mathf.Cos(a),.12f+height*Mathf.Sin(a),z);
                Vector3 q=V(radius*Mathf.Cos(b),.12f+height*Mathf.Sin(b),z);
                Rod("Curved canopy rib",root,p,q,thickness,m);
            }
        }
        static void Control(Transform root,Vector3 p,int index)
        {
            var g=Group("Console switch "+index,root,p);
            Box("Switch mount",g,V(0,0,0),V(.42f,.10f,.40f),edge,.06f);
            Box("Switch socket",g,V(0,.055f,0),V(.31f,.055f,.30f),black,.04f);
            if(index==0)
            {
                var pivot=Group("Lever pivot",g,V(0,.07f,0));
                Rod("Jump lever",pivot,Vector3.zero,V(0,.18f,-.06f),.035f,steel);
                Ball("Lever knob",pivot,V(0,.19f,-.06f),V(.16f,.16f,.16f),amber);
            }
            else
            {
                Rod("Toggle stem",g,V(0,.07f,0),V(0,.25f,-.06f),.035f,steel);
                Ball("Toggle cap",g,V(0,.26f,-.06f),V(.16f,.16f,.16f),cyan);
            }
            var c=g.gameObject.AddComponent<BoxCollider>(); c.center=V(0,.12f,0); c.size=V(.44f,.42f,.43f);
            g.gameObject.AddComponent<CockpitControl>().action=index;
        }
        static void Windows(Transform root)
        {
            var glass=new Texture2D(256,256,TextureFormat.RGBA32,true) {
                name="Atmosphere through cockpit glass",wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[256*256];
            for(int y=0;y<256;y++) for(int x=0;x<256;x++)
            {
                float u=x/255f,v=y/255f;
                float cloud=Mathf.PerlinNoise(u*3.2f+5,v*6.4f)*.65f+
                    Mathf.PerlinNoise(u*9+1,v*18)*.25f+Mathf.PerlinNoise(u*21,v*37)*.10f;
                float horizon=Mathf.Exp(-Mathf.Pow((v-.32f)*5,2));
                var col=Color.Lerp(new Color(.16f,.27f,.34f),new Color(.58f,.72f,.76f),v);
                col=Color.Lerp(col,new Color(.85f,.83f,.70f),horizon*.60f);
                col=Color.Lerp(col,new Color(.88f,.90f,.86f),Mathf.Clamp01((cloud-.48f)*2)*.58f);
                pixels[y*256+x]=col;
            }
            glass.SetPixels32(pixels); glass.Apply(true,false);
            var sky=Mat("Cockpit window sky",Color.white,0,0,false);
            sky.shader=Shader.Find("Unlit/Texture");
            sky.mainTexture=glass;
            foreach(float s in new[]{-1f,1f})
            {
                var frame=Group("Canopy side window",root,V(s*3.72f,2.62f,.54f));
                frame.localRotation=Quaternion.Euler(0,s*90,0);
                Box("Window gasket",frame,Vector3.zero,V(4.05f,2.40f,.16f),black,.14f);
                Box("Window rim",frame,V(0,0,-.09f),V(3.88f,2.25f,.12f),edge,.12f);
                var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name="Sky beyond glass"; quad.transform.SetParent(frame,false);
                quad.transform.localPosition=V(0,0,-.16f);
                quad.transform.localScale=V(3.65f,2.02f,1);
                quad.GetComponent<Renderer>().sharedMaterial=sky;
                Object.DestroyImmediate(quad.GetComponent<Collider>());
                for(int i=0;i<7;i++)
                    Ball("Window frame fastener",frame,V(-1.65f+i*.55f,-1.10f,-.16f),V(.055f,.055f,.035f),steel);
            }
        }
        static void Seat(Transform root,Vector3 pos,float width)
        {
            var g=Group("Padded flight seat",root,pos);
            Box("Seat pedestal",g,V(0,.37f,.10f),V(width*.56f,.70f,.50f),hull,.12f);
            Box("Seat cushion",g,V(0,.80f,0),V(width,.22f,.94f),leather,.13f);
            var back=Group("Seat back",g,V(0,1.36f,.40f));
            back.localRotation=Quaternion.Euler(9,0,0);
            Box("Back shell",back,V(0,0,.04f),V(width,1.18f,.23f),hull,.13f);
            Box("Back padding",back,V(0,0,-.10f),V(width*.87f,1.06f,.19f),leather,.12f);
            for(int i=0;i<4;i++)
                Box("Upholstery seam",back,V(0,-.38f+i*.24f,-.205f),V(width*.69f,.018f,.018f),black,.008f);
            Box("Head cushion",back,V(0,.66f,0),V(width*.78f,.33f,.23f),leather,.10f);
        }
        public static void Build(Transform root,out GroguActor grogu,out PilotArm arm,out Transform ball,out Transform ballEnd,out Transform overheadLight)
        {
            Materials();
            var cabin=Group("Razor Crest cockpit",root,Vector3.zero);
            Box("Deck",cabin,V(0,-.18f,0),V(8.4f,.32f,7.5f),hull,.10f);
            for(int x=0;x<12;x++) for(int z=0;z<6;z++)
                Box("Deck plating",cabin,V(-3.85f+x*.70f,0,-3.1f+z*1.2f),V(.68f,.07f,1.18f),(x+z)%3==0?panel:hull,.025f);
            Box("Rear bulkhead",cabin,V(0,2.05f,2.75f),V(8.4f,4.4f,.32f),hull,.14f);
            for(int x=0;x<8;x++)
            {
                float px=-3.65f+x*1.04f;
                Box("Rear inset panel",cabin,V(px,2.10f,2.53f),V(1.00f,3.70f,.12f),x%2==0?panel:hull,.10f);
                Box("Rear panel seam",cabin,V(px-.50f,2.1f,2.43f),V(.045f,3.75f,.04f),edge,.015f);
                for(int j=0;j<3;j++)
                    Ball("Bulkhead rivet",cabin,V(px-.37f,1.0f+j*1.15f,2.43f),V(.065f,.065f,.045f),edge);
            }
            Box("Rear hatch frame",cabin,V(0,1.93f,2.36f),V(1.6f,3.42f,.17f),edge,.17f);
            Box("Rear hatch",cabin,V(0,1.93f,2.25f),V(1.38f,3.18f,.12f),hull,.14f);
            for(int i=0;i<5;i++)
                Box("Hatch inset",cabin,V(0,1.07f+i*.43f,2.16f),V(1.02f,.065f,.045f),panel,.02f);
            foreach(float s in new[]{-1f,1f})
            {
                for(int k=0;k<3;k++)
                {
                    float x=s*(1.05f+k*.15f);
                    Rod("Rear conduit",cabin,V(x,.3f,2.30f),V(x,3.64f,2.30f),.035f,k==1?leather:edge);
                }
                for(int n=0;n<3;n++)
                {
                    float x=s*(1.22f+n*.73f);
                    Box("Rear instrument",cabin,V(x,2.55f,2.32f),V(.38f,.76f,.16f),black,.055f);
                    for(int j=0;j<5;j++)
                        Ball("Status lamp",cabin,V(x+(j%2==0?-.075f:.075f),2.27f+j*.13f,2.215f),V(.065f,.065f,.045f),j%3==0?red:j%2==0?cyan:amber);
                }
                Box("Side lower wall",cabin,V(s*3.92f,.65f,0),V(.30f,1.36f,6.8f),hull,.08f);
                for(int z=0;z<5;z++)
                {
                    float pz=-2.8f+z*1.25f;
                    Box("Side instrument panel",cabin,V(s*3.72f,1.12f,pz),V(.22f,.64f,1.15f),panel,.07f);
                    for(int j=0;j<4;j++)
                        Box("Side status lights",cabin,V(s*3.58f,1.28f,pz-.38f+j*.24f),V(.045f,.06f,.12f),j%2==0?cyan:red,.015f);
                }
                Rod("Window sill",cabin,V(s*3.75f,1.45f,-3.2f),V(s*3.75f,1.45f,2.65f),.13f,edge);
            }
            foreach(float z in new[]{-2.3f,.25f,2.30f})
                Arch(cabin,z,3.85f,4.04f,hull,.14f);
            Arch(cabin,-2.34f,3.72f,3.91f,edge,.035f);
            Windows(cabin);
            for(int i=-1;i<=1;i++)
            {
                var pos=V(i*.37f,3.72f,1.5f);
                Ball("Ceiling lamp bezel",cabin,pos,V(.34f,.32f,.22f),edge);
                Ball("Ceiling lamp",cabin,pos+V(0,0,-.10f),V(.25f,.23f,.10f),cyan);
            }
            for(int i=0;i<9;i++)
                Box("Overhead indicator",cabin,V(-.70f+i*.175f,3.44f,1.92f),V(.11f,.055f,.07f),cyan,.018f);
            Seat(cabin,V(0,0,.16f),1.16f);
            Seat(cabin,V(1.76f,0,1.0f),.87f);
            Seat(cabin,V(-1.85f,0,1.0f),.87f);
            grogu=Characters.Grogu(cabin);
            grogu.transform.localPosition=V(1.76f,1.05f,.78f);
            grogu.transform.localScale=Vector3.one*.92f;
            grogu.cup.gameObject.SetActive(false);
            arm=Pilot(cabin,out overheadLight);
            foreach(float s in new[]{-1f,1f})
            {
                var desk=Group("Side flight console",cabin,V(s*2.08f,.71f,-1.47f));
                desk.localRotation=Quaternion.Euler(16,0,0);
                Box("Console housing",desk,Vector3.zero,V(1.48f,.43f,1.72f),hull,.13f);
                Box("Console top",desk,V(0,.23f,0),V(1.40f,.075f,1.62f),panel,.06f);
                Box("Instrument glass",desk,V(0,.28f,.38f),V(1.13f,.04f,.55f),black,.04f);
                for(int j=0;j<5;j++)
                    Box("Readout stripe",desk,V(-.40f+j*.20f,.31f,.38f),V(.10f,.025f,.33f),j==3?amber:cyan,.01f);
                for(int j=0;j<6;j++)
                    Box("Keycap",desk,V(-.45f+(j%3)*.44f,.30f,-.12f-(j/3)*.30f),V(.23f,.09f,.19f),j%3==0?red:j%2==0?amber:cyan,.03f);
            }
            Control(cabin,V(-1.34f,.98f,-.52f),1);
            ball=cabin.Find("Console switch 1/Toggle cap");
            // The cap is moved independently from its stem during the Force pull.
            ballEnd=Group("Grogu toy destination",cabin,V(1.32f,1.48f,.62f));
            Control(cabin,V(-.92f,1.10f,-.88f),0);
            var jump=Group("Hyperdrive console",cabin,V(-2.40f,1.04f,-1.85f));
            for(int i=0;i<4;i++)
                Box("Hyperdrive charge lamp",jump,V(-.34f+i*.225f,.06f,.22f),V(.14f,.045f,.09f),i==3?amber:cyan,.02f);
            var dash=Group("Forward instrument coaming",cabin,V(0,.67f,-2.08f));
            Box("Instrument coaming",dash,Vector3.zero,V(3.15f,.36f,.62f),hull,.11f);
            Box("Coaming edge",dash,V(0,.17f,-.22f),V(3.12f,.07f,.13f),edge,.03f);
            for(int i=0;i<12;i++)
                Box("Instrument indicator",dash,V(-1.38f+i*.25f,.20f,.02f),V(.15f,.045f,.20f),i%5==0?red:i%3==0?amber:cyan,.02f);
            foreach(float s in new[]{-1f,1f})
            {
                Rod("Flight control stalk",cabin,V(s*.98f,.18f,-.97f),V(s*.98f,1.10f,-.76f),.052f,edge);
                Rod("Flight control grip",cabin,V(s*.98f-.12f,1.11f,-.76f),V(s*.98f+.12f,1.11f,-.76f),.085f,black);
                for(int i=0;i<4;i++)
                    Ball("Grip rib",cabin,V(s*.98f-.09f+i*.06f,1.11f,-.76f),V(.026f,.18f,.18f),leather);
            }
            return;
        }
        static PilotArm Pilot(Transform root,out Transform overheadLight)
        {
            var g=Group("Seated Mandalorian",root,Vector3.zero);
            g.localScale=V(1.25f,1.13f,1.12f);
            g.localPosition=V(0,-.10f,0);
            for(int s=-1;s<=1;s+=2)
            {
                Rod("Seated thigh",g,V(s*.25f,.98f,.0f),V(s*.32f,.85f,-.69f),.18f,cloth);
                Ball("Knee armor",g,V(s*.32f,.82f,-.72f),V(.31f,.29f,.24f),steel);
                Rod("Boot",g,V(s*.32f,.73f,-.70f),V(s*.32f,.15f,-.77f),.14f,leather);
            }
            MeshObject("Flight suit torso",g,Vector3.zero,Loft("Seated torso",new[]{
                new Vector4(.94f,.32f,.20f,.03f),new Vector4(1.19f,.37f,.23f,.02f),
                new Vector4(1.65f,.47f,.25f,.01f),new Vector4(1.94f,.48f,.22f,.01f),
                new Vector4(2.02f,.24f,.17f,.02f)}),cloth);
            Box("Belt",g,V(0,1.12f,-.01f),V(.78f,.16f,.47f),leather,.06f);
            Box("Buckle",g,V(0,1.12f,-.26f),V(.18f,.12f,.045f),steel,.025f);
            var outline=new[]{P(-.40f,.20f),P(-.20f,.29f),P(0,.15f),P(.20f,.29f),P(.40f,.20f),P(.33f,-.15f),P(.12f,-.29f),P(-.12f,-.29f),P(-.33f,-.15f)};
            Plate("Beskar chest rim",g,V(0,1.66f,-.22f),outline,.11f,edge);
            Plate("Beskar breastplate",g,V(0,1.68f,-.25f),outline,.095f,steel);
            Plate("Chest insignia",g,V(0,1.69f,-.35f),new[]{P(-.06f,.09f),P(.06f,.09f),P(.06f,-.05f),P(0,-.10f),P(-.06f,-.05f)},.02f,edge);
            foreach(float s in new[]{-1f,1f})
            {
                Plate("Angled cuirass facet",g,V(s*.22f,1.70f,-.32f),new[]{
                    P(s*-.13f,.12f),P(s*.04f,.19f),P(s*.15f,.10f),P(s*.12f,-.10f),P(s*-.07f,-.17f)},.043f,steel);
                for(int i=0;i<3;i++)
                    Tube("Sleeve seam",g,V(s*(.48f+i*.035f),1.80f,-.08f),
                        V(s*(.51f+i*.035f),1.72f,-.12f),V(s*(.56f+i*.035f),1.61f,-.14f),
                        V(s*(.59f+i*.035f),1.54f,-.11f),.008f,leather);
            }
            var strap=Box("Diagonal leather bandolier",g,V(.02f,1.62f,-.36f),V(.105f,.95f,.055f),leather,.025f);
            strap.transform.localRotation=Quaternion.Euler(0,0,-34);
            for(int i=0;i<7;i++)
            {
                float y=1.30f+i*.095f,x=(y-1.62f)*.67f;
                Rod("Bandolier clasp",g,V(x-.075f,y,-.40f),V(x+.075f,y,-.40f),.025f,edge);
            }
            for(int i=0;i<7;i++)
                Tube("Cloak folds",g,V(-.39f+i*.13f,1.97f,.16f),V(-.42f+i*.14f,1.67f,.34f),V(-.49f+i*.16f,1.2f,.38f),V(-.54f+i*.18f,.81f,.40f),.11f,cloth,.7f);
            Ball("Scarf collar",g,V(0,1.99f,0),V(.62f,.25f,.48f),cloth);
            for(int i=0;i<3;i++)
                Tube("Scarf fold",g,V(-.28f,2.02f+i*.032f,-.11f),V(-.12f,1.95f+i*.032f,-.26f),
                    V(.12f,1.96f+i*.032f,-.26f),V(.28f,2.03f+i*.032f,-.11f),.025f,cloth);
            var head=Group("Helmet",g,V(0,2.04f,0));
            head.localScale=V(1.16f,1.08f,1.12f);
            MeshObject("Beskar helmet shell",head,Vector3.zero,Loft("Helmet contoured shell",new[]{
                new Vector4(0,.22f,.19f,0),new Vector4(.08f,.29f,.24f,0),
                new Vector4(.34f,.32f,.27f,.015f),new Vector4(.52f,.30f,.26f,.02f),
                new Vector4(.66f,.22f,.20f,.025f),new Vector4(.73f,.10f,.10f,.025f),
                new Vector4(.745f,.002f,.002f,.025f)},48),steel);
            Plate("Visor surround",head,V(0,.27f,-.234f),new[]{P(-.30f,.17f),P(.30f,.17f),P(.26f,-.08f),P(.10f,-.25f),P(-.10f,-.25f),P(-.26f,-.08f)},.055f,edge);
            var visor=Mat("Obsidian visor glass",new Color(.008f,.015f,.019f),0,0,false);
            Plate("Visor horizontal",head,V(0,.36f,-.31f),new[]{P(-.29f,.045f),P(.29f,.045f),P(.25f,-.055f),P(-.25f,-.055f)},.027f,visor);
            Plate("Visor vertical",head,V(0,.20f,-.325f),new[]{P(-.066f,.16f),P(.066f,.16f),P(.053f,-.17f),P(-.053f,-.17f)},.019f,visor);
            foreach(float s in new[]{-1f,1f})
            {
                Plate("Helmet cheek facet",head,V(s*.18f,.15f,-.267f),new[]{P(s*-.08f,.13f),P(s*.10f,.17f),P(s*.075f,-.035f),P(s*-.085f,-.14f)},.032f,steel);
                Box("Helmet ear housing",head,V(s*.31f,.28f,.005f),V(.09f,.25f,.22f),edge,.055f);
                Tube("Helmet crown ridge",head,V(s*.04f,.43f,-.24f),V(s*.04f,.73f,-.11f),V(s*.04f,.76f,.09f),V(s*.04f,.49f,.25f),.018f,edge);
                Ball("Shoulder plate",g,V(s*.48f,1.87f,0),V(.36f,.30f,.45f),steel);
                Plate("Shoulder rim",g,V(s*.49f,1.85f,-.19f),new[]{P(-.16f,.07f),P(-.07f,.15f),P(.13f,.10f),P(.16f,-.04f),P(.08f,-.13f),P(-.14f,-.09f)},.045f,steel);
            }
            // The arm segments are independent so the hand can reach the overhead key.
            var a=Group("Articulated pilot arm",g,Vector3.zero).gameObject.AddComponent<PilotArm>();
            a.shoulder=Group("Shoulder pivot",g,V(-.48f,1.87f,0));
            a.rest=Group("Resting glove",g,V(-.81f,1.12f,-.58f));
            a.overhead=Group("Overhead reach",g,V(-.91f,2.57f,-.47f));
            a.upper=Group("Upper arm",g,Vector3.zero);
            Rod("Sleeve",a.upper,Vector3.zero,V(0,-.52f,0),.13f,cloth);
            a.forearm=Group("Forearm",g,Vector3.zero);
            Ball("Elbow",a.forearm,Vector3.zero,Vector3.one*.24f,leather);
            Rod("Gauntlet",a.forearm,Vector3.zero,V(0,-.49f,0),.115f,edge);
            Box("Gauntlet plate",a.forearm,V(0,-.24f,-.09f),V(.19f,.35f,.07f),steel,.04f);
            a.hand=Group("Glove",g,Vector3.zero);
            Ball("Glove palm",a.hand,V(0,-.07f,0),V(.18f,.22f,.17f),leather);
            for(int j=0;j<4;j++)
                Ball("Glove finger",a.hand,V(-.06f+j*.04f,-.17f,-.025f),V(.043f,.13f,.07f),leather);
            var other=Group("Other articulated arm",g,Vector3.zero).gameObject.AddComponent<PilotArm>();
            other.bendSide=1;
            other.shoulder=Group("Right shoulder",g,V(.48f,1.87f,0));
            other.rest=Group("Right resting glove",g,V(.79f,1.10f,-.65f));
            other.upper=Group("Right upper arm",g,Vector3.zero);
            Rod("Right sleeve",other.upper,Vector3.zero,V(0,-.52f,0),.13f,cloth);
            other.forearm=Group("Right forearm",g,Vector3.zero);
            Ball("Right elbow",other.forearm,Vector3.zero,Vector3.one*.24f,leather);
            Rod("Right gauntlet",other.forearm,Vector3.zero,V(0,-.49f,0),.115f,edge);
            Box("Right gauntlet plate",other.forearm,V(0,-.24f,-.09f),V(.19f,.35f,.07f),steel,.04f);
            other.hand=Group("Right glove",g,Vector3.zero);
            Ball("Right palm",other.hand,V(0,-.07f,0),V(.18f,.22f,.17f),leather);
            for(int j=0;j<4;j++)
                Ball("Right glove finger",other.hand,V(-.06f+j*.04f,-.17f,-.025f),V(.043f,.13f,.07f),leather);
            a.other=other;
            var switchPanel=Group("Overhead communications key",g,V(-.91f,2.71f,-.47f));
            Box("Overhead housing",switchPanel,V(0,.12f,0),V(.65f,.19f,.46f),hull,.08f);
            Box("Overhead support",switchPanel,V(0,.48f,.03f),V(.23f,.65f,.24f),edge,.06f);
            Box("Overhead key",switchPanel,V(0,0,0),V(.29f,.09f,.25f),amber,.04f);
            var col=switchPanel.gameObject.AddComponent<BoxCollider>();
            col.size=V(.65f,.4f,.46f);
            switchPanel.gameObject.AddComponent<CockpitControl>().action=2;
            overheadLight=switchPanel;
            return a;
        }
    }
}
