using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// Creates the URP assets and materials, then builds the APK.
public static class BuildScript
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [InitializeOnLoadMethod]
    static void AutoSetup() => EditorApplication.delayCall += Setup;

    static void Setup()
    {
        Directory.CreateDirectory("Assets/Resources");
        Directory.CreateDirectory("Assets/Settings");
        AssetDatabase.Refresh();
        var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/URP.asset");
        if (!urp)
        {
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, "Assets/Settings/Renderer.asset");
            urp = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(urp, "Assets/Settings/URP.asset");
        }
        GraphicsSettings.defaultRenderPipeline = urp;
        QualitySettings.renderPipeline = urp;
        CreateMaterial("Lit", "Universal Render Pipeline/Lit");
        CreateMaterial("Unlit", "Universal Render Pipeline/Unlit");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    static void CreateMaterial(string name, string shader)
    {
        var path = $"Assets/Resources/{name}.mat";
        if (!AssetDatabase.LoadAssetAtPath<Material>(path))
            AssetDatabase.CreateAsset(new Material(Shader.Find(shader)), path);
    }

    public static void BuildAndroid()
    {
        Setup();
        PlayerSettings.productName = "Operation Shadow Strike";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.shadowstrike.operation");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.buildAppBundle = false;

        var path = "build/Android/operation-shadow-strike.apk";
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-customBuildPath");
        if (i >= 0) path = args[i + 1];
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, path, BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
