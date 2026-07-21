using System.Collections.Generic;

namespace PythonNetAddYOLODemo.Models
{
    /// <summary>
    /// 单个检测目标
    /// </summary>
    public class DetectionItem
    {
        public double[] Bbox { get; set; }  // [x1, y1, x2, y2]
        public double Confidence { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; }

        public double Width => Bbox?[2] - Bbox?[0] ?? 0;
        public double Height => Bbox?[3] - Bbox?[1] ?? 0;
        public double Area => Width * Height;
    }

    /// <summary>
    /// 检测结果
    /// </summary>
    public class DetectionResult
    {
        public bool Success { get; set; }
        public int TotalDetections { get; set; }
        public List<DetectionItem> Detections { get; set; }
        public Config Config { get; set; }
        public ImageSize ImageShape { get; set; }
        public PerformanceData Performance { get; set; }
        public string ErrorMessage { get; set; }

        public DetectionResult()
        {
            Detections = new List<DetectionItem>();
            ImageShape = new ImageSize();
            Config = new Config();
            Performance = new PerformanceData();
        }

        public static DetectionResult CreateError(string errorMessage)
        {
            return new DetectionResult
            {
                Success = false,
                ErrorMessage = errorMessage
            };
        }
    }

    /// <summary>
    /// 图像尺寸
    /// </summary>
    public class ImageSize
    {
        public int Width { get; set; }
        public int Height { get; set; }
    }
    /// <summary>
    /// 配置参数
    /// </summary>
    public class Config
    {
        public string ModelPath { get; set; }
        public double Confidence { get; set; }
        public double iou { get; set; }
    }
    /// <summary>
    /// 性能数据
    /// </summary>
    public class PerformanceData
    {
        public long DetectionTimeMs { get; set; }
        public long ImageLoadTimeMs { get; set; }
        public long DrawTimeMs { get; set; }

        public double AverageTimePerTarget => TotalDetections > 0 ? (double)DetectionTimeMs / TotalDetections : 0;

        public int TotalDetections { get; set; }
    }
}