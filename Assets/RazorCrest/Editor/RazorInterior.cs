using UnityEngine;
using static RazorCrest.Editor.Model;

namespace RazorCrest.Editor
{
    internal static class Interior
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);

        static void Hoop(string name, Transform parent, Vector3 center, float radius, float thickness, Material mat)
        {
            var vertices = new System.Collections.Generic.List<Vector3>();
            var triangles = new System.Collections.Generic.List<int>();
            const int n = 64, m = 10;
            for (int i=0;i<n;i++) for (int j=0;j<m;j++)
            {
                float a=i*Mathf.PI*2/n, b=j*Mathf.PI*2/m;
                float r=radius+thickness*Mathf.Cos(b);
                vertices.Add(V(r*Mathf.Cos(a),r*Mathf.Sin(a),thickness*Mathf.Sin(b)));
                int p=i*m+j, q=((i+1)%n)*m+j, r1=i*m+(j+1)%m, s=((i+1)%n)*m+(j+1)%m;
                triangles.AddRange(new[] {p,q,r1,q,s,r1});
            }
            var mesh=new Mesh { name=name+" ring" };
            mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            MeshObject(name,parent,center,mesh,mat);
        }

        static void Hammock(Transform root, Material frame, Material cloth, Material rope, Material light)
        {
            var bed=Group("Grogu sleeping alcove",root,V(-3.65f,0,.42f));
            // Recess, inset panels and the upholstered suspended sling.
            Box("Alcove back",bed,V(0,2.00f,2.38f),V(3.55f,2.9f,.18f),frame,.20f);
            var inset=Mat("Alcove lining",new Color(.12f,.105f,.075f),.22f,.22f);
            Box("Alcove lining",bed,V(0,2.02f,2.25f),V(3.23f,2.54f,.10f),inset,.18f);
            Box("Alcove lamp",bed,V(0,3.24f,2.14f),V(2.84f,.07f,.09f),light,.025f);
            for (int i=0;i<5;i++)
                Box("Lining seam",bed,V(-1.28f+i*.64f,2.05f,2.18f),V(.022f,2.15f,.025f),frame,.009f);
            var verts=new System.Collections.Generic.List<Vector3>();
            var tris=new System.Collections.Generic.List<int>();
            const int nx=32,nz=14;
            for(int z=0;z<=nz;z++) for(int x=0;x<=nx;x++)
            {
                float u=x/(float)nx*2-1, v=z/(float)nz*2-1;
                float width=Mathf.Sqrt(Mathf.Max(.06f,1-u*u*.90f));
                verts.Add(V(u*1.55f, .91f+.38f*u*u+.18f*v*v, v*.72f*width));
                if(x<nx && z<nz)
                {
                    int i=z*(nx+1)+x;
                    tris.AddRange(new[] {i,i+nx+1,i+1,i+1,i+nx+1,i+nx+2});
                }
            }
            var mesh=new Mesh {name="Woven hammock sling"};
            mesh.SetVertices(verts); mesh.SetTriangles(tris,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            MeshObject("Hammock fabric",bed,Vector3.zero,mesh,cloth);
            foreach(float side in new[] {-1f,1f})
            {
                Tube("Bound hammock edge",bed,V(-1.55f,1.29f,side*.19f),V(-.75f,1.10f,side*.83f),V(.75f,1.10f,side*.83f),V(1.55f,1.29f,side*.19f),.036f,rope);
                Tube("Suspension rope",bed,V(side*1.55f,1.29f,0),V(side*1.58f,1.9f,.07f),V(side*1.52f,2.8f,.18f),V(side*1.46f,3.55f,.32f),.026f,rope);
                Ball("Anchor",bed,V(side*1.46f,3.55f,.32f),V(.17f,.13f,.17f),frame);
            }
            var lamp=Group("Alcove light",bed,V(0,2.9f,1.1f)).gameObject.AddComponent<Light>();
            lamp.type=LightType.Point; lamp.color=new Color(1,.69f,.36f); lamp.intensity=1.7f; lamp.range=4.5f;
        }

        static RazorTerminal Terminal(Transform root, int index, float x, Material frame, Material trim, Material screen, Material glow, Material warm)
        {
            var g=Group("CV terminal "+(index+1),root,V(x,0,1.58f));
            Box("Foot",g,V(0,.07f,0),V(1.02f,.14f,.72f),frame,.07f);
            Box("Stand",g,V(0,.63f,.04f),V(.29f,1.02f,.30f),trim,.07f);
            Box("Control shelf",g,V(0,1.10f,-.07f),V(1.24f,.16f,.60f),frame,.07f);
            var display=Group("Display",g,V(0,1.58f,.01f));
            display.localRotation=Quaternion.Euler(-10,0,0);
            Box("Display frame",display,Vector3.zero,V(1.24f,.78f,.17f),trim,.075f);
            Box("Display glass",display,V(0,0,-.094f),V(1.10f,.64f,.035f),screen,.035f);
            Box("Display rule",display,V(0,.235f,-.12f),V(.94f,.025f,.015f),glow,.008f);
            for(int i=0;i<4;i++)
            {
                float len=.29f+((i*3+index*2)%5)*.10f;
                Box("Data line",display,V(-.46f+len/2,.12f-i*.105f,-.12f),V(len,.018f,.015f),i==2?warm:glow,.006f);
            }
            for(int i=0;i<5;i++)
                Box("Console key",g,V(-.43f+i*.21f,1.19f,-.24f),V(.11f,.035f,.10f),i==index?warm:glow,.015f);
            var col=g.gameObject.AddComponent<BoxCollider>();
            col.center=V(0,.92f,0); col.size=V(1.28f,1.85f,.7f);
            var t=g.gameObject.AddComponent<RazorTerminal>();
            t.section=index; t.focus=Group("Camera focus",g,V(0,1.58f,0));
            return t;
        }

        public static void Details(Transform root)
        {
            var g=Group("Interior fittings",root,Vector3.zero);
            var steel=Mat("Fitting steel",new Color(.29f,.33f,.34f),.57f,.4f);
            var dark=Mat("Fitting recess",new Color(.055f,.068f,.073f),.4f,.3f);
            var brass=Mat("Fitting brass",new Color(.40f,.25f,.11f),.6f,.4f);
            var lamp=Mat("Fitting light",new Color(1,.62f,.25f),0,0,false);
            var cord=Mat("Cable jacket",new Color(.12f,.09f,.065f),.12f,.28f);
            foreach(float side in new[] {-1f,1f})
            {
                for(int i=0;i<5;i++)
                {
                    float z=-2.85f+i*1.48f;
                    var brace=Box("Angled ceiling brace",g,V(side*5.31f,4.02f,z),V(.24f,1.15f,.26f),steel,.07f);
                    brace.transform.localRotation=Quaternion.Euler(0,0,side*42);
                    var face=Box("Brace inset",g,V(side*5.22f,4.03f,z-.14f),V(.08f,.85f,.035f),dark,.015f);
                    face.transform.localRotation=Quaternion.Euler(0,0,side*42);
                    Box("Side panel inset",g,V(side*5.66f,2.15f,z),V(.07f,1.35f,1.12f),dark,.05f);
                    for(int j=0;j<4;j++)
                        Box("Side vent",g,V(side*5.60f,1.76f+j*.24f,z),V(.045f,.07f,.83f),steel,.02f);
                    Box("Floor latch",g,V(side*5.18f,.07f,z),V(.23f,.09f,.33f),brass,.03f);
                }
                for(int i=0;i<3;i++)
                {
                    float x=side*(5.30f-i*.09f);
                    Tube("Side cable",g,V(x,.16f,-3.5f),V(x,.16f,-1.2f),V(x,.16f,1.4f),V(x,.16f,3),.026f,cord);
                }
                for(int i=0;i<7;i++)
                    Box("Deck guide marking",g,V(side*4.95f,.045f,-3.0f+i*.88f),V(.055f,.02f,.35f),lamp,.009f);
            }
            for(int i=0;i<8;i++)
            {
                float x=-5.25f+i*1.5f;
                Box("Bulkhead access plate",g,V(x,.65f,3.05f),V(1.19f,.84f,.12f),dark,.08f);
                for(int j=0;j<3;j++)
                    Box("Access grooves",g,V(x-.36f+j*.36f,.65f,2.98f),V(.09f,.50f,.04f),steel,.018f);
                for(float s=-1;s<=1;s+=2)
                    Ball("Fastener",g,V(x+s*.61f,3.55f,2.83f),V(.085f,.085f,.04f),brass);
            }
            // A padded roll and stitched seams make the sleeping sling feel lived in.
            var padding=Mat("Alcove padding",new Color(.32f,.245f,.14f),0,.15f);
            var pad=Ball("Hammock cushion",g,V(-3.65f,1.02f,.66f),V(2.18f,.24f,1.05f),padding);
            pad.transform.localRotation=Quaternion.Euler(0,0,0);
            for(int i=0;i<7;i++)
                Tube("Cushion seam",g,V(-4.5f+i*.28f,1.10f,.30f),V(-4.5f+i*.28f,1.15f,.45f),
                    V(-4.5f+i*.28f,1.15f,.82f),V(-4.5f+i*.28f,1.10f,.98f),.008f,cord);
            var rim=Group("Alcove surround",g,V(-3.65f,0,2.52f));
            foreach(float s in new[] {-1f,1f})
            {
                Box("Alcove side rail",rim,V(s*1.69f,2.0f,0),V(.13f,2.65f,.18f),steel,.045f);
                var corner=Box("Alcove angled corner",rim,V(s*1.54f,3.27f,0),V(.16f,.48f,.18f),steel,.04f);
                corner.transform.localRotation=Quaternion.Euler(0,0,s*40);
            }
        }

        public static RazorTerminal[] Build(Transform root)
        {
            var hull=Mat("Hull graphite",new Color(.105f,.135f,.15f),.55f,.38f);
            var panels=Mat("Hull panels",new Color(.23f,.27f,.28f),.5f,.37f);
            var panels2=Mat("Hull alternate",new Color(.16f,.19f,.20f),.53f,.32f);
            var trim=Mat("Machined trim",new Color(.36f,.40f,.40f),.68f,.46f);
            var dark=Mat("Recesses",new Color(.045f,.062f,.071f),.30f,.28f);
            var cloth=Mat("Hammock canvas",new Color(.29f,.25f,.17f),0,.13f);
            var rope=Mat("Canvas binding",new Color(.46f,.36f,.22f),.08f,.2f);
            var amber=Mat("Amber lamps",new Color(1,.54f,.17f),0,0,false);
            var blue=Mat("Terminal glow",new Color(.24f,.76f,.82f),0,0,false);
            var glass=Mat("Terminal glass",new Color(.018f,.095f,.11f),.25f,.55f);
            var ship=Group("Razor Crest · interior",root,Vector3.zero);
            Box("Deck foundation",ship,V(0,-.21f,0),V(12,.36f,7.6f),hull,.12f);
            for(int x=0;x<10;x++) for(int z=0;z<6;z++)
            {
                float px=-5.4f+x*1.2f, pz=-3.12f+z*1.25f;
                Box("Deck plate",ship,V(px,-.015f,pz),V(1.175f,.085f,1.22f),(x+z)%3==0?panels:panels2,.035f);
            }
            for(int x=0;x<8;x++)
            {
                float px=-5.25f+x*1.5f;
                Box("Aft bulkhead",ship,V(px,2.22f,3.30f),V(1.48f,4.5f,.35f),x%2==0?panels2:panels,.12f);
                Box("Bulkhead rib",ship,V(px-.72f,2.20f,3.05f),V(.16f,4.45f,.30f),hull,.055f);
                Box("Rib highlight",ship,V(px-.72f,2.2f,2.88f),V(.035f,3.85f,.035f),trim,.012f);
                Box("Upper service panel",ship,V(px,3.92f,3.04f),V(1.23f,.42f,.15f),dark,.06f);
                for(int j=0;j<4;j++)
                    Box("Vent fin",ship,V(px-.44f+j*.29f,3.92f,2.94f),V(.13f,.25f,.06f),trim,.025f);
            }
            foreach(float side in new[] {-1f,1f})
            {
                for(int z=0;z<5;z++)
                {
                    float pz=-2.85f+z*1.48f;
                    Box("Side hull",ship,V(side*5.88f,2.18f,pz),V(.35f,4.45f,1.47f),z%2==0?panels:panels2,.09f);
                    Box("Side rib",ship,V(side*5.64f,2.15f,pz-.70f),V(.27f,4.4f,.16f),hull,.055f);
                    Box("Side running light",ship,V(side*5.59f,.55f,pz),V(.035f,.055f,1.10f),amber,.015f);
                }
                Box("Deck edge rail",ship,V(side*5.38f,.09f,0),V(.09f,.07f,7.1f),trim,.025f);
            }
            for(int i=0;i<5;i++)
            {
                float pz=-2.9f+i*1.48f;
                Box("Overhead crossbeam",ship,V(0,4.45f,pz),V(11.7f,.28f,.26f),hull,.08f);
                Box("Ceiling strip",ship,V(0,4.27f,pz),V(3.1f,.035f,.13f),amber,.015f);
            }
            // Visible conduits follow the rear wall.
            for(int j=0;j<3;j++)
                Tube("Aft conduit",ship,V(-5.45f,3.55f-j*.12f,2.94f),V(-2.5f,3.72f-j*.12f,2.94f),V(2.6f,3.72f-j*.12f,2.94f),V(5.45f,3.55f-j*.12f,2.94f),.036f,j==1?rope:hull);
            // Small aft viewport with a painted starfield and a distant moon.
            var port=Group("Aft viewport",ship,V(0,2.72f,2.97f));
            var disk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disk.name="Viewport night"; disk.transform.SetParent(port,false);
            disk.transform.localPosition=Vector3.zero; disk.transform.localRotation=Quaternion.Euler(90,0,0);
            disk.transform.localScale=V(1.48f,.035f,1.48f); disk.GetComponent<Renderer>().sharedMaterial=dark;
            Object.DestroyImmediate(disk.GetComponent<Collider>());
            Hoop("Viewport rim",port,V(0,0,-.07f),.77f,.085f,trim);
            Hoop("Viewport inset",port,V(0,0,-.10f),.66f,.018f,blue);
            var rng=new System.Random(24);
            for(int i=0;i<32;i++)
            {
                float a=(float)rng.NextDouble()*Mathf.PI*2, r=Mathf.Sqrt((float)rng.NextDouble())*.62f;
                float s=.012f+(float)rng.NextDouble()*.015f;
                Ball("Distant light",port,V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,-.045f),Vector3.one*s,blue);
            }
            var moon=Mat("Distant world",new Color(.19f,.36f,.42f),.18f,.38f);
            Ball("Distant world",port,V(.23f,-.18f,-.06f),V(.38f,.38f,.10f),moon);
            Hammock(ship,hull,cloth,rope,amber);
            var terminals=new[] {
                Terminal(ship,0,-1.65f,hull,trim,glass,blue,amber),
                Terminal(ship,1,-.27f,hull,trim,glass,blue,amber),
                Terminal(ship,2,1.11f,hull,trim,glass,blue,amber) };
            var key=Group("Warm key",root,V(-3,4,-4)).gameObject.AddComponent<Light>();
            key.type=LightType.Directional; key.color=new Color(1,.79f,.57f); key.intensity=1.05f;
            key.transform.rotation=Quaternion.Euler(38,-25,0); key.shadows=LightShadows.Soft;
            var fill=Group("Cool fill",root,V(2,3,-3)).gameObject.AddComponent<Light>();
            fill.type=LightType.Directional; fill.color=new Color(.54f,.76f,1); fill.intensity=.65f;
            fill.transform.rotation=Quaternion.Euler(28,155,0);
            var practical=Group("Console light",root,V(0,2.5f,.3f)).gameObject.AddComponent<Light>();
            practical.type=LightType.Point; practical.color=new Color(.32f,.74f,1); practical.intensity=1.2f; practical.range=5;
            Details(ship);
            return terminals;
        }
    }
}
