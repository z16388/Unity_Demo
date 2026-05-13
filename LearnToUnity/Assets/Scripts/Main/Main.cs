using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    public static GameObject Root { get; private set; }
    
    public static Vector3 UIRootCanvasScale;
    public static Vector2 ScreenSize;
    public static Vector2 OriginalScreenSize;
    
    private void Awake()
    {
        try
        {
            UIRootCanvasScale = gameObject.GetComponent<RectTransform>()?.localScale ?? Vector3.one;
            Application.targetFrameRate = 30;
            OriginalScreenSize.x = Screen.width;
            OriginalScreenSize.y = Screen.height;
            ScreenSize.x = Screen.width;
            ScreenSize.y = Screen.height;

            ResourceMgr.Init();
            DataTable.Init();
            UIMgr.Init(gameObject);

            UIMgr.Ins.OpenUI<TestUI>();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Main初始化失败: {e.Message}\n{e.StackTrace}");
        }
    }
}
