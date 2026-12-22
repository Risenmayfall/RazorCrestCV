using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static RazorCrest.Editor.Model;

namespace RazorCrest.Editor
{
    public static class RazorSceneBuilder
    {
        const string Base = "Assets/RazorCrest";
        const string ScenePath = Base + "/Scenes/RazorCrest.unity";
        const string ProfilePath = Base + "/Data/RazorProfile.asset";
        const string ArtPath = Base + "/Generated/RazorArt.asset";

        [MenuItem("Tools/Razor Crest/Create scene")]
        public static void Create()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory(Base + "/Scenes");
            Directory.CreateDirectory(Base + "/Data");
            Directory.CreateDirectory(Base + "/Generated");
            AssetDatabase.Refresh();
            var profile=AssetDatabase.LoadAssetAtPath<RazorProfile>(ProfilePath);
            if(profile==null)
            {
                profile=ScriptableObject.CreateInstance<RazorProfile>();
                AssetDatabase.CreateAsset(profile,ProfilePath);
            }
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,
                Application.isBatchMode ? NewSceneMode.Single : NewSceneMode.Additive);
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.48f,.53f,.59f);
            RenderSettings.ambientEquatorColor=new Color(.34f,.37f,.40f);
            RenderSettings.ambientGroundColor=new Color(.23f,.23f,.22f);
            RenderSettings.fog=false;
            Model.Reset();
            var root=new GameObject("Razor Crest · CV");
            var experience=root.AddComponent<RazorExperience>();
            experience.profile=profile;
            var cameraObject=Group("Cinematic camera",root.transform,new Vector3(0,2.35f,-7.7f));
            cameraObject.tag="MainCamera";
            cameraObject.LookAt(new Vector3(0,1.96f,.5f));
            var camera=cameraObject.gameObject.AddComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.025f,.035f,.045f);
            camera.fieldOfView=43;
            camera.nearClipPlane=.05f;
            camera.cullingMask=~(1<<8);
            cameraObject.gameObject.AddComponent<AudioListener>();
            experience.sceneCamera=camera;
            experience.terminals=Interior.Build(root.transform);
            experience.grogu=Characters.Grogu(root.transform);
            experience.mandoHead=Characters.Mando(root.transform);
            Exterior.Build(root.transform,out var exteriorView,out var exteriorLook);
            experience.exteriorView=exteriorView; experience.exteriorLook=exteriorLook;
            var hairLight=Group("Copper rim light",root.transform,new Vector3(3.6f,3.5f,-1.5f)).gameObject.AddComponent<Light>();
            hairLight.type=LightType.Point; hairLight.color=new Color(1,.65f,.32f); hairLight.intensity=1.35f; hairLight.range=4;
            var groguLight=Group("Grogu soft fill",root.transform,new Vector3(-3.7f,2.6f,-1.8f)).gameObject.AddComponent<Light>();
            groguLight.type=LightType.Point; groguLight.color=new Color(.83f,.92f,.69f); groguLight.intensity=2.3f; groguLight.range=4;

            var library=new Mesh {name="Razor Crest original geometry and materials"};
            AssetDatabase.CreateAsset(library,ArtPath);
            RazorFinish.ApplySurface(root.transform,library);
            var stored=new HashSet<Object>();
            void Store(Object obj)
            {
                if(obj==null || EditorUtility.IsPersistent(obj) || !stored.Add(obj)) return;
                AssetDatabase.AddObjectToAsset(obj,library);
            }
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true)) Store(filter.sharedMesh);
            foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
                foreach(var mat in renderer.sharedMaterials) Store(mat);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException("Scene save failed");
            var settings=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if(!settings.Exists(s=>s.path==ScenePath)) settings.Insert(0,new EditorBuildSettingsScene(ScenePath,true));
            EditorBuildSettings.scenes=settings.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("Razor Crest scene created: " + ScenePath);
            if (Application.isBatchMode) Preview();
        }

        public static void Preview()
        {
            if(!Application.isBatchMode) return;
            EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var camera=Object.FindFirstObjectByType<RazorExperience>().sceneCamera;
            Capture(camera,"RazorCrestPreview.png");
            var experience=Object.FindFirstObjectByType<RazorExperience>();
            if(experience.exteriorView!=null)
            {
                var oldPos=camera.transform.position; var oldRot=camera.transform.rotation;
                var oldMask=camera.cullingMask; var oldColor=camera.backgroundColor;
                camera.transform.SetPositionAndRotation(experience.exteriorView.position,
                    Quaternion.LookRotation(experience.exteriorLook.position-experience.exteriorView.position));
                camera.cullingMask=1<<8; camera.backgroundColor=new Color(.006f,.012f,.028f);
                Capture(camera,"RazorCrestExterior.png");
                camera.transform.SetPositionAndRotation(oldPos,oldRot); camera.cullingMask=oldMask; camera.backgroundColor=oldColor;
            }
            Debug.Log("Razor Crest preview exported.");
        }

        static void Capture(Camera camera,string path)
        {
            var target=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32) {antiAliasing=4};
            target.Create();
            var previous=RenderTexture.active;
            camera.targetTexture=target; camera.Render(); RenderTexture.active=target;
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,1600,900),0,0); image.Apply();
            File.WriteAllBytes(path,image.EncodeToPNG());
            camera.targetTexture=null; RenderTexture.active=previous;
            Object.DestroyImmediate(image); Object.DestroyImmediate(target);
        }

    }
}
