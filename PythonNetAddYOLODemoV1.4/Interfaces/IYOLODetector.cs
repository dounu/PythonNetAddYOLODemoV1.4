using System;
using System.Drawing;
using System.Threading.Tasks;
using PythonNetAddYOLODemo.Models;

namespace PythonNetAddYOLODemo.Interfaces
{
    /// <summary>
    /// YOLO 检测器接口
    /// </summary>
    public interface IYOLODetector : IDisposable
    {
        /// <summary>
        /// 初始化模型
        /// </summary>
        void Initialize();

        /// <summary>
        /// 是否已初始化
        /// </summary>
        bool IsInitialized { get; }
        /// <summary>
        /// 是否已加载模型
        /// </summary>
        bool IsLoadModel { get; }
        /// <summary>
        /// 加载模型
        /// </summary>
        void LoadModel(String model_path);
        /// <summary>
        /// 检测图像（同步）
        /// </summary>
        DetectionResult Detect(Bitmap image);

        /// <summary>
        /// 检测图像（异步）
        /// </summary>
        Task<DetectionResult> DetectAsync(Bitmap image);
        /// <summary>
        /// 检测图像（同步）
        /// </summary>
        //DetectionResult Detect(Bitmap image);

        /// <summary>
        /// 获取检测器信息
        /// </summary>
        string GetDetectorInfo();

        // 更新检测参数（置信度、IoU、最大检测数）
        void UpdateParam(float? confidence = 0.5f, float? iou = 0.5f,int? max_det = 300);
        (string modelPath, float confidence) GetConfig();
    }
}