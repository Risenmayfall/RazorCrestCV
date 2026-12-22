using UnityEngine;
using UnityEngine.Rendering;

namespace RazorCrest
{
    [RequireComponent(typeof(Camera))]
    public class HyperspaceRenderer : MonoBehaviour
    {
        public CockpitExperience experience;
        Material material;
        Camera cam;
        Bounds hullBounds;
        bool boundsReady;
        float travel;
        readonly Light[] engineLights=new Light[2];
        struct Star
        {
            public Vector2 direction;
            public float phase, speed, width, length, brightness;
        }
        Star[] stars;
        void Awake()
        {
            cam=GetComponent<Camera>();
            var shader=Shader.Find("Hidden/Internal-Colored");
            if(!shader) return;
            material=new Material(shader) { hideFlags=HideFlags.HideAndDontSave };
            material.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_Cull",(int)CullMode.Off);
            material.SetInt("_ZWrite",0);
            material.SetInt("_ZTest",(int)CompareFunction.Always);
            var random=new System.Random(817);
            float R()=> (float)random.NextDouble();
            stars=new Star[1050];
            for(int i=0;i<stars.Length;i++)
            {
                float a=R()*Mathf.PI*2;
                stars[i]=new Star {
                    direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a)), phase=R(),
                    speed=.65f+R()*.95f, width=.0007f+R()*R()*.0022f,
                    length=.55f+R()*.85f, brightness=.42f+R()*.58f };
            }
        }
        void Start()
        {
            if(!experience || !experience.exteriorShip) return;
            for(int i=0;i<2;i++)
            {
                var go=new GameObject("Hyperspace engine light");
                go.transform.SetParent(experience.exteriorShip,false);
                go.transform.localPosition=new Vector3(i==0?-2.55f:2.55f,.32f,1.92f);
                var l=go.AddComponent<Light>();
                l.type=LightType.Point; l.color=new Color(.28f,.67f,1);
                l.range=3.5f; l.intensity=0; l.shadows=LightShadows.None;
                engineLights[i]=l;
            }
        }
        void Update()
        {
            if(!experience) return;
            float warp=experience.WarpStrength;
            travel+=Time.unscaledDeltaTime*warp*1.65f;
            for(int i=0;i<2;i++) if(engineLights[i])
                engineLights[i].intensity=warp*(4.5f+1.3f*Mathf.Sin(Time.unscaledTime*21+i*2));
        }
        static void Vertex(Vector2 p,Color c) { GL.Color(c); GL.Vertex3(p.x,p.y,0); }
        static void FullFrame(Color c)
        {
            Vertex(new Vector2(0,0),c); Vertex(new Vector2(1,0),c);
            Vertex(new Vector2(1,1),c); Vertex(new Vector2(0,1),c);
        }
        static void Streak(Vector2 a,Vector2 b,Vector2 side,Color bright)
        {
            var dim=new Color(bright.r,bright.g,bright.b,bright.a*.025f);
            Vertex(a-side*.08f,dim); Vertex(b-side,bright);
            Vertex(b+side,bright); Vertex(a+side*.08f,dim);
        }
        static void Beam(Vector2 a,Vector2 b,Vector2 side,Color color)
        {
            for(int i=0;i<5;i++)
            {
                float t=i/5f, u=(i+1)/5f;
                Vector2 p=Vector2.Lerp(a,b,t), q=Vector2.Lerp(a,b,u);
                float w0=Mathf.Sin((.15f+t*.85f)*Mathf.PI)*.8f+.12f;
                float w1=Mathf.Sin((.15f+u*.85f)*Mathf.PI)*.8f+.12f;
                var c0=new Color(color.r,color.g,color.b,color.a*(1-t)*(1-t));
                var c1=new Color(color.r,color.g,color.b,color.a*(1-u)*(1-u));
                var edge0=new Color(color.r,color.g,color.b,0);
                Vertex(p-side*w0,edge0); Vertex(q-side*w1,edge0);
                Vertex(q,c1); Vertex(p,c0);
                Vertex(p,c0); Vertex(q,c1);
                Vertex(q+side*w1,edge0); Vertex(p+side*w0,edge0);
            }
        }
        static void Glow(Vector2 center,float radius,float aspect,Color color)
        {
            var clear=new Color(color.r,color.g,color.b,0);
            for(int i=0;i<24;i++)
            {
                float a=i*Mathf.PI*2/24, b=(i+1)*Mathf.PI*2/24;
                Vector2 p=center+new Vector2(Mathf.Cos(a)/aspect,Mathf.Sin(a))*radius;
                Vector2 q=center+new Vector2(Mathf.Cos(b)/aspect,Mathf.Sin(b))*radius;
                Vertex(center,color); Vertex(p,clear); Vertex(q,clear); Vertex(center,color);
            }
        }
        Rect ShipRect()
        {
            if(!boundsReady)
            {
                var hull=experience.exteriorShip.GetComponentsInChildren<Renderer>();
                if(hull.Length==0) return new Rect();
                hullBounds=hull[0].bounds;
                foreach(var r in hull) hullBounds.Encapsulate(r.bounds);
                hullBounds.center-=experience.exteriorShip.position;
                boundsReady=true;
            }
            var b=hullBounds; b.center+=experience.exteriorShip.position;
            float x0=1,y0=1,x1=0,y1=0;
            for(int i=0;i<8;i++)
            {
                var p=cam.WorldToViewportPoint(b.center+Vector3.Scale(b.extents,
                    new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                if(p.z<=0) continue;
                x0=Mathf.Min(x0,p.x); x1=Mathf.Max(x1,p.x);
                y0=Mathf.Min(y0,p.y); y1=Mathf.Max(y1,p.y);
            }
            return Rect.MinMaxRect(x0-.012f,y0-.012f,x1+.012f,y1+.012f);
        }
        static bool OverShip(Rect r,Vector2 p)
        {
            if(r.width<=0 || r.height<=0) return false;
            float x=(p.x-r.center.x)/(r.width*.5f), y=(p.y-r.center.y)/(r.height*.5f);
            return x*x+y*y<1;
        }
        void OnPostRender()
        {
            if(!material || !experience || stars==null) return;
            float warp=experience.WarpStrength, flash=experience.TransitionFlash;
            if((!experience.ExternalView || warp<.001f) && flash<.001f) return;
            Rect ship=experience.ExternalView?ShipRect():new Rect();
            float aspect=(float)Screen.width/Screen.height;
            Vector2 center=new Vector2(.5f,.52f);
            material.SetPass(0);
            GL.PushMatrix(); GL.LoadOrtho(); GL.Begin(GL.QUADS);
            if(experience.ExternalView && warp>0)
            {
                for(int i=0;i<stars.Length;i++)
                {
                    var star=stars[i];
                    float phase=Mathf.Repeat(star.phase+travel*star.speed,1);
                    float r=.035f+phase*phase*1.55f;
                    float len=(.022f+phase*phase*.68f)*warp*star.length;
                    Vector2 dir=star.direction;
                    Vector2 a=center+new Vector2(dir.x*r/aspect,dir.y*r);
                    Vector2 b=center+new Vector2(dir.x*(r+len)/aspect,dir.y*(r+len));
                    Vector2 mid=(a+b)*.5f;
                    if(OverShip(ship,a) || OverShip(ship,b) || OverShip(ship,mid)) continue;
                    Vector2 side=new Vector2(-dir.y/aspect,dir.x)*star.width*(.5f+phase);
                    float alpha=warp*star.brightness;
                    if(i%3==0)
                        Streak(a,b,side*3.5f,new Color(.27f,.59f,1,alpha*.17f));
                    Streak(a,b,side,new Color(.72f+phase*.27f,.86f+phase*.13f,1,alpha));
                }
                for(int i=0;i<2;i++)
                {
                    float s=i==0?-1:1;
                    var p=cam.WorldToViewportPoint(experience.exteriorShip.TransformPoint(new Vector3(s*2.55f,.32f,1.75f)));
                    Vector2 a=new Vector2(p.x,p.y), dir=(a-center).normalized;
                    if(dir.sqrMagnitude<.01f) dir=Vector2.down;
                    Vector2 side=new Vector2(-dir.y,dir.x);
                    Vector2 tail=a+dir*(.10f+warp*.46f);
                    Beam(a,tail,side*.048f*warp,new Color(.12f,.38f,1,.40f*warp));
                    Beam(a,tail,side*.024f*warp,new Color(.25f,.68f,1,.85f*warp));
                    Beam(a,Vector2.Lerp(a,tail,.77f),side*.008f*warp,new Color(.77f,.94f,1,.98f*warp));
                    for(int j=0;j<4;j++)
                    {
                        float offset=(j-1.5f)*.007f*warp;
                        float flicker=Mathf.Sin(Time.unscaledTime*17+j*2+i)*.006f*warp;
                        Vector2 start=a+side*offset;
                        Vector2 end=Vector2.Lerp(a,tail,.48f+j*.12f)+side*(offset*2+flicker);
                        Beam(start,end,side*.0025f*warp,new Color(.55f,.85f,1,.72f*warp));
                    }
                    Glow(a,.055f*warp,aspect,new Color(.19f,.56f,1,.42f*warp));
                    Glow(a,.023f*warp,aspect,new Color(.73f,.92f,1,.9f*warp));
                    Glow(a,.009f*warp,aspect,new Color(1,1,1,warp));
                }
                Glow(center,.085f*warp,aspect,new Color(.40f,.67f,1,.10f*warp));
            }
            if(flash>0)
            {
                Glow(center,.65f,aspect,new Color(.66f,.84f,1,flash));
                FullFrame(new Color(.85f,.93f,1,flash));
            }
            GL.End(); GL.PopMatrix();
        }
        void OnDestroy()
        {
            if(material) Destroy(material);
            foreach(var light in engineLights) if(light) Destroy(light.gameObject);
        }
    }
}
