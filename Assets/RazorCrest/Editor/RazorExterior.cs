using System.Collections.Generic;
using UnityEngine;
using static RazorCrest.Editor.Model;

namespace RazorCrest.Editor
{
    internal static class Exterior
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);

        static Mesh HullMesh(string name, Vector4[] rings)
        {
            // Rings contain longitudinal position, half width, half height and vertical offset.
            var profile=new[] {new Vector2(.70f,1),new Vector2(-.70f,1),new Vector2(-1,.55f),new Vector2(-1,-.55f),
                new Vector2(-.70f,-1),new Vector2(.70f,-1),new Vector2(1,-.55f),new Vector2(1,.55f)};
            var vertices=new List<Vector3>(); var tris=new List<int>();
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
            {
                int i=vertices.Count; vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
                tris.AddRange(new[] {i,i+1,i+2,i+2,i+1,i+3});
            }
            Vector3 At(int r,int p)
            {
                var k=rings[r]; var q=profile[p%8]; return V(q.x*k.y,q.y*k.z+k.w,k.x);
            }
            for(int r=0;r<rings.Length-1;r++) for(int p=0;p<8;p++)
                Face(At(r,p),At(r,p+1),At(r+1,p),At(r+1,p+1));
            for(int p=1;p<7;p++)
            {
                int i=vertices.Count;vertices.Add(At(0,0));vertices.Add(At(0,p+1));vertices.Add(At(0,p));tris.AddRange(new[] {i,i+1,i+2});
                i=vertices.Count;vertices.Add(At(rings.Length-1,0));vertices.Add(At(rings.Length-1,p));vertices.Add(At(rings.Length-1,p+1));tris.AddRange(new[] {i,i+1,i+2});
            }
            var mesh=new Mesh {name=name};mesh.SetVertices(vertices);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }

        static void Ring(Transform parent,Vector3 center,float radius,float thickness,Material mat,string name)
        {
            var vertices=new List<Vector3>();var tris=new List<int>();
            const int n=48,m=8;
            for(int i=0;i<n;i++) for(int j=0;j<m;j++)
            {
                float a=2*Mathf.PI*i/n,b=2*Mathf.PI*j/m,r=radius+thickness*Mathf.Cos(b);
                vertices.Add(V(r*Mathf.Cos(a),r*Mathf.Sin(a),thickness*Mathf.Sin(b)));
                int p=i*m+j,q=((i+1)%n)*m+j,k=i*m+(j+1)%m,s=((i+1)%n)*m+(j+1)%m;
                tris.AddRange(new[] {p,q,k,q,s,k});
            }
            var mesh=new Mesh {name=name};mesh.SetVertices(vertices);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            MeshObject(name,parent,center,mesh,mat);
        }

        public static void Details(Transform ship)
        {
            var detail=Group("Exterior surface details",ship,Vector3.zero);
            var edge=Mat("Exterior edge",new Color(.23f,.27f,.29f),.65f,.46f);
            var silver=Mat("Exterior alloy",new Color(.39f,.43f,.44f),.63f,.45f);
            var dark=Mat("Exterior recess",new Color(.065f,.081f,.088f),.45f,.38f);
            var orange=Mat("Exterior orange",new Color(.66f,.24f,.055f),.38f,.4f);
            var glass=Mat("Cockpit glass",new Color(.025f,.095f,.12f),.7f,.76f);
            Box("Aft ramp frame",ship,V(0,-.02f,2.91f),V(1.84f,.94f,.12f),edge,.09f);
            Box("Aft ramp inset",ship,V(0,-.03f,2.99f),V(1.60f,.75f,.08f),dark,.06f);
            for(int i=0;i<6;i++)
                Box("Aft ramp rib",ship,V(0,-.32f+i*.115f,3.04f),V(1.40f,.055f,.045f),silver,.018f);
            foreach(float s in new[]{-1f,1f})
            {
                Box("Aft marker housing",ship,V(s*1.10f,.12f,2.94f),V(.20f,.46f,.12f),dark,.035f);
                for(int j=0;j<3;j++)
                    Box("Aft marker light",ship,V(s*1.10f,-.02f+j*.14f,3.01f),V(.12f,.07f,.035f),orange,.015f);
            }
            for(int i=0;i<4;i++)
            {
                float x=-.72f+i*.48f;
                var rim=Box("Forward glazing frame",detail,V(x,.23f,-3.53f),V(.45f,.30f,.07f),edge,.035f);
                rim.transform.localRotation=Quaternion.Euler(32,0,0);
                var pane=Box("Forward glazing",detail,V(x,.24f,-3.57f),V(.37f,.22f,.035f),glass,.026f);
                pane.transform.localRotation=Quaternion.Euler(32,0,0);
            }
            var cross=Box("Canopy cross frame",detail,V(0,.69f,-2.52f),V(1.43f,.045f,.065f),edge,.02f);
            cross.transform.localRotation=Quaternion.Euler(-14,0,0);
            var center=Box("Canopy center frame",detail,V(0,.69f,-2.52f),V(.052f,.055f,1.33f),edge,.02f);
            center.transform.localRotation=Quaternion.Euler(-14,0,0);
            foreach(float side in new[] {-1f,1f})
            {
                for(int i=0;i<7;i++)
                {
                    float z=-1.62f+i*.59f;
                    Box("Dorsal tile border",detail,V(side*.97f,.78f,z),V(.40f,.075f,.52f),dark,.035f);
                    Box("Dorsal tile",detail,V(side*.97f,.825f,z),V(.34f,.06f,.45f),i%3==0?edge:silver,.025f);
                    if(i%2==0) Box("Tile index",detail,V(side*.97f,.86f,z-.12f),V(.21f,.018f,.035f),orange,.008f);
                }
                for(int i=0;i<5;i++)
                {
                    float z=-1.6f+i*.78f;
                    Box("Hull side plate",detail,V(side*1.58f,-.15f,z),V(.07f,.37f,.68f),i%2==0?edge:silver,.03f);
                    for(int j=0;j<3;j++)
                        Box("Hull vent groove",detail,V(side*1.624f,-.15f,z-.20f+j*.2f),V(.018f,.24f,.045f),dark,.008f);
                }
                for(int j=0;j<3;j++)
                {
                    float z=-.95f+j*.72f;
                    Box("Nacelle service strip",detail,V(side*2.55f,.91f,z),V(.40f,.075f,.60f),edge,.045f);
                    Box("Nacelle inset",detail,V(side*2.55f,.953f,z),V(.24f,.025f,.42f),dark,.018f);
                }
                for(int i=0;i<3;i++)
                    Ball("Hull fastener",detail,V(side*1.63f,.35f,-1.1f+i*1.25f),V(.045f,.065f,.065f),edge);
            }
            for(int i=0;i<3;i++)
            {
                float z=-1.52f+i*.48f;
                Box("Forward dorsal hatch",detail,V(0,.76f+i*.028f,z),V(1.25f,.075f,.39f),edge,.035f);
                for(int j=0;j<4;j++)
                    Box("Hatch grille",detail,V(-.42f+j*.28f,.81f+i*.028f,z),V(.10f,.025f,.23f),dark,.012f);
            }
            foreach(var t in detail.GetComponentsInChildren<Transform>(true)) t.gameObject.layer=8;
        }

        public static void Build(Transform root,out Transform view,out Transform look)
        {
            var silver=Mat("Exterior alloy",new Color(.39f,.43f,.44f),.63f,.45f);
            var dark=Mat("Exterior recess",new Color(.065f,.081f,.088f),.45f,.38f);
            var edge=Mat("Exterior edge",new Color(.23f,.27f,.29f),.65f,.46f);
            var orange=Mat("Exterior orange",new Color(.66f,.24f,.055f),.38f,.4f);
            var glass=Mat("Cockpit glass",new Color(.025f,.095f,.12f),.7f,.76f);
            var glow=Mat("Engine glow",new Color(.30f,.76f,1),0,0,false);
            var ship=Group("Razor Crest · exterior",root,V(38,0,0));
            MeshObject("Faceted fuselage",ship,Vector3.zero,HullMesh("Razor Crest fuselage",new[] {
                new Vector4(-3.7f,.52f,.27f,-.10f),new Vector4(-3.28f,1.11f,.45f,-.03f),
                new Vector4(-2.18f,1.53f,.72f,0),new Vector4(.8f,1.58f,.86f,0),
                new Vector4(2.45f,1.35f,.75f,0),new Vector4(2.9f,1.08f,.57f,0) }),silver);
            var canopy=Group("Cockpit canopy",ship,V(0,.55f,-2.52f));
            var glassTop=Box("Canopy glass",canopy,V(0,.06f,0),V(1.47f,.20f,1.40f),glass,.10f);
            glassTop.transform.localRotation=Quaternion.Euler(-14,0,0);
            for(float side=-1;side<=1;side+=2)
            {
                var bar=Box("Canopy frame",canopy,V(side*.69f,.10f,0),V(.075f,.14f,1.48f),edge,.025f);
                bar.transform.localRotation=Quaternion.Euler(-14,0,0);
                var stripe=Box("Identification stripe",ship,V(side*1.535f,.21f,-.12f),V(.035f,.20f,3.9f),orange,.014f);
                Box("Side recessed panel",ship,V(side*1.55f,-.23f,.35f),V(.05f,.38f,2.2f),dark,.02f);
                for(int j=0;j<6;j++)
                    Box("Side panel ribs",ship,V(side*1.59f,-.22f,-.57f+j*.37f),V(.055f,.28f,.08f),edge,.018f);
                Box("Engine pylon",ship,V(side*1.92f,.10f,.35f),V(1.45f,.42f,1.62f),edge,.12f);
                var engine=Group("Engine nacelle",ship,V(side*2.55f,.32f,.14f));
                Rod("Nacelle shell",engine,V(0,0,-1.48f),V(0,0,1.55f),.60f,silver);
                Rod("Intake recess",engine,V(0,0,-1.64f),V(0,0,-1.48f),.51f,dark);
                Ring(engine,V(0,0,-1.66f),.55f,.075f,edge,"Intake rim");
                Ring(engine,V(0,0,-1.68f),.37f,.024f,orange,"Intake detail");
                Rod("Engine core",engine,V(0,0,-1.72f),V(0,0,-1.63f),.20f,edge);
                for(int j=0;j<8;j++)
                {
                    float a=2*Mathf.PI*j/8;
                    Rod("Intake vane",engine,V(Mathf.Cos(a)*.22f,Mathf.Sin(a)*.22f,-1.69f),
                        V(Mathf.Cos(a+.22f)*.45f,Mathf.Sin(a+.22f)*.45f,-1.69f),.025f,edge);
                }
                for(int j=0;j<3;j++) Ring(engine,V(0,0,.25f+j*.48f),.60f,.034f,edge,"Nacelle band");
                Rod("Exhaust recess",engine,V(0,0,1.55f),V(0,0,1.68f),.49f,dark);
                Ring(engine,V(0,0,1.69f),.38f,.045f,glow,"Exhaust glow");
                var fin=Box("Aft stabilizer",ship,V(side*1.10f,.96f,2.05f),V(.16f,.75f,1.22f),edge,.07f);
                fin.transform.localRotation=Quaternion.Euler(12,0,side*9);
            }
            for(int i=0;i<5;i++)
                Box("Dorsal hull panels",ship,V(0,.86f,.0f+i*.47f),V(1.4f,.10f,.39f),i%2==0?edge:silver,.04f);
            Details(ship);
            var stars=Mat("Exterior stars",new Color(.67f,.79f,.94f),0,0,false);
            var rand=new System.Random(83);
            var sv=new List<Vector3>();var st=new List<int>();
            for(int i=0;i<1300;i++)
            {
                float a=(float)rand.NextDouble()*Mathf.PI*2,y=(float)rand.NextDouble()*2-1,r=Mathf.Sqrt(1-y*y);
                var p=V(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r)*34;
                float d=.012f+Mathf.Pow((float)rand.NextDouble(),4)*.06f;int k=sv.Count;
                sv.Add(p+V(-d,0,0));sv.Add(p+V(0,d,0));sv.Add(p+V(d,0,0));sv.Add(p+V(0,-d,0));
                st.AddRange(new[] {k,k+1,k+2,k,k+2,k+3,k+2,k+1,k,k+3,k+2,k});
            }
            var starMesh=new Mesh {name="Exterior star field"};starMesh.SetVertices(sv);starMesh.SetTriangles(st,0);starMesh.RecalculateBounds();
            MeshObject("Star field",ship,Vector3.zero,starMesh,stars);
            view=Group("Exterior camera position",ship,V(4.6f,3,-6.7f));
            look=Group("Exterior camera target",ship,V(0,.05f,0));
            foreach(var t in ship.GetComponentsInChildren<Transform>(true)) t.gameObject.layer=8;
        }
    }
}
