using Python.Runtime;
using PythonNetAddYOLODemo.Interfaces;
using PythonNetAddYOLODemo.Models;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;

namespace PythonNetAddYOLODemo.Python
{
    /// <summary>
    /// YOLO 检测器实现
    /// </summary>
    public class YOLODetector : IYOLODetector
    {
        private readonly IPythonManager _pythonManager;
        private dynamic _yoloModule;
        private bool _isInitialized = false;
        private bool _isLoadModel = false;
        private bool _disposed = false;

        // 检测参数
        public float ConfidenceThreshold { get; set; } = 0.05f;
        public float IoUThreshold { get; set; } = 0.7f;
        public int Max_det { get; set; } = 300;

        public bool IsInitialized => _isInitialized;
        public bool IsLoadModel => _isLoadModel;

        public YOLODetector() : this(PythonManager.Instance)
        {
        }

        public YOLODetector(IPythonManager pythonManager)
        {
            _pythonManager = pythonManager;
        }

        public void Initialize()
        {
            if (_isInitialized) return;

            _pythonManager.Initialize();

            //_yoloModule = _pythonManager.ImportModule("YOLO_Run");
            _yoloModule = _pythonManager.ImportModule("YOLO_RunV1_2");

            _isInitialized = true;
        }
        /// <summary>
        /// 加载模型
        /// </summary>
        public void LoadModel(String model_path)
        {
            if (!_isInitialized)
                throw new InvalidOperationException("检测器未初始化");
            if (_yoloModule == null)
                throw new InvalidOperationException("Python 模块未加载");

            using (Py.GIL())
            {
                // 执行加载
                _yoloModule.load_model(model_path);
            }
            _isLoadModel = true;

        }
        /// <summary>
        /// 检测图像（同步）
        /// </summary>
        public DetectionResult Detect(Bitmap image)
        {
            if (image == null)
                return DetectionResult.CreateError("图像为空");
            if (!_isInitialized)
                return DetectionResult.CreateError("检测器未初始化");
            if (!_isLoadModel)
                return DetectionResult.CreateError("模型未加载");

            var result = new DetectionResult();

            try
            {

                UpdateParam(confidence: ConfidenceThreshold, iou: IoUThreshold, max_det: Max_det);
                // 简化：直接使用 Execute，不需要泛型参数
                _pythonManager.Execute(() =>
                {
                    dynamic np = Py.Import("numpy");
                    dynamic cv2 = Py.Import("cv2");

                    // 转换图像
                    byte[] imageData = ImageToBytes(image);
                    dynamic npImage = np.frombuffer(imageData, dtype: "uint8");
                    dynamic cvImage = cv2.imdecode(npImage, cv2.IMREAD_COLOR);


                    // 执行检测
                    dynamic pyResult = _yoloModule.run(cvImage);

                    // 解析结果
                    result.Success = pyResult["success"];
                    result.TotalDetections = pyResult["total_detections"];
                    result.ImageShape.Width = pyResult["image_shape"]["width"];
                    result.ImageShape.Height = pyResult["image_shape"]["height"];

                    result.Config.ModelPath = pyResult["config"]["model_path"];
                    result.Config.Confidence = pyResult["config"]["conf_threshold"];
                    result.Config.iou = pyResult["config"]["iou_threshold"];

                    foreach (dynamic detection in pyResult["detections"])
                    {
                        result.Detections.Add(new DetectionItem
                        {
                            Bbox = ((dynamic)detection["bbox"]),
                            Confidence = detection["confidence"],
                            ClassId = detection["class_id"],
                            ClassName = detection["class_name"]
                        });
                    }
                });

            }
            catch (Exception ex)
            {
                return DetectionResult.CreateError($"检测失败: {ex.Message}");
            }

            return result;
        }
        /// <summary>
        /// 检测图像（异步）
        /// </summary>
        public async Task<DetectionResult> DetectAsync(Bitmap image)
        {
            return await Task.Run(() => Detect(image));
            //return Detect(image);
        }
        public string GetDetectorInfo()
        {
            return $"YOLO 检测器 | 置信度阈值: {ConfidenceThreshold} | 已初始化: {_isInitialized}";
        }
        public void UpdateParam(float? confidence = 0.5f, float? iou = 0.55f, int? max_det = 300)
        {
            if (!_isInitialized)
                throw new InvalidOperationException("检测器未初始化");

            using (Py.GIL())
            {
                dynamic pyConf = _yoloModule;
                // 调用 Python 的 update_config 函数
                if (confidence.HasValue || iou.HasValue || max_det.HasValue)
                {
                    pyConf.update_param(confidence, iou, max_det);
                    Console.WriteLine(string.Format("置信度阈值:{0};iou:{1};max_det:{2};", confidence, iou, max_det));
                }
            }
            // 更新本地属性
            if (confidence.HasValue) ConfidenceThreshold = confidence.Value;
            if (iou.HasValue) IoUThreshold = iou.Value;
            if (max_det.HasValue) Max_det = max_det.Value;
        }

        public (string modelPath, float confidence) GetConfig()
        {
            using (Py.GIL())
            {
                dynamic config = _yoloModule.get_config();
                return (config["model_path"].ToString(), (float)config["confidence"]);
            }
        }

        private byte[] ImageToBytes(Bitmap img)
        {
            using (var stream = new System.IO.MemoryStream())
            {
                img.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                return stream.ToArray();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            try
            {
                if (_yoloModule != null)
                {
                    _yoloModule = null;
                }
                // 强制垃圾回收，释放 Python 对象引用
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                _pythonManager.Dispose();
                // 关闭 Python 引擎（内部自动处理 GIL 释放）
                AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
                PythonEngine.Shutdown();
                AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"YOLODetector Dispose 异常: {ex.Message}");
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}