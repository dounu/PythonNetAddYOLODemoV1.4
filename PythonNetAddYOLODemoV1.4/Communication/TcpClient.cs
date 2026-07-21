using HslCommunication.Enthernet;
using System;
using System.Net;
using System.Text;

namespace PythonNetAddYOLODemo.Communication
{
    public class TcpClient : ICommunication
    {
        private NetPlainSocket _socket;
        private bool _isConnected = false;

        public IPAddress IPAddress { get; set; }
        public int Port { get; set; }

        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<bool> ConnectionStatusChanged;

        public bool IsConnected => _isConnected;

        public TcpClient() { }

        public TcpClient(IPAddress ip, int port)
        {
            IPAddress = ip;
            Port = port;
        }

        public void Connect()
        {
            if (_isConnected) return;
            if (IPAddress == null) throw new InvalidOperationException("IPAddress 未设置");
            try
            {
                _socket = new NetPlainSocket(IPAddress.ToString(), Port);
                _socket.ReceivedData += Socket_ReceivedData;
                var result = _socket.ConnectServer();
                if (result.IsSuccess)
                {
                    _isConnected = true;
                    ConnectionStatusChanged?.Invoke(this, true);
                }
                else
                {
                    throw new Exception(result.Message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"TCP 客户端连接失败: {ex.Message}");
            }
        }

        private void Socket_ReceivedData(byte[] data)
        {
            DataReceived?.Invoke(this, data);
        }

        public void Disconnect()
        {
            if (_socket != null)
            {
                _socket.ConnectClose();
                _socket.ReceivedData -= Socket_ReceivedData;
                _socket = null;
            }
            _isConnected = false;
            ConnectionStatusChanged?.Invoke(this, false);
        }

        public void Send(byte[] data)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接");
            var result = _socket.SendData(data);
            if (!result.IsSuccess)
                throw new Exception($"发送失败: {result.Message}");
        }

        public void SendString(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            Send(data);
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}