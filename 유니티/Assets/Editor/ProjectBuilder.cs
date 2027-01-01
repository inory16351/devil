using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Pact.EditorTools
{
    /// <summary>그림을 불러오는 방식. 색을 계산에 쓰는 이펙트 시트는 압축하지 않는다.</summary>
    public sealed class ArtImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            bool hub = assetPath.Contains("Resources/Hub/"), fxs = assetPath.Contains("Resources/Fx/"); if (!hub && !fxs && !assetPath.Contains("Resources/Art/") && !assetPath.Contains("Resources/Boss/") && !assetPath.Contains("Resources/Foe/")) return; var t = (TextureImporter)assetImporter; bool fx = fxs || Path.GetFileName(assetPath).StartsWith("fw_"), bg = !hub && Path.GetFileName(assetPath).StartsWith("bg_"); t.textureType = TextureImporterType.Default; t.npotScale = TextureImporterNPOTScale.None; t.sRGBTexture = false; t.alphaIsTransparency = !fx; t.mipmapEnabled = !fx && !bg; t.wrapModeU = bg ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; t.wrapModeV = TextureWrapMode.Clamp; t.filterMode = fx || bg ? FilterMode.Bilinear : FilterMode.Trilinear; t.maxTextureSize = 4096; t.textureCompression = fx && !fxs ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        }
    }
    public static class ProjectBuilder
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        [MenuItem("악마 계약/장면 다시 만들기")]
        public static void Setup()
        {
            PlayerSettings.productName = "악마 계약 게임"; PlayerSettings.companyName = "devil"; PlayerSettings.colorSpace = ColorSpace.Gamma; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.resizableWindow = true; PlayerSettings.runInBackground = true; PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { UnityEngine.Rendering.GraphicsDeviceType.Direct3D11, UnityEngine.Rendering.GraphicsDeviceType.Direct3D12, UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore }); PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var g = new GameObject("게임"); var c = g.AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.cullingMask = 0; c.orthographic = true; g.AddComponent<AudioListener>(); g.AddComponent<Game>(); EditorSceneManager.SaveScene(s, ScenePath); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }; AssetDatabase.SaveAssets();
        }
        [MenuItem("악마 계약/윈도우 빌드")] public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Build/Windows/DevilPact.exe");
        public static void All() { Setup(); Linux(); Windows(); }
        public static void Linux() => Build(BuildTarget.StandaloneLinux64, "Build/Linux/DevilPact");
        static void Build(BuildTarget t, string path)
        {
            if (!File.Exists(ScenePath)) Setup(); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = path, target = t, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.CompressWithLz4HC }); Debug.Log($"빌드 결과 {r.summary.result} 오류 {r.summary.totalErrors} 크기 {r.summary.totalSize / 1048576}MB"); if (Application.isBatchMode && r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
