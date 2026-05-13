using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI管理器 - 管理所有UI的加载、显示、隐藏、销毁
/// </summary>
public sealed class UIMgr : MonoBehaviour
{
    public static UIMgr Ins = null;
    
    /// <summary>
    /// Canvas的RectTransform
    /// </summary>
    public RectTransform CanvasTransform;
    
    /// <summary>
    /// UI摄像机
    /// </summary>
    public Camera UICamera { get; private set; }
    
    /// <summary>
    /// UI预制体资源路径前缀
    /// </summary>
    private const string UI_PREFAB_PATH = "Assets/UI/prefab/";
    
    /// <summary>
    /// 已加载的UI字典 <UI名称, UI实例>
    /// </summary>
    private Dictionary<string, View> loadedUIs = new Dictionary<string, View>();
    
    /// <summary>
    /// UI显示栈（用于返回上一个UI）
    /// </summary>
    private Stack<View> uiStack = new Stack<View>();
    
    /// <summary>
    /// UI层级根节点字典
    /// </summary>
    private Dictionary<UILayer, Transform> layerRoots = new Dictionary<UILayer, Transform>();
    
    /// <summary>
    /// 当前正在显示的UI列表
    /// </summary>
    private List<View> visibleUIs = new List<View>();

    /// <summary>
    /// 初始化UI管理器
    /// </summary>
    public static void Init(GameObject canvas)
    {
        canvas.AddComponent<UIMgr>();
    }

    private void Awake()
    {
        if (Ins != null && Ins != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Ins = this;
        CanvasTransform = transform as RectTransform;
        DontDestroyOnLoad(gameObject);
        
        // 查找UICamera
        UICamera = GetComponentInChildren<Camera>();
        if (UICamera == null)
        {
            GameObject camObj = GameObject.Find("UICamera");
            if (camObj != null) UICamera = camObj.GetComponent<Camera>();
        }
        
        Canvas mainCanvas = GetComponent<Canvas>();
        if (mainCanvas == null)
        {
            Debug.LogError("UIMgr挂载的对象没有Canvas组件！");
            return;
        }
        
        if (UICamera != null)
        {
            // UICamera 必须在 Canvas 层级之外，否则 ScreenSpaceCamera 模式下 Game 视图不渲染
            UICamera.transform.SetParent(null, false);
            DontDestroyOnLoad(UICamera.gameObject);
            ConfigureURPBaseCamera(UICamera);
            UICamera.cullingMask = 1 << LayerMask.NameToLayer("UI");
            UICamera.clearFlags = CameraClearFlags.SolidColor;
            UICamera.backgroundColor = Color.clear;
            UICamera.depth = 10;
            mainCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            mainCanvas.worldCamera = UICamera;
        }
        else
        {
            mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        
        // 检查并创建EventSystem
        EnsureEventSystem();
        
        InitializeLayers();
    }

    // 通过反射将 UICamera 设为 URP Base 类型，兼容未安装 URP 的项目
    private void ConfigureURPBaseCamera(Camera cam)
    {
        try
        {
            Type dataType = null, enumType = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (dataType == null) dataType = asm.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData");
                if (enumType == null) enumType = asm.GetType("UnityEngine.Rendering.Universal.CameraRenderType");
                if (dataType != null && enumType != null) break;
            }
            if (dataType == null) return;
            var data = cam.GetComponent(dataType) ?? cam.gameObject.AddComponent(dataType);
            dataType.GetProperty("renderType").SetValue(data, Enum.Parse(enumType, "Base"));
        }
        catch { }
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    /// <summary>
    /// 初始化UI层级
    /// </summary>
    private void InitializeLayers()
    {
        int uiLayer = LayerMask.NameToLayer("UI");
        if (uiLayer == -1) uiLayer = 5;
        Canvas parentCanvas = GetComponent<Canvas>();

        foreach (UILayer layer in Enum.GetValues(typeof(UILayer)))
        {
            GameObject go = new GameObject(layer.ToString() + "Layer");
            go.layer = uiLayer;
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(CanvasTransform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            Canvas c = go.AddComponent<Canvas>();
            c.overrideSorting = true;
            c.sortingOrder = (int)layer;
            if (parentCanvas.renderMode == RenderMode.ScreenSpaceCamera)
                c.worldCamera = parentCanvas.worldCamera;
            go.AddComponent<GraphicRaycaster>();
            layerRoots[layer] = go.transform;
        }
    }

    /// <summary>
    /// 打开UI
    /// </summary>
    /// <typeparam name="T">UI类型</typeparam>
    /// <param name="layer">UI层级</param>
    /// <param name="param">打开参数</param>
    /// <param name="useStack">是否使用UI栈管理</param>
    /// <returns>UI实例</returns>
    public T OpenUI<T>(UILayer layer = UILayer.Normal, object param = null, bool useStack = false) where T : View
    {
        try
        {
            string uiName = typeof(T).Name;
            View view = GetOrLoadUI<T>(uiName, layer);
            
            if (view != null)
            {
                view.Open(param);
                if (!visibleUIs.Contains(view)) visibleUIs.Add(view);
                if (useStack) uiStack.Push(view);
            }
            
            return view as T;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ OpenUI<{typeof(T).Name}> 失败: {e.Message}\n{e.StackTrace}");
            return null;
        }
    }

    /// <summary>
    /// 关闭UI
    /// </summary>
    public void CloseUI<T>(bool destroy = false) where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            view.Close();
            visibleUIs.Remove(view);
            
            // 从UI栈中移除
            if (uiStack.Count > 0 && uiStack.Peek() == view)
            {
                uiStack.Pop();
            }
            
            if (destroy)
            {
                view.Destroy();
                loadedUIs.Remove(uiName);
            }
        }
    }

    /// <summary>
    /// 隐藏UI
    /// </summary>
    public void HideUI<T>() where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            view.Hide();
            visibleUIs.Remove(view);
        }
    }

    /// <summary>
    /// 显示UI
    /// </summary>
    public void ShowUI<T>() where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            view.Show();
            if (!visibleUIs.Contains(view))
            {
                visibleUIs.Add(view);
            }
        }
    }

    /// <summary>
    /// 刷新UI
    /// </summary>
    public void RefreshUI<T>(object param = null) where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            view.Refresh(param);
        }
    }

    /// <summary>
    /// 返回上一个UI（使用UI栈）
    /// </summary>
    public void GoBack()
    {
        if (uiStack.Count > 0)
        {
            View currentUI = uiStack.Pop();
            currentUI.Close();
            visibleUIs.Remove(currentUI);
            
            if (uiStack.Count > 0)
            {
                View previousUI = uiStack.Peek();
                previousUI.Show();
                if (!visibleUIs.Contains(previousUI))
                {
                    visibleUIs.Add(previousUI);
                }
            }
        }
    }

    /// <summary>
    /// 关闭所有UI
    /// </summary>
    /// <param name="destroy">是否销毁</param>
    public void CloseAllUI(bool destroy = false)
    {
        List<View> uisToClose = new List<View>(loadedUIs.Values);
        foreach (View view in uisToClose)
        {
            view.Close();
            if (destroy)
            {
                view.Destroy();
            }
        }
        
        if (destroy)
        {
            loadedUIs.Clear();
        }
        uiStack.Clear();
        visibleUIs.Clear();
    }

    /// <summary>
    /// 获取UI实例
    /// </summary>
    public T GetUI<T>() where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            return view as T;
        }
        return null;
    }

    /// <summary>
    /// 检查UI是否已加载
    /// </summary>
    public bool IsUILoaded<T>() where T : View
    {
        string uiName = typeof(T).Name;
        return loadedUIs.ContainsKey(uiName);
    }

    /// <summary>
    /// 检查UI是否可见
    /// </summary>
    public bool IsUIVisible<T>() where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            return view.IsVisible;
        }
        return false;
    }

    /// <summary>
    /// 获取或加载UI
    /// </summary>
    private T GetOrLoadUI<T>(string uiName, UILayer layer) where T : View
    {
        // 如果已加载，直接返回
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            return view as T;
        }
        
        // 使用ResourceMgr加载UI预制体
        string prefabPath = UI_PREFAB_PATH + uiName + ".prefab";
        GameObject prefab = ResourceMgr.Ins.Load<GameObject>(prefabPath);
        
        if (prefab == null)
        {
            Debug.LogError($"无法加载UI预制体: {prefabPath}");
            return null;
        }
        
        // 实例化UI
        GameObject uiObj = Instantiate(prefab);
        uiObj.name = uiName; // 去掉 Unity 默认追加的 "(Clone)" 后缀
        T uiComponent = uiObj.GetComponent<T>();
        
        if (uiComponent == null)
        {
            uiComponent = uiObj.AddComponent<T>();
        }
        
        // 设置UI属性
        uiComponent.ViewName = uiName;
        uiComponent.Layer = layer;
        
        // 递归设置所有子物体的Layer为UI层
        int uiLayer = LayerMask.NameToLayer("UI");
        if (uiLayer == -1) uiLayer = 5;
        SetLayerRecursive(uiObj, uiLayer);
        
        // 设置父节点（根据层级）
        Transform parentTransform = layerRoots[layer];
        uiObj.transform.SetParent(parentTransform, false);
        
        RectTransform rectTransform = uiObj.GetComponent<RectTransform>() ?? uiObj.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        rectTransform.localPosition = Vector3.zero;
        
        // 添加到已加载字典
        loadedUIs[uiName] = uiComponent;
        
        return uiComponent;
    }

    /// <summary>
    /// 预加载UI
    /// </summary>
    public T PreloadUI<T>(UILayer layer = UILayer.Normal) where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.ContainsKey(uiName))
        {
            return loadedUIs[uiName] as T;
        }
        
        T view = GetOrLoadUI<T>(uiName, layer);
        if (view != null)
        {
            view.Initialize();
            view.gameObject.SetActive(false);
        }
        
        return view;
    }

    /// <summary>
    /// 卸载UI
    /// </summary>
    public void UnloadUI<T>() where T : View
    {
        string uiName = typeof(T).Name;
        if (loadedUIs.TryGetValue(uiName, out View view))
        {
            view.Destroy();
            loadedUIs.Remove(uiName);
            visibleUIs.Remove(view);
        }
    }

    /// <summary>
    /// 递归设置物体的Layer
    /// </summary>
    private void SetLayerRecursive(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursive(child.gameObject, layer);
        }
    }

    private void OnDestroy()
    {
        if (Ins == this)
        {
            Ins = null;
        }
    }
}
