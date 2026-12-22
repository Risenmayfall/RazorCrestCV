using UnityEditor;
using UnityEngine;

namespace RazorCrest.Editor
{
    internal static class RazorFinish
    {
        public static void ApplySurface(Transform root, Object library)
        {
            const int size=256;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,true) {
                name="Brushed metal grain",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4 };
            var pixels=new Color32[size*size];
            var random=new System.Random(420);
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float coarse=Mathf.PerlinNoise(x*.035f,y*.035f);
                float grain=Mathf.PerlinNoise(x*.025f,y*.75f);
                byte b=(byte)Mathf.Clamp(218+coarse*22+grain*12+(float)random.NextDouble()*4,0,255);
                pixels[y*size+x]=new Color32(b,b,b,255);
            }
            for(int i=0;i<65;i++)
            {
                int x=random.Next(size),y=random.Next(size),length=random.Next(3,23);
                for(int j=0;j<length;j++)
                {
                    int p=y*size+(x+j)%size;
                    byte b=(byte)(j==0||j==length-1?235:249);
                    pixels[p]=new Color32(b,b,b,255);
                }
            }
            tex.SetPixels32(pixels); tex.Apply(true,false);
            AssetDatabase.AddObjectToAsset(tex,library);
            foreach(var r in root.GetComponentsInChildren<Renderer>(true))
                foreach(var mat in r.sharedMaterials)
                    if(mat!=null && (mat.name=="Hull graphite" || mat.name=="Hull panels" || mat.name=="Hull alternate" || mat.name=="Machined trim"))
                        mat.SetTexture("_MainTex",tex);
        }
    }
}
