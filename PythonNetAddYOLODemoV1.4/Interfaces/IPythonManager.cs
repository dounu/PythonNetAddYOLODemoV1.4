using System;

namespace PythonNetAddYOLODemo.Interfaces
{
    /// <summary>
    /// Python 环境管理器接口
    /// </summary>
    public interface IPythonManager : IDisposable
    {
        /// <summary>
        /// 初始化 Python 环境
        /// </summary>
        void Initialize();

        /// <summary>
        /// 是否已初始化
        /// </summary>
        bool IsInitialized { get; }

        /// <summary>
        /// 获取初始化错误信息
        /// </summary>
        string InitializationError { get; }

        /// <summary>
        /// 执行 Python 代码（无返回值）
        /// </summary>
        void Execute(Action action);

        /// <summary>
        /// 执行 Python 代码（带返回值）
        /// </summary>
        T Execute<T>(Func<T> action);

        /// <summary>
        /// 导入 Python 模块
        /// </summary>
        dynamic ImportModule(string moduleName);

        /// <summary>
        /// 获取 Python 版本信息
        /// </summary>
        string GetPythonVersion();
    }
}