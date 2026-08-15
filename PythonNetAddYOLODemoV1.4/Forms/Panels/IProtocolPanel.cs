using System;

namespace PythonNetAddYOLODemo
{
    /// <summary>
    /// 协议配置面板统一接口
    /// </summary>
    public interface IProtocolPanel
    {
        /// <summary>日志输出事件</summary>
        event Action<string> LogMessage;

        /// <summary>检测请求事件（由主窗体执行检测）</summary>
        event Func<byte[], byte[]> DetectionRequested;

        /// <summary>当前是否有服务在运行</summary>
        bool HasRunningService { get; }

        /// <summary>停止所有服务</summary>
        void StopAll();

        /// <summary>协议名称</summary>
        string ProtocolName { get; }
    }
}