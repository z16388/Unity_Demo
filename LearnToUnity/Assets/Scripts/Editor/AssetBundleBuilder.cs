using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// AssetBundle构建工具
/// 用于将Assets目录下的资源打包成AssetBundle
/// </summary>
public class AssetBundleBuilder : Editor
{
    /// <summary>
    /// AssetBundle输出路径
    /// </summary>
    private static string outputPath = Application.streamingAssetsPath + "/AssetBundles/";

    [MenuItem("Tools/AssetBundle/Build All AssetBundles")]
    public static void BuildAllAssetBundles()
    {
        // 确保输出目录存在
        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        // 构建AssetBundle
        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.None,
            EditorUserBuildSettings.activeBuildTarget
        );

        Debug.Log($"AssetBundle构建完成，输出路径: {outputPath}");
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/AssetBundle/Clear AssetBundles")]
    public static void ClearAssetBundles()
    {
        if (Directory.Exists(outputPath))
        {
            Directory.Delete(outputPath, true);
            Debug.Log("已清除所有AssetBundle");
        }

        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/AssetBundle/Auto Set AssetBundle Names")]
    public static void AutoSetAssetBundleNames()
    {
        // 清除所有现有的AssetBundle名称
        string[] assetBundleNames = AssetDatabase.GetAllAssetBundleNames();
        foreach (string name in assetBundleNames)
        {
            AssetDatabase.RemoveAssetBundleName(name, true);
        }

        // 为特定目录下的资源设置AssetBundle名称
        SetAssetBundleNamesByDirectory("Assets/UI/prefab", "ui_prefab");
        // 可以继续添加其他目录
        // SetAssetBundleNamesByDirectory("Assets/Audio", "audio");
        // SetAssetBundleNamesByDirectory("Assets/Textures", "textures");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("AssetBundle名称设置完成");
    }

    /// <summary>
    /// 为指定目录下的所有资源设置AssetBundle名称
    /// </summary>
    private static void SetAssetBundleNamesByDirectory(string directoryPath, string bundleName)
    {
        if (!Directory.Exists(directoryPath))
        {
            Debug.LogWarning($"目录不存在: {directoryPath}");
            return;
        }

        // 获取目录下所有文件（递归）
        string[] files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);

        int count = 0;
        foreach (string file in files)
        {
            // 跳过.meta文件
            if (file.EndsWith(".meta"))
            {
                continue;
            }

            // 转换为Unity路径
            string assetPath = file.Replace("\\", "/");

            // 获取AssetImporter
            AssetImporter importer = AssetImporter.GetAtPath(assetPath);
            if (importer != null)
            {
                importer.assetBundleName = bundleName;
                count++;
            }
        }

        Debug.Log($"已为 {count} 个资源设置AssetBundle名称: {bundleName}");
    }

    [MenuItem("Tools/AssetBundle/Build and Test")]
    public static void BuildAndTest()
    {
        AutoSetAssetBundleNames();
        BuildAllAssetBundles();
        Debug.Log("构建完成，可以在运行时测试AssetBundle加载");
    }
}
