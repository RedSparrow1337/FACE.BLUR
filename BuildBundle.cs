using System.IO;
using UnityEditor;

public static class BuildBundle
{
    [MenuItem("Faceblur/Build Bundle")]
    public static void Build()
    {
        // Faceblur.shader must be at Assets/Faceblur/Faceblur.shader
        var imp = AssetImporter.GetAtPath("Assets/Faceblur/Faceblur.shader");
        imp.assetBundleName = "faceblur.bundle";
        Directory.CreateDirectory("Assets/Out");
        BuildPipeline.BuildAssetBundles("Assets/Out", BuildAssetBundleOptions.ForceRebuildAssetBundle, BuildTarget.StandaloneWindows64);
    }
}
