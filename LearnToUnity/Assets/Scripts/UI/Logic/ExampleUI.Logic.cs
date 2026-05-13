using UnityEngine;

/// <summary>
/// ExampleUI UI界面 - 业务逻辑部分
/// 此文件包含UI的业务逻辑实现
/// </summary>
public partial class ExampleUI
{
    protected override void OnInit()
    {
        base.OnInit();
        
        // 注册事件
        AddButtonListener(btnConfirm, OnConfirmClick);
        AddButtonListener(btnCancel, OnCancelClick);
        AddInputFieldListener(inputName, OnNameChanged);
        AddToggleListener(toggleAgree, OnAgreeChanged);
        AddSliderListener(sliderVolume, OnVolumeChanged);
        
        Debug.Log("ExampleUI 初始化完成");
    }
    
    protected override void OnOpen(object param)
    {
        base.OnOpen(param);
        
        // 设置默认值
        txtTitle.text = "示例UI";
        txtContent.text = "这是一个UI系统使用示例";
        sliderVolume.value = 0.5f;
        
        // 处理传入的参数
        if (param is string message)
        {
            txtContent.text = message;
        }
        
        Debug.Log("ExampleUI 打开");
    }
    
    protected override void OnClose()
    {
        base.OnClose();
        Debug.Log("ExampleUI 关闭");
    }
    
    protected override void OnRefresh(object param)
    {
        base.OnRefresh(param);
        
        if (param is string newContent)
        {
            txtContent.text = newContent;
        }
        
        Debug.Log("ExampleUI 刷新");
    }
    
    #region 事件处理
    
    private void OnConfirmClick()
    {
        Debug.Log($"确认按钮点击 - 名字: {inputName.text}, 同意: {toggleAgree.isOn}");
        
        // 可以在这里处理业务逻辑
        if (string.IsNullOrEmpty(inputName.text))
        {
            Debug.LogWarning("请输入名字！");
            return;
        }
        
        if (!toggleAgree.isOn)
        {
            Debug.LogWarning("请先同意条款！");
            return;
        }
        
        // 关闭UI
        UIMgr.Ins.CloseUI<ExampleUI>();
    }
    
    private void OnCancelClick()
    {
        Debug.Log("取消按钮点击");
        UIMgr.Ins.CloseUI<ExampleUI>();
    }
    
    private void OnNameChanged(string value)
    {
        Debug.Log($"名字输入: {value}");
    }
    
    private void OnAgreeChanged(bool value)
    {
        Debug.Log($"同意状态改变: {value}");
        // 根据同意状态启用/禁用确认按钮
        if (btnConfirm != null)
        {
            btnConfirm.interactable = value;
        }
    }
    
    private void OnVolumeChanged(float value)
    {
        Debug.Log($"音量改变: {value}");
        // 可以在这里调整实际音量
        AudioListener.volume = value;
    }
    
    #endregion
}
