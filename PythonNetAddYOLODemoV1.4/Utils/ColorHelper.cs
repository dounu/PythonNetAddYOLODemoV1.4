using System;
using System.Collections.Generic;
using System.Drawing;

namespace PythonNetAddYOLODemo.Services
{
    /// <summary>
    /// 颜色提供者接口
    /// </summary>
    public interface IColorProvider
    {
        Color GetColor(string defectType, double confidence = 0.5);
        Color GetColorByConfidence(double confidence);
    }

    /// <summary>
    /// 颜色提供者实现
    /// </summary>
    public class ColorProvider : IColorProvider
    {
        private static readonly Dictionary<string, Color> DefectColors =
            new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
        {
            { "毛刺", Color.Aquamarine },
            { "划痕", Color.Red },
            { "压伤", Color.Blue },
            { "孔洞", Color.Green },
            { "裂纹", Color.Orange },
            { "缺胶", Color.Cyan },
            { "除胶不良", Color.GreenYellow },
            { "default", Color.Purple }
        };

        public Color GetColor(string defectType, double confidence = 0.5)
        {
            return DefectColors.TryGetValue(defectType, out Color color) ? color : DefectColors["default"];
        }

        public Color GetColorByConfidence(double confidence)
        {
            if (confidence >= 0.7) return Color.Green;
            if (confidence >= 0.4) return Color.Orange;
            return Color.Red;
        }
    }
}