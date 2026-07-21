using System;
using System.Net;

namespace PythonNetAddYOLODemo.Communication
{
    /// <summary>
    /// 通信统一接口（简化版）
    /// </summary>
    public interface ICommunication : IDisposable
    {
        /// <summary>本地或目标 IP 地址</summary>
        IPAddress IPAddress { get; set; }
        /// <summary>端口号</summary>
        int Port { get; set; }

        /// <summary>连接（服务端启动监听，客户端连接服务器）</summary>
        void Connect();

        /// <summary>断开连接</summary>
        void Disconnect();

        /// <summary>是否已连接（服务端表示监听中，客户端表示已连接）</summary>
        bool IsConnected { get; }

        /// <summary>发送数据（服务端广播给所有客户端，客户端发送给服务器）</summary>
        void Send(byte[] data);

        /// <summary>发送字符串（UTF-8 编码）</summary>
        void SendString(string message);

        /// <summary>接收到数据事件</summary>
        event EventHandler<byte[]> DataReceived;

        /// <summary>连接状态变化事件（true=已连接/监听中，false=已断开/停止）</summary>
        event EventHandler<bool> ConnectionStatusChanged;
    }
}