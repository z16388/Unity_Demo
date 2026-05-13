using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// ExampleUI UI界面 - 自动生成部分
/// 此文件由工具自动生成，仅包含UI组件声明和绑定
/// 业务逻辑请在另一个partial类文件中实现
/// 
/// UI Prefab应该包含以下GameObject（使用统一命名规范）：
/// - txt_Title（Text组件）
/// - txt_Content（Text组件）
/// - btn_Confirm（Button组件）
/// - btn_Cancel（Button组件）
/// - input_Name（InputField组件）
/// - toggle_Agree（Toggle组件）
/// - slider_Volume（Slider组件）
/// 
/// 这些组件会通过名称递归查找，不受层级结构限制
/// </summary>
public partial class ExampleUI : View
{
    #region UI组件（自动生成）
    
    private Text txtTitle;
    private Text txtContent;
    private Button btnConfirm;
    private Button btnCancel;
    private InputField inputName;
    private Toggle toggleAgree;
    private Slider sliderVolume;
    
    #endregion
    
    protected override void Awake()
    {
        base.Awake();
        
        // 绑定UI组件（通过组件名称查找）
        txtTitle = FindComponent<Text>("txt_Title");
        txtContent = FindComponent<Text>("txt_Content");
        btnConfirm = FindComponent<Button>("btn_Confirm");
        btnCancel = FindComponent<Button>("btn_Cancel");
        inputName = FindComponent<InputField>("input_Name");
        toggleAgree = FindComponent<Toggle>("toggle_Agree");
        sliderVolume = FindComponent<Slider>("slider_Volume");
    }
}
