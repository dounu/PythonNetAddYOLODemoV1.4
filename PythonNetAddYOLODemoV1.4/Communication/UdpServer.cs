using HslCommunication;
using HslCommunication.Core.Net;
using HslCommunication.Enthernet;
using System;
using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace PythonNetAddYOLODemo.Communication
{
    public class UdpServer// : ICommunication
    {
        //private NetUdpServer _udpServer;
        //private bool _isRunning = false;
        //private ConcurrentDictionary<IPEndPoint, object> _clients = new ConcurrentDictionary<IPEndPoint, object>();

        //public IPAddress IPAddress { get; set; } = IPAddress.Any;
        //public int Port { get; set; } = 8000;

        //public event EventHandler<byte[]> DataReceived;
        //public event EventHandler<bool> ConnectionStatusChanged;

        //public bool IsConnected => _isRunning;


        //public UdpServer() { }

        //public UdpServer(IPAddress ip, int port)
        //{
        //    IPAddress = ip;
        //    Port = port;
        //}

        //public void Connect()
        //{
        //    if (_isRunning) return;
        //    try
        //    {
        //        _udpServer = new NetUdpServer();
        //        _udpServer.AcceptByte += UdpServer_AcceptByte;
        //        _udpServer.ServerStart(Port);
        //        _isRunning = true;
        //        ConnectionStatusChanged?.Invoke(this, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"UDP 服务启动失败: {ex.Message}");
        //    }
        //}

        //private void UdpServer_AcceptByte(AppSession session, NetHandle handle, byte[] arg3)
        //{
        //    throw new NotImplementedException();
        //}

        //private void UdpServer_AcceptByte(IPEndPoint remoteEndPoint, byte[] data)
        //{
        //    记录远端端点（用于广播）
        //    if (!_clients.ContainsKey(remoteEndPoint))
        //        _clients.TryAdd(remoteEndPoint, null);
        //    DataReceived?.Invoke(this, data);
        //}

        //public void Disconnect()
        //{
        //    if (_udpServer != null)
        //    {
        //        _udpServer.ServerClose();
        //        _udpServer = null;
        //    }
        //    _isRunning = false;
        //    _clients.Clear();
        //    ConnectionStatusChanged?.Invoke(this, false);
        //}

        //public void Send(byte[] data)
        //{
        //    if (!_isRunning) throw new InvalidOperationException("服务未启动");
        //    foreach (var ep in _clients.Keys)
        //    {
        //        try { _udpServer.SendMessage(ep, data); } catch { }
        //    }
        //}

        //public void SendString(string message)
        //{
        //    byte[] data = Encoding.UTF8.GetBytes(message);
        //    Send(data);
        //}

        //public void Dispose()
        //{
        //    Disconnect();
        //}
    }
}