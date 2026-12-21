using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

// Menyiapkan scene Semeru (template) lalu build APK/EXE
public static class Builder
{
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Resources");
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.CreateAsset(new UnityEngine.Material(UnityEngine.Shader.Find("Standard")), "Assets/Resources/dasar.mat");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");

        var args = Environment.GetCommandLineArgs();
        string path = args[Array.IndexOf(args, "-customBuildPath") + 1];
        var target = EditorUserBuildSettings.activeBuildTarget;
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        if (target == BuildTarget.Android)
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.contoh.pendaki");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        }
        var hasil = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Main.unity" }, path, target, BuildOptions.None);
        EditorApplication.Exit(hasil.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
