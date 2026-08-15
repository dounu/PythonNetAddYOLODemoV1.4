using System;
using System.Net;

namespace PythonNetAddYOLODemo.Communication
{
    /// <summary>
    /// 通信基础接口（所有通信类共有的功能）
    /// </summary>
    public interface ICommunication : IDisposable
    {
        /// <summary>本地或目标 IP 地址</summary>
        IPAddress IPAddress { get; set; }

        /// <summary>端口号</summary>
        int Port { get; set; }

        /// <summary>发送数据</summary>
        void Send(byte[] data);

        /// <summary>发送字符串（UTF-8 编码）</summary>
        void SendString(string message);

        /// <summary>接收到数据事件</summary>
        event EventHandler<byte[]> DataReceived;

        /// <summary>连接状态变化事件（true=开启/连接，false=关闭/断开）</summary>
        event EventHandler<bool> ConnectionStatusChanged;
    }

    /// <summary>
    /// 服务端通信接口
    /// </summary>
    public interface IServerCommunication : ICommunication
    {
        /// <summary>启动服务器（开始监听）</summary>
        void ServerStart();

        /// <summary>服务器是否正在运行</summary>
        bool IsRunning { get; }

        /// <summary>关闭服务器</summary>
        void ServerClose();
    }

    /// <summary>
    /// 客户端通信接口
    /// </summary>
    public interface IClientCommunication : ICommunication
    {
        /// <summary>连接服务器</summary>
        void Connect();

        /// <summary>是否已连接</summary>
        bool IsConnected { get; }

        /// <summary>断开连接</summary>
        void Disconnect();
    }
}