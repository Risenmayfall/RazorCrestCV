using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static RazorCrest.Editor.Model;

namespace RazorCrest.Editor
{
    public static class CockpitBuilder
    {
        [MenuItem("Tools/Razor Crest/Build cockpit")]
        public static void Build()
        {
            const string path="Assets/RazorCrest/Scenes/RazorCrest.unity";
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.48f,.52f,.55f);
            RenderSettings.ambientEquatorColor=new Color(.30f,.33f,.34f);
            RenderSettings.ambientGroundColor=new Color(.22f,.20f,.17f);
            Model.Reset();
            var root=new GameObject("Razor Crest cockpit");
            var experience=root.AddComponent<CockpitExperience>();
            CockpitArt.Build(root.transform,out var grogu,out var arm,out var ball,out var end,out var overhead);
            experience.grogu=grogu; experience.arm=arm; experience.toy=ball;
            experience.toyDestination=end; experience.overhead=overhead;
            experience.jumpLever=root.transform.Find("Razor Crest cockpit/Console switch 0/Lever pivot");
            experience.jumpGrip=experience.jumpLever.Find("Lever knob");
            Exterior.Build(root.transform,out var exteriorView,out var exteriorLook);
            var ship=exteriorView.parent;
            exteriorView.localPosition=new Vector3(6.2f,2.9f,6.8f);
            ship.Find("Star field").SetParent(root.transform,true);
            experience.exteriorShip=ship;
            experience.exteriorView=exteriorView;
            experience.exteriorLook=exteriorLook;
            var shipLight=Group("Exterior rim light",root.transform,ship.position+new Vector3(0,4,2)).gameObject.AddComponent<Light>();
            shipLight.type=LightType.Point; shipLight.color=new Color(.72f,.84f,1);
            shipLight.intensity=4; shipLight.range=15;
            var shipFill=Group("Exterior warm fill",root.transform,ship.position+new Vector3(5,1,-3)).gameObject.AddComponent<Light>();
            shipFill.type=LightType.Point; shipFill.color=new Color(1,.79f,.55f);
            shipFill.intensity=3; shipFill.range=13;
            experience.profile=AssetDatabase.LoadAssetAtPath<RazorProfile>("Assets/RazorCrest/Data/RazorProfile.asset");
            var cam=Group("Cockpit camera",root.transform,new Vector3(0,1.64f,-5.15f));
            cam.tag="MainCamera"; cam.LookAt(new Vector3(0,1.71f,0));
            var c=cam.gameObject.AddComponent<Camera>();
            c.fieldOfView=39; c.nearClipPlane=.05f; c.clearFlags=CameraClearFlags.SolidColor;
            c.backgroundColor=new Color(.025f,.038f,.05f); c.cullingMask=~(1<<8);
            cam.gameObject.AddComponent<AudioListener>(); experience.sceneCamera=c;
            Light MakeLight(string name,Vector3 pos,Color color,float intensity,float range)
            {
                var l=Group(name,root.transform,pos).gameObject.AddComponent<Light>();
                l.type=LightType.Point; l.color=color; l.intensity=intensity; l.range=range; return l;
            }
            MakeLight("Warm cockpit key",new Vector3(-2,3.3f,-2.5f),new Color(1,.76f,.53f),3.5f,8);
            MakeLight("Cool window fill",new Vector3(2.8f,2.8f,-.7f),new Color(.55f,.79f,1),3,7);
            MakeLight("Ceiling bounce",new Vector3(0,3.6f,1.2f),new Color(1,.82f,.63f),2,5);
            MakeLight("Front soft fill",new Vector3(.3f,1.9f,-4.2f),new Color(.82f,.89f,1),1.5f,6);
            var sun=Group("Window light",root.transform,Vector3.zero).gameObject.AddComponent<Light>();
            sun.type=LightType.Directional; sun.color=new Color(.75f,.84f,1); sun.intensity=.55f;
            sun.transform.rotation=Quaternion.Euler(35,-35,0); sun.shadows=LightShadows.Soft;
            var library=new Mesh {name="Cockpit generated geometry"};
            string artPath=AssetDatabase.GenerateUniqueAssetPath("Assets/RazorCrest/Generated/CockpitArt.asset");
            AssetDatabase.CreateAsset(library,artPath);
            RazorFinish.ApplySurface(root.transform,library);
            var stored=new HashSet<Object>();
            void Store(Object obj)
            {
                if(obj==null || EditorUtility.IsPersistent(obj) || !stored.Add(obj)) return;
                AssetDatabase.AddObjectToAsset(obj,library);
            }
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)) Store(f.sharedMesh);
            foreach(var r in root.GetComponentsInChildren<Renderer>(true)) foreach(var m in r.sharedMaterials)
            {
                Store(m);
                if(m!=null && m.HasProperty("_MainTex")) Store(m.mainTexture);
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Cockpit save failed");
            var scenes=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if(!scenes.Exists(s=>s.path==path)) scenes.Insert(0,new EditorBuildSettingsScene(path,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
        }
    }
}
