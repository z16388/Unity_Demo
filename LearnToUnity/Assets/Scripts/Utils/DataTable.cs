using System.Collections;
using System.Collections.Generic;
using System.IO;
using Luban;
using UnityEngine;

public static class DataTable
{
    public static cfg.Tables Cfgs;

    public static void Init()
    {
        Cfgs = new cfg.Tables(Loader);
    }

    private static ByteBuf Loader(string file)
    {
        string path = Path.Combine(Application.dataPath, "cfgs", $"{file}.bytes");
        if (!File.Exists(path))
        {
            // 尝试直接使用相对路径（兼容性考虑）
            path = Path.Combine("Assets", "cfgs", $"{file}.bytes");
        }
        
        if (!File.Exists(path))
        {
            Debug.LogError($"❌ DataTable无法找到配置文件: {path}");
            return null;
        }
        
        return new ByteBuf(File.ReadAllBytes(path));
    }
}
