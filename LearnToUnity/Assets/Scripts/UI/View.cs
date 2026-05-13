using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI基础类，所有UI界面都应继承此类
/// </summary>
public abstract class View : MonoBehaviour
{
    /// <summary>
    /// UI名称（通常与Prefab名称一致）
    /// </summary>
    public string ViewName { get; set; }
    
    /// <summary>
    /// UI层级
    /// </summary>
    public UILayer Layer { get; set; }
    
    /// <summary>
    /// UI根节点的RectTransform
    /// </summary>
    public RectTransform RectTransform { get; private set; }
    
    /// <summary>
    /// Canvas Group用于控制UI整体的显示隐藏和交互
    /// </summary>
    public CanvasGroup CanvasGroup { get; private set; }
    
    /// <summary>
    /// UI是否已初始化
    /// </summary>
    public bool IsInitialized { get; private set; }
    
    /// <summary>
    /// UI是否可见
    /// </summary>
    public bool IsVisible { get; private set; }
    
    /// <summary>
    /// UI打开时的参数
    /// </summary>
    protected object OpenParam { get; private set; }

    /// <summary>
    /// Awake生命周期（子类可重写进行组件绑定）
    /// 重写时必须调用base.Awake()
    /// </summary>
    protected virtual void Awake()
    {
        RectTransform = transform as RectTransform;
        CanvasGroup = GetComponent<CanvasGroup>();
        if (CanvasGroup == null)
        {
            CanvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        OnAwake();
    }

    /// <summary>
    /// UI初始化（类似Awake，但只会调用一次）
    /// </summary>
    public void Initialize()
    {
        if (IsInitialized) return;
        
        OnInit();
        IsInitialized = true;
    }

    /// <summary>
    /// 打开UI
    /// </summary>
    /// <param name="param">打开参数</param>
    public void Open(object param = null)
    {
        if (!IsInitialized)
        {
            Initialize();
        }
        
        OpenParam = param;
        gameObject.SetActive(true);
        IsVisible = true;
        
        OnOpen(param);
    }

    /// <summary>
    /// 关闭UI
    /// </summary>
    public void Close()
    {
        if (!IsVisible) return;
        
        IsVisible = false;
        OnClose();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 隐藏UI（不销毁，可快速重新显示）
    /// </summary>
    public void Hide()
    {
        if (!IsVisible) return;
        
        IsVisible = false;
        OnHide();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 显示UI（从隐藏状态恢复）
    /// </summary>
    public void Show()
    {
        if (IsVisible) return;
        
        gameObject.SetActive(true);
        IsVisible = true;
        OnShow();
    }

    /// <summary>
    /// 刷新UI
    /// </summary>
    /// <param name="param">刷新参数</param>
    public void Refresh(object param = null)
    {
        OnRefresh(param);
    }

    /// <summary>
    /// 销毁UI
    /// </summary>
    public void Destroy()
    {
        OnDestroy();
        Destroy(gameObject);
    }

    #region 生命周期虚方法，子类可重写
    
    /// <summary>
    /// Awake时调用
    /// </summary>
    protected virtual void OnAwake() { }
    
    /// <summary>
    /// 初始化时调用（绑定UI控件，注册事件等）
    /// </summary>
    protected virtual void OnInit() { }
    
    /// <summary>
    /// 打开UI时调用
    /// </summary>
    protected virtual void OnOpen(object param) { }
    
    /// <summary>
    /// 关闭UI时调用
    /// </summary>
    protected virtual void OnClose() { }
    
    /// <summary>
    /// 隐藏UI时调用
    /// </summary>
    protected virtual void OnHide() { }
    
    /// <summary>
    /// 显示UI时调用
    /// </summary>
    protected virtual void OnShow() { }
    
    /// <summary>
    /// 刷新UI时调用
    /// </summary>
    protected virtual void OnRefresh(object param) { }
    
    /// <summary>
    /// 销毁UI时调用
    /// </summary>
    protected virtual void OnDestroy() { }
    
    #endregion

    #region UI工具方法
    
    /// <summary>
    /// 查找子物体（支持路径查找）
    /// </summary>
    protected Transform Find(string path)
    {
        return transform.Find(path);
    }
    
    /// <summary>
    /// 查找子物体上的组件
    /// </summary>
    protected T Find<T>(string path) where T : Component
    {
        Transform trans = transform.Find(path);
        return trans != null ? trans.GetComponent<T>() : null;
    }
    
    /// <summary>
    /// 通过GameObject名称递归查找组件（推荐使用，不依赖层级路径）
    /// </summary>
    /// <typeparam name="T">组件类型</typeparam>
    /// <param name="gameObjectName">GameObject名称</param>
    /// <returns>找到的组件，未找到返回null</returns>
    protected T FindComponent<T>(string gameObjectName) where T : Component
    {
        // 先检查当前对象
        if (gameObject.name == gameObjectName)
        {
            return GetComponent<T>();
        }
        
        // 递归查找子对象
        return FindComponentRecursive<T>(transform, gameObjectName);
    }
    
    /// <summary>
    /// 递归查找组件
    /// </summary>
    private T FindComponentRecursive<T>(Transform parent, string gameObjectName) where T : Component
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            
            // 检查名称是否匹配
            if (child.name == gameObjectName)
            {
                T component = child.GetComponent<T>();
                if (component != null)
                {
                    return component;
                }
            }
            
            // 递归查找子对象
            T result = FindComponentRecursive<T>(child, gameObjectName);
            if (result != null)
            {
                return result;
            }
        }
        
        return null;
    }
    
    /// <summary>
    /// 添加按钮点击事件
    /// </summary>
    protected void AddButtonListener(Button button, Action callback)
    {
        if (button != null)
        {
            button.onClick.AddListener(() => callback?.Invoke());
        }
    }
    
    /// <summary>
    /// 添加Toggle值改变事件
    /// </summary>
    protected void AddToggleListener(Toggle toggle, Action<bool> callback)
    {
        if (toggle != null)
        {
            toggle.onValueChanged.AddListener((value) => callback?.Invoke(value));
        }
    }
    
    /// <summary>
    /// 添加InputField值改变事件
    /// </summary>
    protected void AddInputFieldListener(InputField inputField, Action<string> callback)
    {
        if (inputField != null)
        {
            inputField.onValueChanged.AddListener((value) => callback?.Invoke(value));
        }
    }
    
    /// <summary>
    /// 添加Slider值改变事件
    /// </summary>
    protected void AddSliderListener(Slider slider, Action<float> callback)
    {
        if (slider != null)
        {
            slider.onValueChanged.AddListener((value) => callback?.Invoke(value));
        }
    }
    
    /// <summary>
    /// 添加Scrollbar值改变事件
    /// </summary>
    protected void AddScrollbarListener(Scrollbar scrollbar, Action<float> callback)
    {
        if (scrollbar != null)
        {
            scrollbar.onValueChanged.AddListener((value) => callback?.Invoke(value));
        }
    }
    
    /// <summary>
    /// 添加Dropdown值改变事件
    /// </summary>
    protected void AddDropdownListener(Dropdown dropdown, Action<int> callback)
    {
        if (dropdown != null)
        {
            dropdown.onValueChanged.AddListener((value) => callback?.Invoke(value));
        }
    }
    
    /// <summary>
    /// 设置UI交互状态
    /// </summary>
    protected void SetInteractable(bool interactable)
    {
        if (CanvasGroup != null)
        {
            CanvasGroup.interactable = interactable;
        }
    }
    
    /// <summary>
    /// 设置UI透明度
    /// </summary>
    protected void SetAlpha(float alpha)
    {
        if (CanvasGroup != null)
        {
            CanvasGroup.alpha = alpha;
        }
    }
    
    #endregion
}

/// <summary>
/// UI层级枚举
/// </summary>
public enum UILayer
{
    /// <summary>
    /// 背景层
    /// </summary>
    Background = 0,
    
    /// <summary>
    /// 普通层
    /// </summary>
    Normal = 100,
    
    /// <summary>
    /// 信息层（如提示框）
    /// </summary>
    Info = 200,
    
    /// <summary>
    /// 顶层（如系统菜单）
    /// </summary>
    Top = 300,
    
    /// <summary>
    /// 弹窗层
    /// </summary>
    Popup = 400,
    
    /// <summary>
    /// 引导层
    /// </summary>
    Guide = 500,
    
    /// <summary>
    /// 最顶层（如loading）
    /// </summary>
    TopMost = 1000
}
