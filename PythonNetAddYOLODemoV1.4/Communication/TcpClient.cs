using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PythonNetAddYOLODemo.Communication
{
    /// <summary>
    /// TCP 客户端（基于 System.Net.Sockets）
    /// </summary>
    public class TcpClient : IClientCommunication
    {
        private System.Net.Sockets.TcpClient _client;
        private bool _isConnected = false;
        private CancellationTokenSource _cts;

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
                _client = new System.Net.Sockets.TcpClient();
                _client.Connect(IPAddress, Port);
                _isConnected = true;
                _cts = new CancellationTokenSource();

                // 启动接收循环
                Task.Run(() => ReceiveLoop(_cts.Token));

                ConnectionStatusChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"TCP 客户端连接失败: {ex.Message}");
            }
        }

        private async Task ReceiveLoop(CancellationToken token)
        {
            byte[] buffer = new byte[8192];
            try
            {
                var stream = _client.GetStream();
                while (!token.IsCancellationRequested)
                {
                    int n = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (n <= 0) break;

                    byte[] data = new byte[n];
                    Buffer.BlockCopy(buffer, 0, data, 0, n);
                    DataReceived?.Invoke(this, data);
                }
            }
            catch { }
            finally
            {
                _isConnected = false;
                ConnectionStatusChanged?.Invoke(this, false);
            }
        }

        public void Disconnect()
        {
            _cts?.Cancel();
            try { _client?.Close(); } catch { }
            _client = null;
            _isConnected = false;
            ConnectionStatusChanged?.Invoke(this, false);
        }

        public void Send(byte[] data)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接");
            _client.GetStream().Write(data, 0, data.Length);
        }

        public void SendString(string message) => Send(Encoding.UTF8.GetBytes(message));

        public void Dispose() => Disconnect();
    }
}