using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class TestUI
{
    protected override void OnInit()
    {
        base.OnInit();
        
        // 在这里编写UI的初始化逻辑，例如添加按钮点击事件等
        if (btna != null)
        {
            btna.onClick.AddListener(OnBtnAClick);
            Debug.Log("✅ TestUI: 按钮事件绑定完成");
        }
        else
        {
            Debug.LogWarning("⚠️ TestUI: 找不到名为 'btn_a' 的按钮组件");
        }
        
        if (imgbg != null)
        {
            Debug.Log("✅ TestUI: 背景图组件绑定完成");
        }
        else
        {
            Debug.LogWarning("⚠️ TestUI: 找不到名为 'img_bg' 的背景图组件");
        }
        
        Debug.Log("TestUI initialized!");
    }

    private void OnBtnAClick()
    {
        Debug.Log("Button A clicked!");
    }
}
