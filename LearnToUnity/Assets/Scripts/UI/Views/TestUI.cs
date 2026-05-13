using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// TestUI UI界面 - 自动生成部分
/// 此文件由工具自动生成，仅包含UI组件声明和绑定
/// 业务逻辑请在另一个partial类文件中实现
/// </summary>
public partial class TestUI : View
{
    #region UI组件（自动生成）

    private Image imgbg;
    private Button btna;

    #endregion

    protected override void Awake()
    {
        base.Awake();
        imgbg = FindComponent<Image>("img_bg");
        btna = FindComponent<Button>("btn_a");
    }
}
