# ResourceMgr 资源管理器使用指南

## 概述

ResourceMgr是一个统一的资源加载管理器，支持：
- ✅ **编辑器模式**：使用AssetDatabase直接加载，无需Resources文件夹
- ✅ **运行时模式**：使用AssetBundle加载，适用于打包后的游戏
- ✅ **同步/异步加载**：根据需要选择加载方式
- ✅ **资源缓存**：避免重复加载，提高性能
- ✅ **依赖管理**：自动处理AssetBundle依赖关系

## 快速开始

### 1. 初始化

在游戏启动时初始化ResourceMgr：

```csharp
// 在Main.cs的Awake中
ResourceMgr.Init();
```

### 2. 基本使用

#### 同步加载资源

```csharp
// 加载GameObject（UI Prefab）
GameObject prefab = ResourceMgr.Ins.Load<GameObject>("Assets/UI/prefab/TestUI.prefab");

// 加载Sprite
Sprite sprite = ResourceMgr.Ins.Load<Sprite>("Assets/Textures/icon.png");

// 加载AudioClip
AudioClip clip = ResourceMgr.Ins.Load<AudioClip>("Assets/Audio/bgm.mp3");

// 加载任意类型
Material mat = ResourceMgr.Ins.Load<Material>("Assets/Materials/player.mat");
```

#### 异步加载资源

```csharp
// 异步加载UI
ResourceMgr.Ins.LoadAsync<GameObject>("Assets/UI/prefab/GameUI.prefab", (prefab) => 
{
    if (prefab != null)
    {
        GameObject ui = Instantiate(prefab);
        // 处理UI...
    }
});

// 异步加载纹理
ResourceMgr.Ins.LoadAsync<Texture2D>("Assets/Textures/background.png", (texture) => 
{
    // 使用纹理...
});
```

#### 实例化GameObject

```csharp
// 直接实例化
GameObject obj = ResourceMgr.Ins.Instantiate("Assets/Prefabs/Player.prefab");

// 实例化到父节点
GameObject item = ResourceMgr.Ins.Instantiate("Assets/Prefabs/Item.prefab", parentTransform);
```

### 3. UI系统集成

UIMgr已经集成了ResourceMgr，直接使用即可：

```csharp
// UI会自动通过ResourceMgr加载
UIMgr.Ins.OpenUI<TestUI>();
```

UI Prefab路径配置在UIMgr中：
```csharp
private const string UI_PREFAB_PATH = "Assets/UI/prefab/";
```

## AssetBundle构建流程

### 步骤1：设置AssetBundle名称

有两种方式：

#### 方式A：使用自动工具（推荐）

Unity菜单：`Tools` → `AssetBundle` → `Auto Set AssetBundle Names`

这会自动为 `Assets/UI/prefab/` 目录下的所有资源设置名称为 `ui_prefab`

#### 方式B：手动设置

1. 在Project窗口选中资源
2. 在Inspector底部设置AssetBundle名称

### 步骤2：构建AssetBundle

Unity菜单：`Tools` → `AssetBundle` → `Build All AssetBundles`

AssetBundle会输出到：`StreamingAssets/AssetBundles/`

### 步骤3：测试

#### 编辑器测试
直接运行即可，会使用AssetDatabase加载

#### 打包测试
1. 先构建AssetBundle
2. 打包游戏（Build）
3. 运行打包后的游戏，会使用AssetBundle加载

## 资源路径规则

### 编辑器模式
使用完整的Assets路径（支持省略"Assets/"前缀）：

```csharp
// 完整路径
"Assets/UI/prefab/TestUI.prefab"

// 省略Assets前缀（自动添加）
"UI/prefab/TestUI.prefab"
```

### 运行时模式（AssetBundle）
使用相同的路径，ResourceMgr会自动：
1. 根据路径计算AssetBundle名称
2. 加载对应的AssetBundle
3. 从AssetBundle中提取资源

#### AssetBundle命名规则

路径 → AssetBundle名称转换：
```
Assets/UI/prefab/TestUI.prefab  → ui_prefab
Assets/Audio/BGM/music.mp3      → audio_bgm
Assets/Textures/icon.png        → textures
```

规则：取文件所在目录，转小写，斜杠转下划线

## 资源卸载

### 卸载单个资源

```csharp
// 从缓存中移除（不会立即释放内存）
ResourceMgr.Ins.UnloadAsset("Assets/UI/prefab/TestUI.prefab");
```

### 卸载AssetBundle

```csharp
// 卸载AssetBundle（不卸载已实例化的对象）
ResourceMgr.Ins.UnloadAssetBundle("ui_prefab", false);

// 卸载AssetBundle（同时卸载已实例化的对象）
ResourceMgr.Ins.UnloadAssetBundle("ui_prefab", true);
```

### 卸载所有AssetBundle

```csharp
// 卸载所有AssetBundle
ResourceMgr.Ins.UnloadAllAssetBundles(false);

// 清空资源缓存
ResourceMgr.Ins.ClearCache();
```

## 高级功能

### 添加新的资源目录

在 `AssetBundleBuilder.cs` 中添加：

```csharp
[MenuItem("Tools/AssetBundle/Auto Set AssetBundle Names")]
public static void AutoSetAssetBundleNames()
{
    // UI资源
    SetAssetBundleNamesByDirectory("Assets/UI/prefab", "ui_prefab");
    
    // 音频资源
    SetAssetBundleNamesByDirectory("Assets/Audio", "audio");
    
    // 纹理资源
    SetAssetBundleNamesByDirectory("Assets/Textures", "textures");
    
    // 模型资源
    SetAssetBundleNamesByDirectory("Assets/Models", "models");
}
```

### 自定义AssetBundle命名规则

修改 `ResourceMgr.cs` 中的 `GetAssetBundleName` 方法：

```csharp
private string GetAssetBundleName(string assetPath)
{
    // 自定义你的命名逻辑
    // 例如：按文件扩展名分类
    if (assetPath.EndsWith(".prefab"))
        return "prefabs";
    if (assetPath.EndsWith(".png") || assetPath.EndsWith(".jpg"))
        return "textures";
    // ...
}
```

## 性能优化建议

### 1. 合理规划AssetBundle粒度

- ✅ 按功能模块分包（如ui_prefab, audio, textures）
- ✅ 频繁使用的资源单独打包
- ❌ 不要把所有资源打成一个大包
- ❌ 不要把每个资源打成单独的包

### 2. 使用异步加载

对于大资源或不紧急的资源使用异步加载：

```csharp
// 加载大纹理
ResourceMgr.Ins.LoadAsync<Texture2D>("Assets/Textures/big_background.png", OnTextureLoaded);

// 预加载下一关资源
ResourceMgr.Ins.LoadAsync<GameObject>("Assets/Levels/Level2.prefab", OnLevelPrefabLoaded);
```

### 3. 及时卸载不用的资源

```csharp
// 关闭UI时卸载
void OnCloseUI()
{
    ResourceMgr.Ins.UnloadAsset("Assets/UI/prefab/HeavyUI.prefab");
}

// 切换场景时卸载旧场景的AssetBundle
void OnSceneChange()
{
    ResourceMgr.Ins.UnloadAssetBundle("old_scene_assets", true);
}
```

### 4. 使用资源缓存

ResourceMgr会自动缓存已加载的资源，重复Load不会重新加载：

```csharp
// 第一次：从磁盘/AssetBundle加载
var prefab1 = ResourceMgr.Ins.Load<GameObject>("Assets/UI/prefab/TestUI.prefab");

// 第二次：从缓存返回，速度快
var prefab2 = ResourceMgr.Ins.Load<GameObject>("Assets/UI/prefab/TestUI.prefab");
// prefab1 == prefab2
```

## 常见问题

### Q: 编辑器能加载，打包后加载失败？

A: 确保：
1. 已设置AssetBundle名称
2. 已构建AssetBundle
3. AssetBundle文件在StreamingAssets目录中

### Q: 如何查看资源是否被缓存？

A: 在ResourceMgr中添加调试方法：
```csharp
public void DebugPrintCache()
{
    Debug.Log($"缓存资源数量: {assetCache.Count}");
    foreach (var pair in assetCache)
    {
        Debug.Log($"  {pair.Key}");
    }
}

// 使用
ResourceMgr.Ins.DebugPrintCache();
```

### Q: 内存占用过高怎么办？

A: 
1. 及时卸载不用的资源
2. 调用 `Resources.UnloadUnusedAssets()`
3. 强制GC：`System.GC.Collect()`

## 完整示例

```csharp
using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        // 初始化资源管理器
        ResourceMgr.Init();
        
        // 同步加载UI
        var mainMenuPrefab = ResourceMgr.Ins.Load<GameObject>("Assets/UI/prefab/MainMenu.prefab");
        Instantiate(mainMenuPrefab);
        
        // 异步加载背景音乐
        ResourceMgr.Ins.LoadAsync<AudioClip>("Assets/Audio/bgm.mp3", (clip) => 
        {
            if (clip != null)
            {
                AudioSource.PlayClipAtPoint(clip, Vector3.zero);
            }
        });
        
        // 预加载游戏资源
        PreloadGameAssets();
    }
    
    void PreloadGameAssets()
    {
        ResourceMgr.Ins.LoadAsync<GameObject>("Assets/Prefabs/Player.prefab", null);
        ResourceMgr.Ins.LoadAsync<GameObject>("Assets/Prefabs/Enemy.prefab", null);
    }
    
    void OnDestroy()
    {
        // 清理资源
        ResourceMgr.Ins.UnloadAllAssetBundles(false);
        ResourceMgr.Ins.ClearCache();
    }
}
```

## 总结

ResourceMgr提供了：
- ✅ 统一的资源加载接口
- ✅ 编辑器和运行时的无缝切换
- ✅ AssetBundle支持
- ✅ 资源缓存和管理
- ✅ 简单易用的API

开始使用ResourceMgr，让你的资源管理更加高效！
