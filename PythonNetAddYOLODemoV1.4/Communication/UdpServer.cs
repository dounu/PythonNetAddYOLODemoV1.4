using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PythonNetAddYOLODemo.Communication
{
    public class UdpServer : IServerCommunication
    {
        private System.Net.Sockets.UdpClient _udpServer;
        private bool _isRunning = false;
        private CancellationTokenSource _cts;

        // 记录曾与服务器通信的客户端端点，用于广播
        private ConcurrentDictionary<string, IPEndPoint> _clients
            = new ConcurrentDictionary<string, IPEndPoint>();

        public IPAddress IPAddress { get; set; }
        public int Port { get; set; }

        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<bool> ConnectionStatusChanged;

        /// <summary>
        /// 客户端状态变化事件（true=首次发现该端点，false=暂不触发）
        /// </summary>
        public event EventHandler<(bool Connected, string RemoteEndPoint)> ClientStatusChanged;

        public bool IsRunning => _isRunning;

        public UdpServer(IPAddress ip, int port)
        {
            IPAddress = ip;
            Port = port;
        }

        public void ServerStart()
        {
            if (_isRunning) return;
            try
            {
                _udpServer = new System.Net.Sockets.UdpClient(new IPEndPoint(IPAddress, Port));
                _isRunning = true;
                _cts = new CancellationTokenSource();

                Task.Run(() => ReceiveLoop(_cts.Token));

                ConnectionStatusChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"UDP 服务启动失败: {ex.Message}");
            }
        }

        private async Task ReceiveLoop(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var result = await _udpServer.ReceiveAsync();
                    string key = result.RemoteEndPoint.ToString();

                    // 新端点：任何包（含空包）都触发上线
                    if (!_clients.ContainsKey(key))
                    {
                        _clients[key] = result.RemoteEndPoint;
                        ClientStatusChanged?.Invoke(this, (true, key));
                    }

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

        public void ServerClose()
        {
            if (!_isRunning) return;
            _cts?.Cancel();
            try { _udpServer?.Close(); } catch { }
            _udpServer = null;
            _clients.Clear();
            _isRunning = false;
            ConnectionStatusChanged?.Invoke(this, false);
        }

        public void Send(byte[] data)
        {
            foreach (var ep in _clients.Values)
            {
                try { _udpServer.Send(data, data.Length, ep); } catch { }
            }
        }

        public void SendString(string message) => Send(Encoding.UTF8.GetBytes(message));

        public void Dispose() => ServerClose();
    }
}