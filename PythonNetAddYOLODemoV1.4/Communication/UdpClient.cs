using HslCommunication.Enthernet;
using System;
using System.Net;
using System.Text;

namespace PythonNetAddYOLODemo.Communication
{
    public class UdpClient// : ICommunication
    {
        //private NetUdpClient _udpClient;
        //private bool _isConnected = false;

        //public IPAddress IPAddress { get; set; }
        //public int Port { get; set; }

        //public event EventHandler<byte[]> DataReceived;
        //public event EventHandler<bool> ConnectionStatusChanged;

        //public bool IsConnected => _isConnected;

        //public UdpClient() { }

        //public UdpClient(IPAddress ip, int port)
        //{
        //    IPAddress = ip;
        //    Port = port;
        //}

        //public void Connect()
        //{
        //    if (_isConnected) return;
        //    if (IPAddress == null) throw new InvalidOperationException("IPAddress 未设置");
        //    try
        //    {
        //        _udpClient = new NetUdpClient(IPAddress.ToString(), Port);
        //        _isConnected = true;
        //        ConnectionStatusChanged?.Invoke(this, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"UDP 客户端连接失败: {ex.Message}");
        //    }
        //}

        //private void UdpClient_AcceptByte(IPEndPoint remoteEndPoint, byte[] data)
        //{
        //    DataReceived?.Invoke(this, data);
        //}

        //public void Disconnect()
        //{
        //    if (_udpClient != null)
        //    {
        //        //_udpClient.ConnectClose();
        //        _udpClient = null;
        //    }
        //    _isConnected = false;
        //    ConnectionStatusChanged?.Invoke(this, false);
        //}

        //public void Send(byte[] data)
        //{
        //    if (!_isConnected) throw new InvalidOperationException("未连接");
        //    _udpClient.SendMessage(data);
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