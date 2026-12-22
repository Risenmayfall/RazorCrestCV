using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RazorCrest.Editor
{
    public static class RazorWebBuild
    {
        [MenuItem("Razor Crest/Build Web")]
        public static string Build()
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../WebBuild"));
            var previous = PlayerSettings.WebGL.compressionFormat;
            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/RazorCrest/Scenes/RazorCrest.unity" },
                    locationPathName = output,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                });
                if (report.summary.result == BuildResult.Succeeded)
                {
                    string template = Path.Combine(Application.dataPath, "WebGLTemplates/RazorCrest");
                    foreach (string file in new[] { "mobile.css", "mobile.js" })
                        File.Copy(Path.Combine(template, file), Path.Combine(output, file), true);
                    var profile = AssetDatabase.LoadAssetAtPath<RazorProfile>("Assets/RazorCrest/Data/RazorProfile.asset");
                    if (profile != null)
                        File.WriteAllText(Path.Combine(output, "mobile-profile.js"),
                            "window.RazorProfile = " + JsonUtility.ToJson(profile) + ";\n");
                }
                return report.summary.result.ToString();
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = previous;
            }
        }
    }
}
