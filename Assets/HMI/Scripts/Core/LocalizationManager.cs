using System;
using System.Collections.Generic;

namespace HMI.Scripts.Core
{
    public enum Language
    {
        English,
        Chinese
    }

    /// <summary>
    /// Custom lightweight localization manager.
    /// Maps string keys to localized translations and notifies subscribers when changed.
    /// </summary>
    public static class LocalizationManager
    {
        public static event Action OnLanguageChanged;
        public static Language CurrentLanguage { get; private set; } = Language.English;

        // Key -> [English, Chinese]
        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "Hi, Rosen", new[] { "Hi, Rosen", "你好, Rosen" } },
            { "Control", new[] { "Control", "控制" } },
            { "Setting", new[] { "Setting", "设置" } },
            { "Light", new[] { "Light", "灯光" } },
            { "Drive", new[] { "Drive", "驾驶" } },
            { "ADAS", new[] { "ADAS", "智驾" } },
            { "Security", new[] { "Security", "安全" } },
            { "Switch to normal mode.", new[] { "Switch to normal mode.", "切换至普通模式" } },
            
            // Setting Subscreen Translations
            { "SYSTEM SETTINGS", new[] { "SYSTEM SETTINGS", "系统设置" } },
            { "Display Brightness", new[] { "Display Brightness", "屏幕亮度" } },
            { "System Volume", new[] { "System Volume", "系统音量" } },
            { "Lane Keep Assist", new[] { "Lane Keep Assist", "车道保持辅助" } },
            
            // Lighting Subscreen Translations
            { "LIGHTING CONTROL", new[] { "LIGHTING CONTROL", "车灯控制" } },
            { "Cabin Dome Light", new[] { "Cabin Dome Light", "车顶阅读灯" } },
            { "Headlights Mode", new[] { "Headlights Mode", "前照大灯模式" } },
            { "Ambient Light Color", new[] { "Ambient Light Color", "氛围灯颜色" } },
            
            // Driving Subscreen Translations
            { "DRIVING CONFIGURATION", new[] { "DRIVING CONFIGURATION", "驾驶动态配置" } },
            { "Regenerative Braking", new[] { "Regenerative Braking", "动能回收等级" } },
            { "Steering Feel", new[] { "Steering Feel", "转向手感模式" } },

            // ADAS Subscreen Translations
            { "ADAS SYSTEM", new[] { "ADAS SYSTEM", "智能驾驶辅助" } },
            { "Collision Warning", new[] { "Collision Warning", "碰撞预警灵敏度" } },
            { "Auto Lane Change", new[] { "Auto Lane Change", "自动辅助变道" } },
            { "Blind Spot Monitor", new[] { "Blind Spot Monitor", "并线盲区监测" } },

            // Security Subscreen Translations
            { "SECURITY & SAFETY", new[] { "SECURITY & SAFETY", "安全与守护" } },
            { "Sentry Mode", new[] { "Sentry Mode", "哨兵模式" } },
            { "Speed Limit Warning", new[] { "Speed Limit Warning", "超速安全警报" } },
            { "Valet Mode", new[] { "Valet Mode", "代客泊车模式" } },

            // Common states
            { "AUTO", new[] { "AUTO", "自动" } },
            { "ON", new[] { "ON", "开启" } },
            { "OFF", new[] { "OFF", "关闭" } },
            { "LOW", new[] { "LOW", "弱" } },
            { "MEDIUM", new[] { "MEDIUM", "中" } },
            { "HIGH", new[] { "HIGH", "强" } },
            { "COMFORT", new[] { "COMFORT", "舒适" } },
            { "STANDARD", new[] { "STANDARD", "标准" } },
            { "SPORT", new[] { "SPORT", "运动" } }
        };

        public static void ToggleLanguage()
        {
            CurrentLanguage = CurrentLanguage == Language.English ? Language.Chinese : Language.English;
            OnLanguageChanged?.Invoke();
        }

        public static string GetString(string key)
        {
            if (Translations.TryGetValue(key, out var localizedValues))
            {
                return localizedValues[(int)CurrentLanguage];
            }
            return key; // Return raw key as fallback
        }
    }
}
