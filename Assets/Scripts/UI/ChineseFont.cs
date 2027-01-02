using UnityEngine;

/// <summary>中文动态字体：优先使用系统中文字体，避免内置 Arial 缺中文变方块。</summary>
public static class ChineseFont
{
    private static Font cached;

    public static Font Get()
    {
        if (cached != null) return cached;
        // 中文注释：安卓常见中文字体名，逐个尝试，找不到再回退内置字体
        string[] names = { "Noto Sans CJK SC", "Noto Sans SC", "Droid Sans Fallback", "Microsoft YaHei", "PingFang SC", "sans-serif" };
        foreach (string name in names)
        {
            Font font = Font.CreateDynamicFontFromOSFont(name, 32);
            if (font != null)
            {
                cached = font;
                return cached;
            }
        }
        cached = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return cached;
    }
}
