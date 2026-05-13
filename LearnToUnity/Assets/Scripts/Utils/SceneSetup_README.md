# Unity场景设置指南 - 解决UI黑屏问题

## 问题诊断

如果运行后黑屏，TestUI没有显示，可能是以下原因：

### 1. 场景结构不正确
### 2. Canvas配置问题  
### 3. 缺少EventSystem
### 4. Camera设置问题
### 5. Main脚本挂载位置错误

---

## 正确的场景结构

```
场景
├── Canvas (挂载Main.cs脚本)
│   ├── EventSystem
│   ├── UICamera (Tag: Untagged, Culling Mask: UI)
│   └── (UI层级由UIMgr自动创建)
│
└── Main Camera (Tag: MainCamera, Culling Mask: Default)
```

---

## 详细设置步骤

### 步骤1：创建Canvas

1. **右键** Hierarchy > **UI** > **Canvas**
2. 选中Canvas，在Inspector中配置：
   - **Render Mode**: `Screen Space - Camera`
   - **Render Camera**: 稍后设置为UICamera
   - **Plane Distance**: `100`
   - **Sorting Layer**: `Default`
   - **Order in Layer**: `0`

### 步骤2：将Main脚本挂载到Canvas

1. **选中Canvas对象**
2. **拖拽** `Main.cs` 脚本到Canvas上
   - 或点击 **Add Component** > 搜索 `Main` > 添加

### 步骤3：创建UICamera

1. **右键** Canvas > **Camera** (或 GameObject > Camera)
2. 重命名为 `UICamera`
3. 配置UICamera：
   - **Tag**: `Untagged`
   - **Clear Flags**: `Depth Only`
   - **Culling Mask**: 选择 `UI` 层
   - **Depth**: `1` (高于MainCamera)
   - **Projection**: `Perspective`
   - **FOV**: `60`

### 步骤4：配置MainCamera

1. 选中场景中的 **Main Camera**
2. 确保配置：
   - **Tag**: `MainCamera`
   - **Clear Flags**: `Skybox` 或 `Solid Color`
   - **Background**: 任意颜色（如黑色 #000000）
   - **Culling Mask**: **取消勾选** `UI` 层（只渲染游戏场景）
   - **Depth**: `0`

### 步骤5：设置Canvas的Render Camera

1. 选中 **Canvas**
2. 将 **UICamera** 拖拽到Canvas组件的 **Render Camera** 字段

### 步骤6：确保EventSystem存在

- 创建Canvas时会自动创建EventSystem
- 如果没有，手动创建：**GameObject** > **UI** > **Event System**

---

## 快速检查清单

运行游戏前确认：

- [ ] Canvas存在且Main.cs挂载在Canvas上
- [ ] Canvas的Render Mode是 `Screen Space - Camera`
- [ ] Canvas的Render Camera已设置为UICamera
- [ ] UICamera的Clear Flags是 `Depth Only`
- [ ] UICamera的Culling Mask只包含 `UI` 层
- [ ] UICamera的Depth大于MainCamera（如1）
- [ ] MainCamera的Tag是 `MainCamera`
- [ ] MainCamera的Culling Mask不包含 `UI` 层
- [ ] EventSystem存在
- [ ] TestUI.prefab在 `Assets/UI/prefab/` 目录下

---

## 使用诊断工具

我们提供了两个诊断工具脚本：

### 1. SceneSetupChecker（场景设置检查）

```csharp
// 在任意GameObject上挂载SceneSetupChecker.cs
// 运行游戏时自动检查
// 或在Inspector中右键 > Check Scene Setup
```

### 2. UIDebugHelper（UI系统诊断）

```csharp
// 在任意GameObject上挂载UIDebugHelper.cs
// 在Inspector中右键 > 检查UI系统状态
// 或右键 > 列出所有UI实例
```

---

## 常见问题解答

### Q1: 黑屏，没有任何UI显示
**A:** 
1. 检查Console是否有错误日志
2. 运行 `SceneSetupChecker`
3. 确认Canvas的Render Camera已设置
4. 确认UICamera的Culling Mask包含UI层

### Q2: UI显示但无法点击
**A:**
1. 检查是否有EventSystem
2. 确认Canvas有GraphicRaycaster组件
3. 确认UI元素有Raycast Target勾选

### Q3: 提示"无法加载UI预制体"
**A:**
1. 确认TestUI.prefab在 `Assets/UI/prefab/` 目录
2. 检查ResourceMgr是否正确初始化
3. 在编辑器下会使用AssetDatabase，确认路径正确

### Q4: Main Camera和UICamera都渲染了UI
**A:**
1. MainCamera的Culling Mask取消勾选UI层
2. UICamera的Culling Mask只勾选UI层

### Q5: UI层级显示不正确
**A:**
UIMgr会自动创建7个UI层级，确保：
- 每个层级的Canvas都启用了 `Override Sorting`
- Sorting Order正确设置

---

## 层级说明

UIMgr自动创建的UI层级（从低到高）：

| 层级 | Sorting Order | 说明 |
|------|---------------|------|
| Background | 0 | 背景层 |
| Normal | 100 | 普通UI |
| Info | 200 | 信息提示 |
| Top | 300 | 顶层UI |
| Popup | 400 | 弹窗 |
| Guide | 500 | 引导层 |
| TopMost | 1000 | 最顶层（如Loading） |

使用示例：
```csharp
// 在Normal层打开
UIMgr.Ins.OpenUI<TestUI>();

// 在Popup层打开
UIMgr.Ins.OpenUI<DialogUI>(UILayer.Popup);
```

---

## 完整的初始化流程

Main.cs的Awake会依次执行：

```
1. ResourceMgr.Init()  → 初始化资源管理器
2. DataTable.Init()    → 加载配置表
3. UIMgr.Init(gameObject) → 初始化UI管理器（gameObject必须是Canvas）
4. UIMgr.Ins.OpenUI<TestUI>() → 打开TestUI
```

如果任何一步失败，后续步骤都会出错。

---

## 推荐的Project Settings

### Layer设置

确保有 `UI` 层（Unity默认就有）：
1. **Edit** > **Project Settings** > **Tags and Layers**
2. 检查 **Layer 5** 是否为 `UI`

### Canvas Scaler设置（可选）

如果需要UI自适应屏幕：

1. 选中Canvas
2. 添加/配置 **Canvas Scaler**：
   - **UI Scale Mode**: `Scale With Screen Size`
   - **Reference Resolution**: `1920 x 1080`
   - **Screen Match Mode**: `Match Width Or Height`
   - **Match**: `0.5`

---

## 最后的建议

如果以上都检查过还是黑屏：

1. **查看Console日志**，看是否有报错
2. **运行UIDebugHelper**的"检查UI系统状态"
3. **运行UIDebugHelper**的"列出所有UI实例"
4. **检查TestUI.prefab结构**，确保有BUtton/Image等组件
5. **尝试在Scene视图**中查看Canvas，看UI是否存在但没渲染

祝调试顺利！
