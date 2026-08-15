using System;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PythonNetAddYOLODemo.Communication
{
    /// <summary>
    /// UDP 客户端（基于 System.Net.Sockets）
    /// </summary>
    public class UdpClient : IClientCommunication
    {
        private System.Net.Sockets.UdpClient _udpClient;
        private IPEndPoint _remoteEP;
        private bool _isConnected = false;
        private CancellationTokenSource _cts;

        public IPAddress IPAddress { get; set; }
        public int Port { get; set; }

        /// <summary>本地监听端口（0 表示系统自动分配）</summary>
        public int LocalPort { get; set; } = 0;

        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<bool> ConnectionStatusChanged;

        public bool IsConnected => _isConnected;

        public UdpClient(IPAddress ip, int port)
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
                // 绑定本地端口（0 表示自动分配）
                //if (LocalPort > 0)
                //{
                    _udpClient = new System.Net.Sockets.UdpClient(
                        new IPEndPoint(IPAddress.Any, LocalPort));
                //}
                //else
                //{
                //    _udpClient = new System.Net.Sockets.UdpClient();
                //}

                _remoteEP = new IPEndPoint(IPAddress, Port);
                _isConnected = true;
                _cts = new CancellationTokenSource();

                Task.Run(() => ReceiveLoop(_cts.Token));

                // 发送握手包，让服务端知道客户端已上线
                try
                {
                    byte[] handshake = Encoding.UTF8.GetBytes("HELLO");
                    _udpClient.Send(handshake, handshake.Length, _remoteEP);
                }
                catch { /* 握手包发送失败不阻塞连接 */ }

                ConnectionStatusChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"UDP 客户端初始化失败: {ex.Message}");
            }
        }

        private async Task ReceiveLoop(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var result = await _udpClient.ReceiveAsync();

                    // 只有非空包才触发 DataReceived
                    if (result.Buffer != null && result.Buffer.Length > 0)
                    {
                        DataReceived?.Invoke(this, result.Buffer);
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception) { }
        }

        public void Disconnect()
        {
            _cts?.Cancel();
            try { _udpClient?.Close(); } catch { }
            _udpClient = null;
            _isConnected = false;
            ConnectionStatusChanged?.Invoke(this, false);
        }

        public void Send(byte[] data)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接");
            _udpClient.Send(data, data.Length, _remoteEP);
        }

        public void SendString(string message) => Send(Encoding.UTF8.GetBytes(message));

        public void Dispose() => Disconnect();
    }
}