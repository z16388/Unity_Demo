# Unity UI 框架从零到一

> 适用版本：Unity 2022+ / URP 14+  
> 本文记录了从零搭建一套轻量 UI 框架的完整过程，包括踩过的坑和解决方法。

---

## 一、整体架构

```
UIRootCanvas (Canvas + CanvasScaler + GraphicRaycaster + Main + UIMgr)
├── BackgroundLayer  (Canvas, sortingOrder=0)
├── NormalLayer      (Canvas, sortingOrder=100)
├── InfoLayer        (Canvas, sortingOrder=200)
├── TopLayer         (Canvas, sortingOrder=300)
├── PopupLayer       (Canvas, sortingOrder=400)
├── GuideLayer       (Canvas, sortingOrder=500)
└── TopMostLayer     (Canvas, sortingOrder=1000)

UICamera  ← 运行时由 UIMgr 移到场景根层级（见第三节）

Assets/
├── Scripts/
│   ├── Main/        Main.cs          入口，初始化各管理器
│   ├── UI/
│   │   ├── View.cs                   所有 UI 的基类
│   │   ├── Utils/   UIMgr.cs         UI 管理器（单例）
│   │   ├── Views/   TestUI.cs        自动生成的组件绑定（partial）
│   │   └── Logic/   TestUI.Logic.cs  手写业务逻辑（partial）
│   └── Utils/       ResourceMgr.cs   资源加载
└── UI/prefab/       TestUI.prefab    UI 预制体
```

**核心思路**：View 提供生命周期，UIMgr 负责加载/层级/显示，业务代码只写 Logic 文件。

---

## 二、场景搭建

### 2.1 UIRootCanvas

在 Hierarchy 中创建 Canvas，重命名为 `UIRootCanvas`。

**Inspector 设置：**

| 组件 | 属性 | 值 |
|------|------|----|
| Canvas | Render Mode | Screen Space - Camera（稍后关联） |
| CanvasScaler | UI Scale Mode | Scale With Screen Size |
| CanvasScaler | Reference Resolution | 1920 × 1080 |
| CanvasScaler | Screen Match Mode | Match Width Or Height, 0.5 |

### 2.2 UICamera

在 UIRootCanvas 下创建 Camera，重命名为 `UICamera`。

**Inspector 设置：**

| 属性 | 值 | 说明 |
|------|----|------|
| Tag | **Untagged** | 不能设为 MainCamera，否则 `Camera.main` 会返回它 |
| Clear Flags | Solid Color | 作为唯一相机时必须清除帧缓冲，否则黑屏 |
| Background | (0,0,0,0) 透明 | |
| Culling Mask | **仅 UI 层** | 只渲染 UI，不渲染场景物体 |
| Projection | Orthographic | UI 用正交投影 |
| Depth | 10 | |
| URP > Render Type | **Base** | 不能是 Overlay，否则无主相机时不渲染 |

> ⚠️ **Local Position 陷阱**：UICamera 的 Local Position 必须是 `(0, 0, -10)`。  
> 如果在 Canvas 内创建后出现了奇怪的偏移（如 `-575, -267`），Canvas 的 worldCamera 指向一个位置异常的子相机，Game 视图会完全不渲染。务必在 Inspector 里手动重置 Local Position。

### 2.3 挂载脚本

将 `Main.cs` 挂到 `UIRootCanvas`。Main.Awake 会依次初始化 ResourceMgr → DataTable → UIMgr，UIMgr 会自动完成相机配置和层级创建。

---

## 三、UICamera 为什么要移出 Canvas 层级

UIMgr 在 `Awake()` 中会执行：

```csharp
UICamera.transform.SetParent(null, false);
```

**原因**：虽然 Unity 文档没有明确禁止，但实际测试发现：  
当 UICamera 是 Canvas 的子节点，且该 Canvas 的 `worldCamera` 指向同一个 UICamera 时，**Game 视图完全不渲染**（Scene 视图正常）。  
将 UICamera 提升到场景根层级后立即正常。

这个行为在 UICamera 的 Local Position 不为零时更容易触发（相机位置异常会导致 Canvas 渲染平面计算错误）。

**最佳实践**：  
- 方案 A（本框架采用）：代码运行时 `SetParent(null)`，对场景结构没有要求  
- 方案 B：在 Editor 中将 UICamera 直接放在场景根，并确保 Local Position 为 `(0, 0, -10)`

---

## 四、URP 相机配置

URP 中相机分为 **Base** 和 **Overlay** 两种类型：

- **Base**：可独立渲染，有自己的帧缓冲清除  
- **Overlay**：叠加到 Base 相机上，没有独立的 Base 相机时无法渲染

本框架中 UICamera 是唯一相机，必须为 **Base** 类型。

UIMgr 通过反射在运行时设置（兼容未安装 URP 的项目）：

```csharp
private void ConfigureURPBaseCamera(Camera cam)
{
    Type dataType = null, enumType = null;
    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
    {
        if (dataType == null) dataType = asm.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData");
        if (enumType == null) enumType = asm.GetType("UnityEngine.Rendering.Universal.CameraRenderType");
        if (dataType != null && enumType != null) break;
    }
    if (dataType == null) return; // 非 URP 项目，跳过
    var data = cam.GetComponent(dataType) ?? cam.gameObject.AddComponent(dataType);
    dataType.GetProperty("renderType").SetValue(data, Enum.Parse(enumType, "Base"));
}
```

> 注意：不能用 `System.Type.GetType("类名, 程序集名")` 的方式查找，URP 的程序集名在不同版本之间不稳定。遍历所有程序集按类全名查找更可靠。

---

## 五、View 基类

所有 UI 继承 `View`，生命周期如下：

```
Awake() → OnAwake()   → 组件绑定（自动生成代码在这里）
             ↓
          OnInit()    → 事件绑定、数据初始化（只执行一次）
             ↓
          OnOpen()    → 每次打开时刷新数据
             ↓
          OnClose()   → 关闭
          OnHide()    → 隐藏（不销毁，可快速恢复）
          OnShow()    → 从隐藏恢复
          OnRefresh() → 主动刷新
          OnDestroy() → 销毁前清理
```

**Hide vs Close**：
- `Hide()`：隐藏 GameObject，保留内存，适合频繁切换的 UI
- `Close()`：隐藏 GameObject，不销毁，下次 Open 时复用
- `UnloadUI<T>()`：彻底销毁，释放内存

---

## 六、新建一个 UI 的完整流程

### 步骤 1：创建预制体

在 `Assets/UI/prefab/` 下创建 `MyUI.prefab`，根节点挂好需要的组件。

**命名规范**（GenerateUI 工具依赖此规范自动生成代码）：
- Image → 前缀 `img_`，如 `img_bg`
- Button → 前缀 `btn_`，如 `btn_confirm`
- Text/TMP → 前缀 `txt_`，如 `txt_title`

### 步骤 2：自动生成绑定代码

运行 `GenerateUI` 工具（菜单 Tools → Generate UI），会在 `Assets/Scripts/UI/Views/` 下生成：

```csharp
// MyUI.cs（自动生成，不要手动修改）
public partial class MyUI : View
{
    private Image imgbg;
    private Button btnconfirm;

    protected override void Awake()
    {
        base.Awake();
        imgbg = FindComponent<Image>("img_bg");
        btnconfirm = FindComponent<Button>("btn_confirm");
    }
}
```

### 步骤 3：编写业务逻辑

在 `Assets/Scripts/UI/Logic/` 下创建 `MyUI.Logic.cs`：

```csharp
public partial class MyUI
{
    protected override void OnInit()
    {
        base.OnInit();
        btnconfirm.onClick.AddListener(OnConfirm);
    }

    private void OnConfirm()
    {
        UIMgr.Ins.CloseUI<MyUI>();
    }
}
```

### 步骤 4：打开 UI

```csharp
// 默认在 Normal 层打开
UIMgr.Ins.OpenUI<MyUI>();

// 指定层级，传参
UIMgr.Ins.OpenUI<MyUI>(UILayer.Popup, param: someData);
```

---

## 七、层级系统

| 层级 | sortingOrder | 用途 |
|------|-------------|------|
| Background | 0 | 背景、场景地图底图 |
| Normal | 100 | 主界面、功能页面 |
| Info | 200 | Toast、提示条 |
| Top | 300 | 顶部 HUD、固定导航 |
| Popup | 400 | 弹窗、对话框 |
| Guide | 500 | 新手引导遮罩 |
| TopMost | 1000 | Loading、全屏遮罩 |

每个层级是独立的子 Canvas（`overrideSorting = true`），层级之间永远不会因为 `sortingOrder` 冲突而穿插。

---

## 八、常见问题

### Q: Game 视图黑屏，Scene 视图正常
按以下顺序排查：
1. UICamera 的 **URP Render Type 是否为 Base**（不能是 Overlay）
2. UICamera 的 **Local Position** 是否正常（应为 `0, 0, -10`）
3. UICamera 的 **Tag** 是否为 Untagged（不能是 MainCamera）
4. UICamera 的 **Culling Mask** 是否包含 UI 层
5. Canvas 的 **worldCamera** 是否正确指向 UICamera
6. UICamera 的 `clearFlags` 是否为 **SolidColor**（唯一相机时不能用 Depth）

### Q: UI 加载失败，控制台报"无法加载预制体"
检查 `Assets/UI/prefab/` 目录下是否存在对应的 `.prefab` 文件，文件名必须与类名完全一致（大小写敏感）。

### Q: 按钮能看到但点击无响应
检查场景中是否有 `EventSystem`。UIMgr 的 `EnsureEventSystem()` 会自动创建，但如果场景里已有一个被禁用的 EventSystem，可能导致冲突。

### Q: UI 显示但位置/大小不对
UI 实例化后 UIMgr 会强制重置 RectTransform 为全屏（anchorMin=0,0 anchorMax=1,1）。如果 UI 需要固定尺寸，在 `OnInit()` 中手动设置 RectTransform 即可。
