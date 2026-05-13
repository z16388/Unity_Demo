using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 资源加载管理器 - 统一资源加载接口
/// 编辑器模式：使用AssetDatabase直接加载
/// 运行时模式：使用AssetBundle加载
/// </summary>
public class ResourceMgr : MonoBehaviour
{
    public static ResourceMgr Ins { get; private set; }

    /// <summary>
    /// 资源根路径（用于AssetDatabase加载）
    /// </summary>
    private const string ASSET_ROOT_PATH = "Assets/";

    /// <summary>
    /// AssetBundle根路径（运行时）
    /// </summary>
    private string assetBundleRootPath;

    /// <summary>
    /// 已加载的AssetBundle缓存
    /// </summary>
    private Dictionary<string, AssetBundle> loadedAssetBundles = new Dictionary<string, AssetBundle>();

    /// <summary>
    /// 资源缓存（避免重复加载）
    /// </summary>
    private Dictionary<string, UnityEngine.Object> assetCache = new Dictionary<string, UnityEngine.Object>();

    /// <summary>
    /// AssetBundle依赖关系清单
    /// </summary>
    private AssetBundleManifest manifest;

    private void Awake()
    {
        if (Ins != null && Ins != this)
        {
            Destroy(gameObject);
            return;
        }

        Ins = this;
        DontDestroyOnLoad(gameObject);

        // 设置AssetBundle路径
        assetBundleRootPath = Application.streamingAssetsPath + "/AssetBundles/";

#if !UNITY_EDITOR
        // 运行时模式：加载AssetBundle清单
        LoadManifest();
#endif
    }

    /// <summary>
    /// 初始化资源管理器
    /// </summary>
    public static void Init()
    {
        if (Ins == null)
        {
            GameObject obj = new GameObject("ResourceMgr");
            obj.AddComponent<ResourceMgr>();
        }
    }

    #region 同步加载

    /// <summary>
    /// 同步加载资源（泛型版本）
    /// </summary>
    /// <typeparam name="T">资源类型</typeparam>
    /// <param name="assetPath">资源路径（相对于Assets/）</param>
    /// <returns>加载的资源</returns>
    public T Load<T>(string assetPath) where T : UnityEngine.Object
    {
        return Load(assetPath, typeof(T)) as T;
    }

    /// <summary>
    /// 同步加载资源
    /// </summary>
    /// <param name="assetPath">资源路径（相对于Assets/）</param>
    /// <param name="type">资源类型</param>
    /// <returns>加载的资源</returns>
    public UnityEngine.Object Load(string assetPath, Type type)
    {
        if (string.IsNullOrEmpty(assetPath))
        {
            Debug.LogError("资源路径为空！");
            return null;
        }

        // 确保路径以Assets/开头
        if (!assetPath.StartsWith("Assets/"))
        {
            assetPath = ASSET_ROOT_PATH + assetPath;
        }

        // 检查缓存
        if (assetCache.TryGetValue(assetPath, out UnityEngine.Object cachedAsset))
        {
            return cachedAsset;
        }

#if UNITY_EDITOR
        // 编辑器模式：使用AssetDatabase直接加载
        UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(assetPath, type);
        if (asset == null)
        {
            Debug.LogError($"无法加载资源: {assetPath}");
            return null;
        }
#else
        // 运行时模式：使用AssetBundle加载
        UnityEngine.Object asset = LoadFromAssetBundle(assetPath, type);
        if (asset == null)
        {
            Debug.LogError($"无法从AssetBundle加载资源: {assetPath}");
            return null;
        }
#endif

        // 缓存资源
        assetCache[assetPath] = asset;
        return asset;
    }

    /// <summary>
    /// 同步实例化GameObject
    /// </summary>
    public GameObject Instantiate(string assetPath)
    {
        GameObject prefab = Load<GameObject>(assetPath);
        if (prefab != null)
        {
            return UnityEngine.Object.Instantiate(prefab);
        }
        return null;
    }

    /// <summary>
    /// 同步实例化GameObject（带父节点）
    /// </summary>
    public GameObject Instantiate(string assetPath, Transform parent)
    {
        GameObject prefab = Load<GameObject>(assetPath);
        if (prefab != null)
        {
            return UnityEngine.Object.Instantiate(prefab, parent);
        }
        return null;
    }

    #endregion

    #region 异步加载

    /// <summary>
    /// 异步加载资源
    /// </summary>
    public void LoadAsync<T>(string assetPath, Action<T> onComplete) where T : UnityEngine.Object
    {
        StartCoroutine(LoadAsyncCoroutine(assetPath, typeof(T), (asset) => onComplete?.Invoke(asset as T)));
    }

    private System.Collections.IEnumerator LoadAsyncCoroutine(string assetPath, Type type, Action<UnityEngine.Object> onComplete)
    {
        // 确保路径以Assets/开头
        if (!assetPath.StartsWith("Assets/"))
        {
            assetPath = ASSET_ROOT_PATH + assetPath;
        }

        // 检查缓存
        if (assetCache.TryGetValue(assetPath, out UnityEngine.Object cachedAsset))
        {
            onComplete?.Invoke(cachedAsset);
            yield break;
        }

#if UNITY_EDITOR
        // 编辑器模式：直接加载（模拟异步）
        yield return null;
        UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(assetPath, type);
#else
        // 运行时模式：使用AssetBundle异步加载
        UnityEngine.Object asset = null;
        yield return LoadFromAssetBundleAsync(assetPath, type, (loadedAsset) => asset = loadedAsset);
#endif

        if (asset != null)
        {
            assetCache[assetPath] = asset;
        }

        onComplete?.Invoke(asset);
    }

    #endregion

    #region AssetBundle加载（运行时）

    /// <summary>
    /// 加载AssetBundle清单
    /// </summary>
    private void LoadManifest()
    {
        string manifestPath = assetBundleRootPath + "AssetBundles";
        AssetBundle manifestBundle = AssetBundle.LoadFromFile(manifestPath);
        if (manifestBundle != null)
        {
            manifest = manifestBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
            manifestBundle.Unload(false);
        }
        else
        {
            Debug.LogWarning($"无法加载AssetBundle清单: {manifestPath}");
        }
    }

    /// <summary>
    /// 从AssetBundle加载资源
    /// </summary>
    private UnityEngine.Object LoadFromAssetBundle(string assetPath, Type type)
    {
        // 将Assets路径转换为AssetBundle名称
        string bundleName = GetAssetBundleName(assetPath);
        if (string.IsNullOrEmpty(bundleName))
        {
            return null;
        }

        // 加载依赖
        LoadDependencies(bundleName);

        // 加载AssetBundle
        AssetBundle bundle = LoadAssetBundle(bundleName);
        if (bundle == null)
        {
            return null;
        }

        // 从AssetBundle加载资源
        return bundle.LoadAsset(assetPath, type);
    }

    /// <summary>
    /// 异步从AssetBundle加载资源
    /// </summary>
    private System.Collections.IEnumerator LoadFromAssetBundleAsync(string assetPath, Type type, Action<UnityEngine.Object> onComplete)
    {
        string bundleName = GetAssetBundleName(assetPath);
        if (string.IsNullOrEmpty(bundleName))
        {
            onComplete?.Invoke(null);
            yield break;
        }

        // 加载依赖
        LoadDependencies(bundleName);

        // 加载AssetBundle
        AssetBundle bundle = LoadAssetBundle(bundleName);
        if (bundle == null)
        {
            onComplete?.Invoke(null);
            yield break;
        }

        // 异步加载资源
        AssetBundleRequest request = bundle.LoadAssetAsync(assetPath, type);
        yield return request;

        onComplete?.Invoke(request.asset);
    }

    /// <summary>
    /// 加载AssetBundle
    /// </summary>
    private AssetBundle LoadAssetBundle(string bundleName)
    {
        // 检查是否已加载
        if (loadedAssetBundles.TryGetValue(bundleName, out AssetBundle bundle))
        {
            return bundle;
        }

        // 加载AssetBundle
        string bundlePath = assetBundleRootPath + bundleName;
        bundle = AssetBundle.LoadFromFile(bundlePath);

        if (bundle != null)
        {
            loadedAssetBundles[bundleName] = bundle;
        }
        else
        {
            Debug.LogError($"无法加载AssetBundle: {bundlePath}");
        }

        return bundle;
    }

    /// <summary>
    /// 加载依赖的AssetBundle
    /// </summary>
    private void LoadDependencies(string bundleName)
    {
        if (manifest == null)
        {
            return;
        }

        string[] dependencies = manifest.GetAllDependencies(bundleName);
        foreach (string dependency in dependencies)
        {
            LoadAssetBundle(dependency);
        }
    }

    /// <summary>
    /// 将资源路径转换为AssetBundle名称
    /// 规则：路径中的文件夹名转小写，斜杠转下划线
    /// 例如：Assets/UI/prefab/TestUI.prefab -> ui_prefab
    /// </summary>
    private string GetAssetBundleName(string assetPath)
    {
        // 移除Assets/前缀
        if (assetPath.StartsWith("Assets/"))
        {
            assetPath = assetPath.Substring("Assets/".Length);
        }

        // 获取目录路径（不包含文件名）
        int lastSlash = assetPath.LastIndexOf('/');
        if (lastSlash < 0)
        {
            return null;
        }

        string directory = assetPath.Substring(0, lastSlash);

        // 转换为小写并替换斜杠
        string bundleName = directory.ToLower().Replace('/', '_');

        return bundleName;
    }

    #endregion

    #region 资源卸载

    /// <summary>
    /// 卸载资源（从缓存中移除）
    /// </summary>
    public void UnloadAsset(string assetPath)
    {
        if (!assetPath.StartsWith("Assets/"))
        {
            assetPath = ASSET_ROOT_PATH + assetPath;
        }

        if (assetCache.ContainsKey(assetPath))
        {
            assetCache.Remove(assetPath);
        }
    }

    /// <summary>
    /// 卸载AssetBundle
    /// </summary>
    public void UnloadAssetBundle(string bundleName, bool unloadAllLoadedObjects = false)
    {
        if (loadedAssetBundles.TryGetValue(bundleName, out AssetBundle bundle))
        {
            bundle.Unload(unloadAllLoadedObjects);
            loadedAssetBundles.Remove(bundleName);
        }
    }

    /// <summary>
    /// 卸载所有AssetBundle
    /// </summary>
    public void UnloadAllAssetBundles(bool unloadAllLoadedObjects = false)
    {
        foreach (var bundle in loadedAssetBundles.Values)
        {
            bundle.Unload(unloadAllLoadedObjects);
        }
        loadedAssetBundles.Clear();
    }

    /// <summary>
    /// 清空资源缓存
    /// </summary>
    public void ClearCache()
    {
        assetCache.Clear();
    }

    #endregion

    private void OnDestroy()
    {
        if (Ins == this)
        {
            UnloadAllAssetBundles(true);
            ClearCache();
            Ins = null;
        }
    }
}
