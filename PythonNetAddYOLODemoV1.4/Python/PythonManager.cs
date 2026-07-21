using Python.Runtime;
using PythonNetAddYOLODemo.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace PythonNetAddYOLODemo.Python
{
    public class PythonManager : IPythonManager
    {
        private static PythonManager _instance;
        private static readonly object _lock = new object();

        private bool _isInitialized = false;
        private string _initializationError = null;

        public string PythonDllPath { get; private set; }
        public string PythonHome { get; private set; }
        public string[] ExtraPythonPaths { get; set; }

        public bool IsInitialized => _isInitialized;
        public string InitializationError => _initializationError;

        private PythonManager()
        {
            ExtraPythonPaths = new[]
            {
                @"D:\A2684\Code\Python\YOLOv8Demo",
                @"C:\Users\24558\PycharmProjects\YOLOv8DemoV1.0"
            };
        }

        public static PythonManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new PythonManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public void Initialize()
        {
            if (_isInitialized) return;

            // 路径候选列表（按优先级排序）
            var candidates = new[]
            {
                new { Dll = @"C:\Users\A2684\AppData\Local\Programs\Python\Python310\python310.dll", Home = @"C:\Users\A2684\AppData\Local\Programs\Python\Python310" },
                new { Dll = @"C:\Users\24558\AppData\Local\Programs\Python\Python310\python310.dll", Home = @"C:\Users\24558\AppData\Local\Programs\Python\Python310" }
            };

            try
            {
                // 查找第一个存在的路径
                bool found = false;
                foreach (var item in candidates)
                {
                    if (File.Exists(item.Dll) && Directory.Exists(item.Home))
                    {
                        PythonDllPath = item.Dll;
                        PythonHome = item.Home;
                        found = true;
                        break; // ★ 找到后立即跳出
                    }
                }

                if (!found)
                {
                    _initializationError = "未找到有效的 Python 环境";
                    throw new FileNotFoundException(_initializationError);
                }

                // 设置环境
                Runtime.PythonDLL = PythonDllPath;
                Environment.SetEnvironmentVariable("PYTHONHOME", PythonHome);

                // 初始化引擎
                PythonEngine.Initialize();

                PythonEngine.BeginAllowThreads();
                // 添加路径（必须在 GIL 内执行）
                using (Py.GIL())
                {
                    dynamic sys = Py.Import("sys");

                    string libPath = Path.Combine(PythonHome, "Lib");
                    if (Directory.Exists(libPath))
                        sys.path.append(libPath);

                    string sitePackagesPath = Path.Combine(PythonHome, "Lib", "site-packages");
                    if (Directory.Exists(sitePackagesPath))
                        sys.path.append(sitePackagesPath);

                    foreach (string path in ExtraPythonPaths)
                    {
                        if (Directory.Exists(path))
                            sys.path.append(path);
                    }
                }

                _isInitialized = true;
                _initializationError = null;
            }
            catch (Exception ex)
            {
                _isInitialized = false;
                _initializationError = ex.Message;
                throw;
            }
        }

        public void Execute(Action action)
        {
            if (!_isInitialized)
                throw new InvalidOperationException($"Python 环境未初始化: {_initializationError}");

            using (Py.GIL())
            {
                action();
            }
        }

        public T Execute<T>(Func<T> action)
        {
            if (!_isInitialized)
                throw new InvalidOperationException($"Python 环境未初始化: {_initializationError}");

            using (Py.GIL())
            {
                return action();
            }
        }

        public dynamic ImportModule(string moduleName)
        {
            if (!_isInitialized)
                throw new InvalidOperationException($"Python 环境未初始化: {_initializationError}");

            using (Py.GIL())
            {
                return Py.Import(moduleName);
            }
        }

        public string GetPythonVersion()
        {
            using (Py.GIL())
            {
                dynamic sys = Py.Import("sys");
                return $"{sys.version_info.major}.{sys.version_info.minor}.{sys.version_info.micro}";
            }
        }

        public void Dispose()
        {
            if (!_isInitialized) return;

            try
            {
                // 1. 释放所有 Python 对象（由 YOLODetector.Dispose 负责）
                // 2. 强制垃圾回收
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                // 3. 启用 BinaryFormatter（.NET 5+ 必须）
                AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);

                // 4. 关闭 Python 引擎（内部自动处理 GIL 释放）
                AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
                PythonEngine.Shutdown();
                AppContext.SetSwitch("System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", false);
                _isInitialized = false;

                Debug.WriteLine("PythonEngine.Shutdown 成功");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PythonEngine.Shutdown 异常: {ex.Message}");
                // 如果 Shutdown 失败，强制标记为未初始化
                _isInitialized = false;
            }
        }
    }
}