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
                return report.summary.result.ToString();
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = previous;
            }
        }
    }
}
