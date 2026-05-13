# Unity UI系统使用指南

> ⚠️ **重要更新**：
> - UI组件命名规范统一为 `前缀_名称` 格式（如 `btn_Start`）
> - 使用 **Partial类架构**：自动生成的代码负责组件绑定，业务逻辑在另一个文件中手动实现
> - 组件在 `Awake` 中绑定，通过 `FindComponent<T>` 方法查找，不依赖层级路径
> - 详见[命名规范](#快速参考命名规范)

## 概述

这是一个完整的Unity UI管理系统，包含以下核心组件：

1. **View.cs** - UI基础类，所有UI界面的基类
2. **UIMgr.cs** - UI管理器，管理所有UI的生命周期
3. **GenerateUI.cs** - 编辑器工具，自动生成UI代码（partial类）

### Partial类架构优势

- 🔄 **关注点分离**：UI绑定和业务逻辑分开维护
- 🔧 **易于维护**：UI结构变化时只需重新生成Views文件，Logic文件不受影响
- 📁 **清晰组织**：自动代码和手动代码分目录管理
- 🚀 **提高效率**：减少重复工作，专注于业务逻辑开发

## 快速参考：命名规范

| 组件类型 | 命名前缀 | 示例 | 生成字段名 |
|---------|---------|------|-----------|
| Button | `btn_` | `btn_Start` | `btnStart` |
| Text | `txt_` | `txt_Title` | `txtTitle` |
| Image | `img_` | `img_Icon` | `imgIcon` |
| InputField | `input_` | `input_Username` | `inputUsername` |
| Toggle | `toggle_` | `toggle_Music` | `toggleMusic` |
| Slider | `slider_` | `slider_Volume` | `sliderVolume` |
| Scrollbar | `scrollbar_` | `scrollbar_Vertical` | `scrollbarVertical` |
| Dropdown | `dropdown_` | `dropdown_Quality` | `dropdownQuality` |
| ScrollRect | `scroll_` | `scroll_List` | `scrollList` |
| RawImage | `rawimg_` | `rawimg_Video` | `rawimgVideo` |
| ToggleGroup | `togglegroup_` | `togglegroup_Options` | `togglegroupOptions` |
| CanvasGroup | `group_` | `group_Panel` | `groupPanel` |
| RectTransform | `rect_` | `rect_Container` | `rectContainer` |

> **提示**：支持多级下划线命名，如 `btn_confirm_purchase` 会生成 `btnConfirmPurchase`

## Partial类快速参考

### 文件组织

| 文件类型 | 路径 | 内容 | 管理方式 |
|---------|------|------|---------|
| Views | `Assets/Scripts/UI/Views/XXX.cs` | UI组件声明和绑定 | 工具自动生成 |
| Logic | `Assets/Scripts/UI/Logic/XXX.Logic.cs` | 业务逻辑实现 | 手动编写 |

### 代码职责划分

**Views文件（自动生成）：**
```csharp
public partial class MainMenuUI : View
{
    // ✅ 组件字段声明
    private Button btnStart;
    
    // ✅ Awake中绑定组件
    protected override void Awake() { ... }
}
```

**Logic文件（手动编写）：**
```csharp
public partial class MainMenuUI
{
    // ✅ 生命周期方法实现
    protected override void OnInit() { ... }
    protected override void OnOpen(object param) { ... }
    
    // ✅ 事件处理方法
    private void OnStartClick() { ... }
    
    // ✅ 私有辅助方法
    private void DoSomething() { ... }
}
```

## 系统架构

### 1. View.cs - UI基础类

所有UI界面都应继承自`View`类，它提供了：

- 完整的生命周期管理（OnAwake、OnInit、OnOpen、OnClose、OnHide、OnShow、OnRefresh）
- **可重写的 `Awake()` 方法**，用于在子类中绑定UI组件
- UI组件查找方法：
  - `FindComponent<T>(gameObjectName)` - 通过GameObject名称递归查找（推荐）
  - `Find<T>(path)` - 通过层级路径查找（兼容复杂场景）
- 事件注册辅助方法（AddButtonListener、AddToggleListener等）
- 透明度和交互状态控制

**组件查找方式对比**：

| 方法 | 说明 | 优点 | 缺点 |
|------|------|------|------|
| `FindComponent<T>("btn_Start")` | 通过GameObject名称递归查找 | 不依赖路径，UI结构调整灵活 | 需要保证名称唯一 |
| `Find<T>("Panel/btn_Start")` | 通过层级路径查找 | 支持同名对象 | 路径硬编码，维护困难 |

> **推荐**：使用 `FindComponent<T>` 方法配合统一命名规范，在 `Awake` 中绑定组件

### 2. UIMgr.cs - UI管理器

UI管理器提供以下功能：

- UI的加载、显示、隐藏、关闭、销毁
- UI层级管理（Background、Normal、Info、Top、Popup、Guide、TopMost）
- UI栈管理（支持返回上一个UI）
- UI预加载
- 批量UI操作

### 3. GenerateUI.cs - 代码生成器

自动根据Prefab结构生成UI代码，支持的组件类型：

- **btn_** - Button（按钮）
- **txt_** - Text（文本）
- **img_** - Image（图片）
- **rawimg_** - RawImage（原始图片）
- **input_** - InputField（输入框）
- **toggle_** - Toggle（多选框/开关）
- **slider_** - Slider（滑动条）
- **scrollbar_** - Scrollbar（滚动条）
- **dropdown_** - Dropdown（下拉框）
- **scroll_** - ScrollRect（滚动视图）
- **togglegroup_** - ToggleGroup（多选组）
- **group_** - CanvasGroup（画布组）
- **rect_** - RectTransform（矩形变换）

**组件查找机制**：
- 使用 `FindComponent<T>(gameObjectName)` 方法通过GameObject名称递归查找
- **不依赖层级路径**，UI结构调整时无需修改代码
- 查找效率高，会遍历整个子树直到找到匹配的GameObject
- 避免了路径硬编码带来的维护问题

## 使用方法

### 步骤1：初始化UI系统

在游戏启动时初始化UI管理器：

```csharp
// 在游戏启动脚本中
void Start()
{
    GameObject canvas = GameObject.Find("Canvas");
    UIMgr.Init(canvas);
}
```

### 步骤2：创建UI Prefab

1. 在Unity中创建UI预制体
2. 将预制体放在 `Resources/UI/` 目录下
3. **重要：UI元素必须使用统一的下划线命名规范**

#### 命名规范（必须遵守）：

使用 `前缀_名称` 的格式，支持多级下划线命名：

- **按钮**：`btn_名称` 例如 `btn_Start`、`btn_Close`、`btn_confirm_submit`
- **文本**：`txt_名称` 例如 `txt_Title`、`txt_Score`、`txt_player_name`
- **图片**：`img_名称` 例如 `img_Icon`、`img_Background`、`img_player_avatar`
- **原始图片**：`rawimg_名称` 例如 `rawimg_Video`
- **输入框**：`input_名称` 例如 `input_Username`、`input_Password`、`input_search_keyword`
- **多选框**：`toggle_名称` 例如 `toggle_Music`、`toggle_Sound`、`toggle_auto_save`
- **滑动条**：`slider_名称` 例如 `slider_Volume`、`slider_Brightness`
- **滚动条**：`scrollbar_名称` 例如 `scrollbar_Vertical`
- **下拉框**：`dropdown_名称` 例如 `dropdown_Quality`、`dropdown_Language`
- **滚动视图**：`scroll_名称` 例如 `scroll_List`、`scroll_Content`
- **多选组**：`togglegroup_名称` 例如 `togglegroup_Difficulty`
- **画布组**：`group_名称` 例如 `group_Panel`
- **矩形变换**：`rect_名称` 例如 `rect_Container`

> **说明**：
> - 前缀必须小写，后面跟下划线
> - 名称部分可以使用多级下划线分隔（如 `btn_confirm_purchase`）
> - 生成的字段名会自动转换为驼峰命名（如 `btn_Start` → `btnStart`，`btn_confirm_purchase` → `btnConfirmPurchase`）
> - 组件会通过名称递归查找，**不依赖层级路径**，因此同名组件应避免重复

示例UI结构：
```
MainMenuUI (Prefab)
├── txt_Title
├── btn_Start
├── btn_Settings  
├── btn_Quit
└── Panel
    ├── img_Background
    └── toggle_Music
```

### 步骤3：生成UI代码

1. 在Unity编辑器中右键点击UI Prefab
2. 选择 `Generate UI Code`
3. 代码将自动生成到 `Assets/Scripts/UI/Views/` 目录

生成的代码示例（partial类，只包含组件绑定）：

```csharp
/// <summary>
/// MainMenuUI UI界面 - 自动生成部分
/// 此文件由工具自动生成，仅包含UI组件声明和绑定
/// 业务逻辑请在另一个partial类文件中实现
/// </summary>
public partial class MainMenuUI : View
{
    #region UI组件（自动生成）
    
    private Text txtTitle;
    private Button btnStart;
    private Button btnSettings;
    private Button btnQuit;
    private Image imgBackground;
    private Toggle toggleMusic;
    
    #endregion
    
    protected override void Awake()
    {
        base.Awake();
        
        // 绑定UI组件（通过组件名称查找）
        txtTitle = FindComponent<Text>("txt_Title");
        btnStart = FindComponent<Button>("btn_Start");
        btnSettings = FindComponent<Button>("btn_Settings");
        btnQuit = FindComponent<Button>("btn_Quit");
        imgBackground = FindComponent<Image>("img_Background");
        toggleMusic = FindComponent<Toggle>("toggle_Music");
    }
}
```
    
    protected override void OnOpen(object param)
    {
        base.OnOpen(param);
        // TODO: 处理打开UI的逻辑
    }
    
    #region 事件处理
    
    private void OnStartClick()
    {
        // TODO: 处理Start按钮点击
    }
    
    private void OnSettingsClick()
    {
        // TODO: 处理Settings按钮点击
    }
    
    private void OnQuitClick()
    {
        // TODO: 处理Quit按钮点击
    }
    
    private void OnMusicValueChanged(bool value)
    {
        // TODO: 处理Music值改变
    }
    
    #endregion
}
```

### 步骤4：手动创建业务逻辑部分

在另一个目录（如 `Assets/Scripts/UI/Logic/`）创建同名的partial类文件来实现业务逻辑：

```csharp
// 文件路径: Assets/Scripts/UI/Logic/MainMenuUI.Logic.cs
using UnityEngine;

/// <summary>
/// MainMenuUI UI界面 - 业务逻辑部分
/// 此文件包含UI的业务逻辑实现
/// </summary>
public partial class MainMenuUI
{
    protected override void OnInit()
    {
        base.OnInit();
        
        // 注册事件
        AddButtonListener(btnStart, OnStartClick);
        AddButtonListener(btnSettings, OnSettingsClick);
        AddButtonListener(btnQuit, OnQuitClick);
        AddToggleListener(toggleMusic, OnMusicValueChanged);
    }
    
    protected override void OnOpen(object param)
    {
        base.OnOpen(param);
        
        // 设置标题文本
        txtTitle.text = "主菜单";
        
        // 加载音乐设置
        toggleMusic.isOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
    }
    
    private void OnStartClick()
    {
        // 关闭当前UI
        UIMgr.Ins.CloseUI<MainMenuUI>();
        
        // 打开游戏UI
        UIMgr.Ins.OpenUI<GameUI>(UILayer.Normal);
    }
    
    private void OnSettingsClick()
    {
        UIMgr.Ins.OpenUI<SettingsUI>(UILayer.Popup);
    }
    
    private void OnQuitClick()
    {
        Application.Quit();
    }
    
    private void OnMusicValueChanged(bool value)
    {
        // 保存音乐设置
        PlayerPrefs.SetInt("MusicEnabled", value ? 1 : 0);
        
        // 控制音乐播放
        AudioListener.volume = value ? 1 : 0;
    }
}
```

> **说明**：
> - 自动生成的代码放在 `Assets/Scripts/UI/Views/` 目录
> - 手动编写的业务逻辑放在 `Assets/Scripts/UI/Logic/` 目录（或其他你喜欢的路径）
> - 两个partial类会在编译时自动合并
> - 自动生成部分可随时重新生成，不会影响业务逻辑部分

### 步骤5：使用UI管理器

在代码中打开、关闭、刷新UI：

```csharp
// 打开UI（不需要传入UI名称，通过泛型自动推导）
UIMgr.Ins.OpenUI<MainMenuUI>();

// 打开UI并指定层级
UIMgr.Ins.OpenUI<GameUI>(UILayer.Normal);

// 打开UI并传递参数
UIMgr.Ins.OpenUI<GameUI>(UILayer.Normal, new GameUIParam { Level = 1 });

// 关闭UI
UIMgr.Ins.CloseUI<MainMenuUI>();

// 关闭UI并销毁
UIMgr.Ins.CloseUI<MainMenuUI>(destroy: true);

// 隐藏UI（不销毁）
UIMgr.Ins.HideUI<MainMenuUI>();

// 显示UI
UIMgr.Ins.ShowUI<MainMenuUI>();

// 刷新UI
UIMgr.Ins.RefreshUI<MainMenuUI>(someData);

// 获取UI实例
MainMenuUI ui = UIMgr.Ins.GetUI<MainMenuUI>();

// 检查UI是否已加载
bool isLoaded = UIMgr.Ins.IsUILoaded<MainMenuUI>();

// 检查UI是否可见
bool isVisible = UIMgr.Ins.IsUIVisible<MainMenuUI>();

// 预加载UI
UIMgr.Ins.PreloadUI<MainMenuUI>();

// 卸载UI
UIMgr.Ins.UnloadUI<MainMenuUI>();

// 关闭所有UI
UIMgr.Ins.CloseAllUI();

// 使用UI栈返回上一个UI
UIMgr.Ins.OpenUI<MainMenuUI>(useStack: true);
UIMgr.Ins.OpenUI<SettingsUI>(useStack: true);
UIMgr.Ins.GoBack(); // 返回MainMenuUI
```

## UI层级说明

系统提供了7个UI层级，从低到高：

- **Background (0)** - 背景层
- **Normal (100)** - 普通UI层
- **Info (200)** - 信息提示层
- **Top (300)** - 顶层UI
- **Popup (400)** - 弹窗层
- **Guide (500)** - 引导层
- **TopMost (1000)** - 最顶层（如Loading）

## 高级功能

### 1. UI参数传递

```csharp
// 定义参数类
public class ShopUIParam
{
    public int ItemId;
    public string ItemName;
}

// 打开UI并传递参数
var param = new ShopUIParam { ItemId = 1001, ItemName = "宝剑" };
UIMgr.Ins.OpenUI<ShopUI>(UILayer.Normal, param);

// 在UI中接收参数
protected override void OnOpen(object param)
{
    base.OnOpen(param);
    
    if (param is ShopUIParam shopParam)
    {
        txtItemName.text = shopParam.ItemName;
        LoadItemData(shopParam.ItemId);
    }
}
```

### 2. UI栈管理

```csharp
// 使用UI栈打开多个UI
UIMgr.Ins.OpenUI<MenuUI>(UILayer.Normal, useStack: true);
UIMgr.Ins.OpenUI<InventoryUI>(UILayer.Normal, useStack: true);
UIMgr.Ins.OpenUI<ItemDetailUI>(UILayer.Normal, useStack: true);

// 返回上一个UI（ItemDetailUI -> InventoryUI）
UIMgr.Ins.GoBack();

// 再次返回（InventoryUI -> MenuUI）
UIMgr.Ins.GoBack();
```

### 3. 自定义UI行为

```csharp
public class AnimatedUI : View
{
    protected override void OnOpen(object param)
    {
        base.OnOpen(param);
        
        // 播放打开动画
        SetAlpha(0);
        DOTween.To(() => CanvasGroup.alpha, x => CanvasGroup.alpha = x, 1, 0.3f);
    }
    
    protected override void OnClose()
    {
        // 播放关闭动画
        DOTween.To(() => CanvasGroup.alpha, x => CanvasGroup.alpha = x, 0, 0.3f)
            .OnComplete(() => base.OnClose());
    }
}
```

## 注意事项

1. **Prefab路径**：所有UI Prefab必须放在 `Resources/UI/` 目录下
2. **命名规范**：UI元素必须使用 `前缀_名称` 格式（如 `btn_Start`、`txt_Title`、`input_Username`）
3. **唯一性**：避免在同一UI中使用重复的GameObject名称，因为组件通过名称递归查找
4. **Partial类**：自动生成的代码使用partial类，业务逻辑应在另一个partial类文件中实现
5. **目录组织**：建议将自动生成的代码放在 `UI/Views/`，业务逻辑放在 `UI/Logic/`
6. **UI层级**：合理使用UI层级，避免UI显示顺序错误
7. **内存管理**：不再使用的UI应及时销毁，释放内存
8. **查找方式**：`FindComponent` 方法在Awake阶段执行，通过名称递归查找组件

### 查找性能说明

- `FindComponent<T>` 会递归遍历所有子对象，直到找到第一个匹配的GameObject
- 查找只在UI初始化时执行一次（Awake阶段），不会影响运行时性能
- 如果UI结构非常复杂（超过100个子对象），建议使用路径查找 `Find<T>`
- 查找顺序：先检查当前对象，然后深度优先遍历子对象树

### Partial类最佳实践

**为什么使用Partial类？**

1. **关注点分离**：自动生成的组件绑定代码和手动编写的业务逻辑分离
2. **可重复生成**：UI结构变化时，可以随时重新生成Views文件，不影响Logic文件
3. **版本控制友好**：自动生成的代码可以不纳入版本控制（.gitignore），减少冲突
4. **团队协作**：UI设计师修改UI后，程序员只需重新生成即可，不会丢失业务逻辑

**工作流程示例：**

```
1. 创建UI Prefab (btn_Start, txt_Title...)
   ↓
2. 生成代码 → UI/Views/MainMenuUI.cs (自动)
   ↓
3. 创建Logic → UI/Logic/MainMenuUI.Logic.cs (手动)
   ↓
4. UI结构变化 (添加 btn_Settings)
   ↓
5. 重新生成 → UI/Views/MainMenuUI.cs (覆盖)
   ↓
6. Logic文件完全不受影响 ✅
```

### 命名最佳实践

✅ **推荐**：
```
btn_Start
txt_player_name
input_search_keyword
toggle_auto_save
```

❌ **不推荐**：
```
Start (缺少前缀)
btn-Start (使用连字符)
Button_Start (前缀大写)
btnStart (缺少下划线)
```

## 完整示例

### 自动生成部分 (LoginUI.cs)

```csharp
// 文件路径: Assets/Scripts/UI/Views/LoginUI.cs
// 此文件由工具自动生成
using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// LoginUI UI界面 - 自动生成部分
/// 此文件由工具自动生成，仅包含UI组件声明和绑定
/// 业务逻辑请在另一个partial类文件中实现
/// </summary>
public partial class LoginUI : View
{
    #region UI组件（自动生成）
    
    private InputField inputUsername;
    private InputField inputPassword;
    private Button btnLogin;
    private Button btnRegister;
    private Toggle toggleRemember;
    private Text txtError;
    
    #endregion
    
    protected override void Awake()
    {
        base.Awake();
        
        // 绑定UI组件（通过组件名称查找）
        inputUsername = FindComponent<InputField>("input_Username");
        inputPassword = FindComponent<InputField>("input_Password");
        btnLogin = FindComponent<Button>("btn_Login");
        btnRegister = FindComponent<Button>("btn_Register");
        toggleRemember = FindComponent<Toggle>("toggle_Remember");
        txtError = FindComponent<Text>("txt_Error");
    }
}
```

### 业务逻辑部分 (LoginUI.Logic.cs)

```csharp
// 文件路径: Assets/Scripts/UI/Logic/LoginUI.Logic.cs
// 此文件手动编写，包含业务逻辑
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// LoginUI UI界面 - 业务逻辑部分
/// </summary>
public partial class LoginUI
{
    protected override void OnInit()
    {
        base.OnInit();
        
        // 注册事件
        AddButtonListener(btnLogin, OnLoginClick);
        AddButtonListener(btnRegister, OnRegisterClick);
    }
    
    protected override void OnOpen(object param)
    {
        base.OnOpen(param);
        
        // 清空错误提示
        txtError.text = "";
        
        // 加载记住的用户名
        if (PlayerPrefs.HasKey("Username"))
        {
            inputUsername.text = PlayerPrefs.GetString("Username");
            toggleRemember.isOn = true;
        }
    }
    
    private void OnLoginClick()
    {
        string username = inputUsername.text;
        string password = inputPassword.text;
        
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            txtError.text = "用户名或密码不能为空";
            return;
        }
        
        // 发送登录请求
        NetworkManager.Instance.Login(username, password, OnLoginSuccess, OnLoginFailed);
        
        // 保存用户名
        if (toggleRemember.isOn)
        {
            PlayerPrefs.SetString("Username", username);
        }
    }
    
    private void OnRegisterClick()
    {
        UIMgr.Ins.OpenUI<RegisterUI>("RegisterUI", UILayer.Popup);
    }
    
    private void OnLoginSuccess()
    {
        UIMgr.Ins.CloseUI("LoginUI", destroy: true);
        UIMgr.Ins.OpenUI<MainMenuUI>("MainMenuUI", UILayer.Normal);
    }
    
    private void OnLoginFailed(string error)
    {
        txtError.text = error;
    }
}
```
using UnityEngine;
using UnityEngine.UI;

public class LoginUI : View
{
    private InputField inputUsername;
    private InputField inputPassword;
    private Button btnLogin;
    private Button btnRegister;
    private Toggle toggleRemember;
    private Text txtError;
    
    protected override void OnInit()
    {
        base.OnInit();
        
        inputUsername = FindComponent<InputField>("input_Username");
        inputPassword = FindComponent<InputField>("input_Password");
        btnLogin = FindComponent<Button>("btn_Login");
        btnRegister = FindComponent<Button>("btn_Register");
        toggleRemember = FindComponent<Toggle>("toggle_Remember");
        txtError = FindComponent<Text>("txt_Error");
        
        AddButtonListener(btnLogin, OnLoginClick);
        AddButtonListener(btnRegister, OnRegisterClick);
    }
    
    protected override void OnOpen(object param)
    {
        base.OnOpen(param);
        
        // 清空错误提示
        txtError.text = "";
        
        // 加载记住的用户名
        if (PlayerPrefs.HasKey("Username"))
        {
            inputUsername.text = PlayerPrefs.GetString("Username");
            toggleRemember.isOn = true;
        }
    }
    
    private void OnLoginClick()
    {
        string username = inputUsername.text;
        string password = inputPassword.text;
        
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            txtError.text = "用户名或密码不能为空";
            return;
        }
        
        // 发送登录请求
        NetworkManager.Instance.Login(username, password, OnLoginSuccess, OnLoginFailed);
        
        // 保存用户名
        if (toggleRemember.isOn)
        {
            PlayerPrefs.SetString("Username", username);
        }
    }
    
    private void OnRegisterClick()
    {
        UIMgr.Ins.OpenUI<RegisterUI>(UILayer.Popup);
    }
    
    private void OnLoginSuccess()
    {
        UIMgr.Ins.CloseUI<LoginUI>(destroy: true);
        UIMgr.Ins.OpenUI<MainMenuUI>(UILayer.Normal);
    }
    
    private void OnLoginFailed(string error)
    {
        txtError.text = error;
    }
}
```

## 总结

这个UI系统提供了：

✅ 完整的UI生命周期管理  
✅ 自动代码生成，提高开发效率  
✅ **Partial类架构，分离UI绑定和业务逻辑**  
✅ 灵活的UI层级管理  
✅ 丰富的UI组件支持  
✅ 简洁的API，易于使用  
✅ **组件在Awake阶段绑定，性能可靠**  

### 项目结构示例

```
Assets/Scripts/UI/
├── View.cs                          # UI基础类
├── Views/                           # 自动生成的UI代码（partial类）
│   ├── MainMenuUI.cs               # 组件声明和绑定
│   ├── LoginUI.cs
│   └── SettingsUI.cs
├── Logic/                           # 手动编写的业务逻辑（partial类）
│   ├── MainMenuUI.Logic.cs         # 事件处理和业务逻辑
│   ├── LoginUI.Logic.cs
│   └── SettingsUI.Logic.cs
└── Utils/
    └── UIMgr.cs                     # UI管理器
```

### 开发工作流

1. 在Unity中创建UI Prefab（遵循命名规范）
2. 右键Prefab → `Generate UI Code`
3. 自动生成的代码会创建在 `UI/Views/` 目录
4. 手动在 `UI/Logic/` 目录创建同名的 `.Logic.cs` 文件
5. 在 Logic 文件中实现业务逻辑
6. UI结构修改后，可重新生成 Views 代码，不影响 Logic 文件

开始使用这个系统，让你的Unity UI开发更加高效和可维护！
