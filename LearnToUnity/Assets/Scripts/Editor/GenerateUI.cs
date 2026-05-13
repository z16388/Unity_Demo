using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI代码生成器 - 根据Prefab结构自动生成UI代码
/// 使用方法：右键点击UI Prefab -> Generate UI Code
/// </summary>
public class GenerateUI : Editor
{
    // UI代码生成路径
    private const string UI_SCRIPT_PATH = "Assets/Scripts/UI/Views/";
    
    // 支持的UI组件类型和命名前缀映射
    private static readonly Dictionary<string, string> ComponentPrefixMap = new Dictionary<string, string>
    {
        { "btn_", "Button" },
        { "txt_", "Text" },
        { "img_", "Image" },
        { "rawimg_", "RawImage" },
        { "toggle_", "Toggle" },
        { "slider_", "Slider" },
        { "scrollbar_", "Scrollbar" },
        { "dropdown_", "Dropdown" },
        { "input_", "InputField" },
        { "scroll_", "ScrollRect" },
        { "togglegroup_", "ToggleGroup" },
        { "group_", "CanvasGroup" },
        { "rect_", "RectTransform" }
    };

    [MenuItem("Assets/Generate UI Code", false, 0)]
    private static void GenerateUICode()
    {
        GameObject selectedObject = Selection.activeGameObject;
        
        if (selectedObject == null)
        {
            EditorUtility.DisplayDialog("错误", "请选择一个GameObject", "确定");
            return;
        }
        
        // 获取Prefab路径
        string prefabPath = AssetDatabase.GetAssetPath(selectedObject);
        if (string.IsNullOrEmpty(prefabPath))
        {
            EditorUtility.DisplayDialog("错误", "请选择一个Prefab文件", "确定");
            return;
        }
        
        // 生成代码
        string className = selectedObject.name;
        string code = GenerateCode(selectedObject, className);
        
        // 确保目录存在
        if (!Directory.Exists(UI_SCRIPT_PATH))
        {
            Directory.CreateDirectory(UI_SCRIPT_PATH);
        }
        
        // 保存代码文件
        string filePath = UI_SCRIPT_PATH + className + ".cs";
        File.WriteAllText(filePath, code);
        
        AssetDatabase.Refresh();
        
        EditorUtility.DisplayDialog("成功", $"UI代码已生成：\n{filePath}", "确定");
        
        // 自动选中生成的脚本文件
        Object script = AssetDatabase.LoadAssetAtPath<Object>(filePath);
        Selection.activeObject = script;
        EditorGUIUtility.PingObject(script);
    }

    [MenuItem("Assets/Generate UI Code", true)]
    private static bool ValidateGenerateUICode()
    {
        return Selection.activeGameObject != null;
    }

    /// <summary>
    /// 生成UI代码
    /// </summary>
    private static string GenerateCode(GameObject prefab, string className)
    {
        StringBuilder sb = new StringBuilder();
        
        // 添加引用
        sb.AppendLine("using UnityEngine;");
        sb.AppendLine("using UnityEngine.UI;");
        sb.AppendLine("using System;");
        sb.AppendLine();
        
        // 类定义
        sb.AppendLine($"/// <summary>");
        sb.AppendLine($"/// {className} UI界面 - 自动生成部分");
        sb.AppendLine($"/// 此文件由工具自动生成，仅包含UI组件声明和绑定");
        sb.AppendLine($"/// 业务逻辑请在另一个partial类文件中实现");
        sb.AppendLine($"/// </summary>");
        sb.AppendLine($"public partial class {className} : View");
        sb.AppendLine("{");
        
        // 收集所有UI组件
        List<UIComponentInfo> components = CollectUIComponents(prefab.transform);
        
        // 生成字段声明
        sb.AppendLine("    #region UI组件（自动生成）");
        sb.AppendLine();
        foreach (var comp in components)
        {
            sb.AppendLine($"    private {comp.ComponentType} {comp.FieldName};");
        }
        sb.AppendLine();
        sb.AppendLine("    #endregion");
        sb.AppendLine();
        
        // 生成Awake方法
        sb.AppendLine("    protected override void Awake()");
        sb.AppendLine("    {");
        sb.AppendLine("        base.Awake();");
        sb.AppendLine();
        sb.AppendLine("        // 绑定UI组件（通过组件名称查找）");
        foreach (var comp in components)
        {
            sb.AppendLine($"        {comp.FieldName} = FindComponent<{comp.ComponentType}>(\"{comp.GameObjectName}\");");
        }
        sb.AppendLine("    }");
        
        // 结束类定义
        sb.AppendLine("}");
        
        return sb.ToString();
    }

    /// <summary>
    /// 收集所有UI组件（递归遍历所有子对象）
    /// </summary>
    private static List<UIComponentInfo> CollectUIComponents(Transform root)
    {
        List<UIComponentInfo> components = new List<UIComponentInfo>();
        
        // 递归遍历所有子对象
        CollectUIComponentsRecursive(root, components);
        
        return components;
    }
    
    /// <summary>
    /// 递归收集UI组件
    /// </summary>
    private static void CollectUIComponentsRecursive(Transform transform, List<UIComponentInfo> components)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            
            // 检查是否符合命名规范
            foreach (var kvp in ComponentPrefixMap)
            {
                string prefix = kvp.Key;
                string componentType = kvp.Value;
                
                if (child.name.StartsWith(prefix))
                {
                    // 验证组件是否存在
                    Component comp = child.GetComponent(componentType);
                    if (comp != null)
                    {
                        UIComponentInfo info = new UIComponentInfo
                        {
                            GameObjectName = child.name,
                            Name = FormatName(child.name, prefix),
                            FieldName = FormatFieldName(child.name, prefix),
                            ComponentType = componentType
                        };
                        components.Add(info);
                    }
                    else
                    {
                        Debug.LogWarning($"GameObject '{child.name}' 命名符合规范但未找到 {componentType} 组件");
                    }
                    break; // 只匹配第一个符合的前缀
                }
            }
            
            // 递归检查子对象
            CollectUIComponentsRecursive(child, components);
        }
    }

    /// <summary>
    /// 格式化名称（去掉前缀，转换为帕斯卡命名）
    /// </summary>
    private static string FormatName(string name, string prefix)
    {
        // 去掉前缀（如 btn_Start -> Start）
        if (name.StartsWith(prefix))
        {
            name = name.Substring(prefix.Length);
        }
        
        // 将下划线命名转换为帕斯卡命名（如 start_game -> StartGame）
        string[] parts = name.Split('_');
        StringBuilder sb = new StringBuilder();
        
        foreach (string part in parts)
        {
            if (!string.IsNullOrEmpty(part))
            {
                sb.Append(char.ToUpper(part[0]));
                if (part.Length > 1)
                {
                    sb.Append(part.Substring(1));
                }
            }
        }
        
        return sb.ToString();
    }

    /// <summary>
    /// 格式化字段名（保留原始前缀风格）
    /// </summary>
    private static string FormatFieldName(string name, string prefix)
    {
        // 去掉下划线，保持驼峰命名（如 btn_Start -> btnStart）
        string fieldName = name.Replace("_", "");
        
        // 确保首字母小写
        if (!string.IsNullOrEmpty(fieldName))
        {
            fieldName = char.ToLower(fieldName[0]) + fieldName.Substring(1);
        }
        
        return fieldName;
    }

    /// <summary>
    /// UI组件信息
    /// </summary>
    private class UIComponentInfo
    {
        public string GameObjectName; // GameObject名称（用于查找）
        public string Name;           // 格式化后的显示名称
        public string FieldName;      // 字段名称
        public string ComponentType;  // 组件类型
    }
}
