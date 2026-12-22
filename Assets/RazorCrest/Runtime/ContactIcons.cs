using UnityEngine;

namespace RazorCrest
{
    public static class ContactIcons
    {
        static Texture2D github, mail;
        public enum Kind { None, GitHub, Mail }
        public static Kind FromLink(string link)
        {
            if(string.IsNullOrWhiteSpace(link)) return Kind.None;
            if(link.StartsWith("mailto:",System.StringComparison.OrdinalIgnoreCase)) return Kind.Mail;
            if(System.Uri.TryCreate(link,System.UriKind.Absolute,out var uri) &&
                (uri.Host.Equals("github.com",System.StringComparison.OrdinalIgnoreCase) ||
                 uri.Host.Equals("www.github.com",System.StringComparison.OrdinalIgnoreCase))) return Kind.GitHub;
            return Kind.None;
        }
        static float Segment(Vector2 p,Vector2 a,Vector2 b)
        {
            Vector2 d=b-a;
            return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude));
        }
        static float Cross(Vector2 a,Vector2 b) => a.x*b.y-a.y*b.x;
        static bool Triangle(Vector2 p,Vector2 a,Vector2 b,Vector2 c)
        {
            float x=Cross(b-a,p-a), y=Cross(c-b,p-b), z=Cross(a-c,p-c);
            return (x>=0 && y>=0 && z>=0) || (x<=0 && y<=0 && z<=0);
        }
        static bool Pixel(Kind kind,Vector2 p)
        {
            if(kind==Kind.Mail)
            {
                Vector2 a=new Vector2(-.70f,-.45f), b=new Vector2(.70f,-.45f);
                Vector2 c=new Vector2(.70f,.45f), d=new Vector2(-.70f,.45f);
                float edge=Mathf.Min(Mathf.Min(Segment(p,a,b),Segment(p,b,c)),
                    Mathf.Min(Segment(p,c,d),Segment(p,d,a)));
                float fold=Mathf.Min(Segment(p,a,new Vector2(0,.10f)),Segment(p,new Vector2(0,.10f),b));
                return edge<.085f || fold<.075f;
            }
            if(p.sqrMagnitude>.91f*.91f) return false;
            bool head=(p.x*p.x/.46f/.46f+(p.y+.04f)*(p.y+.04f)/.36f/.36f)<1;
            bool ears=Triangle(p,new Vector2(-.48f,-.10f),new Vector2(-.46f,-.62f),new Vector2(-.12f,-.35f)) ||
                      Triangle(p,new Vector2(.48f,-.10f),new Vector2(.46f,-.62f),new Vector2(.12f,-.35f));
            bool body=Mathf.Abs(p.x)<.22f && p.y>.13f && p.y<.88f;
            bool tail=Segment(p,new Vector2(-.12f,.58f),new Vector2(-.49f,.40f))<.10f ||
                      Segment(p,new Vector2(-.49f,.40f),new Vector2(-.63f,.21f))<.09f;
            return !(head || ears || body || tail);
        }
        static Texture2D Make(Kind kind)
        {
            const int size=64, samples=3;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,false) {
                name=kind+" contact icon",hideFlags=HideFlags.HideAndDontSave,
                filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                int count=0;
                for(int sy=0;sy<samples;sy++) for(int sx=0;sx<samples;sx++)
                {
                    var p=new Vector2(((x+(sx+.5f)/samples)/size)*2-1,
                        1-((y+(sy+.5f)/samples)/size)*2);
                    if(Pixel(kind,p)) count++;
                }
                pixels[y*size+x]=new Color32(112,227,244,(byte)(255*count/(samples*samples)));
            }
            tex.SetPixels32(pixels); tex.Apply(false,true); return tex;
        }
        public static Texture2D Get(Kind kind)
        {
            if(kind==Kind.GitHub) return github ? github : (github=Make(kind));
            if(kind==Kind.Mail) return mail ? mail : (mail=Make(kind));
            return null;
        }
    }
}
