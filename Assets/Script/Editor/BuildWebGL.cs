using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class BuildWebGL
{
    [MenuItem("Build/Build WebGL for itch.io")]
    public static void Build()
    {
        string buildPath = "Builds/WebGL";

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            Debug.Log("Switching platform to WebGL...");
            if (!EditorUserBuildSettings.SwitchActiveBuildTargetAsync(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                Debug.LogError("Failed to switch to WebGL platform!");
                return;
            }
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/Menu.unity",
                "Assets/Scenes/Scene1.unity",
                "Assets/Scenes/SampleScene.unity"
            },
            locationPathName = buildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
        Debug.Log("WebGL build complete: " + buildPath);
    }

    public static void BuildFromCommandLine()
    {
        string buildPath = "Builds/WebGL";

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/Menu.unity",
                "Assets/Scenes/Scene1.unity",
                "Assets/Scenes/SampleScene.unity"
            },
            locationPathName = buildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
        EditorApplication.Exit(0);
    }
}
