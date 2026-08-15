using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PythonNetAddYOLODemo.Communication
{
    /// <summary>
    /// TCP 服务端（基于 System.Net.Sockets）
    /// </summary>
    public class TcpServer : IServerCommunication
    {
        private TcpListener _listener;
        private bool _isRunning = false;
        private CancellationTokenSource _cts;

        // 已连接客户端列表（Key = 远程端点字符串）
        private ConcurrentDictionary<string, System.Net.Sockets.TcpClient> _clients
            = new ConcurrentDictionary<string, System.Net.Sockets.TcpClient>();

        public IPAddress IPAddress { get; set; }
        public int Port { get; set; }

        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<bool> ConnectionStatusChanged;

        /// <summary>
        /// 客户端状态变化事件（true=上线，false=下线，消息为客户端端点描述）
        /// </summary>
        public event EventHandler<(bool Connected, string RemoteEndPoint)> ClientStatusChanged;

        public bool IsRunning => _isRunning;

        public TcpServer(IPAddress ip, int port)
        {
            IPAddress = ip;
            Port = port;
        }

        public void ServerStart()
        {
            if (_isRunning) return;
            try
            {
                _listener = new TcpListener(IPAddress, Port);
                _listener.Start();
                _isRunning = true;
                _cts = new CancellationTokenSource();

                Task.Run(() => AcceptLoop(_cts.Token));

                ConnectionStatusChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"TCP 服务启动失败: {ex.Message}");
            }
        }

        /// <summary>接受客户端连接的循环</summary>
        private async Task AcceptLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    string key = client.Client.RemoteEndPoint?.ToString() ?? "未知";
                    _clients[key] = client;

                    // ★ 通知客户端上线
                    ClientStatusChanged?.Invoke(this, (true, key));

                    // 每个客户端独立启动接收循环
                    Task.Run(() => ReceiveLoop(client, key, token));
                }
                catch (ObjectDisposedException) { break; }
                catch (Exception) { }
            }
        }

        /// <summary>单个客户端的接收循环</summary>
        private async Task ReceiveLoop(System.Net.Sockets.TcpClient client, string key, CancellationToken token)
        {
            byte[] buffer = new byte[8192];
            try
            {
                var stream = client.GetStream();
                while (!token.IsCancellationRequested)
                {
                    int n = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (n <= 0) break; // 客户端正常关闭连接

                    byte[] data = new byte[n];
                    Buffer.BlockCopy(buffer, 0, data, 0, n);
                    DataReceived?.Invoke(this, data);
                }
            }
            catch (OperationCanceledException) { /* 服务端主动关闭 */ }
            catch (Exception) { /* 客户端异常断开 */ }
            finally
            {
                // ★ 清理并通知客户端下线
                _clients.TryRemove(key, out _);
                try { client.Close(); } catch { }

                // 只有当服务端还在运行时才通知（避免服务端关闭时误报）
                if (_isRunning)
                {
                    ClientStatusChanged?.Invoke(this, (false, key));
                }
            }
        }

        public void ServerClose()
        {
            if (!_isRunning) return;
            _isRunning = false;  // 先置 false，避免 ReceiveLoop 中误触发客户端下线事件
            _cts?.Cancel();

            try { _listener?.Stop(); } catch { }

            foreach (var c in _clients.Values)
            {
                try { c.Close(); } catch { }
            }
            _clients.Clear();

            ConnectionStatusChanged?.Invoke(this, false);
        }

        public void Send(byte[] data)
        {
            foreach (var c in _clients.Values)
            {
                try { c.GetStream().Write(data, 0, data.Length); } catch { }
            }
        }

        public void SendString(string message) => Send(Encoding.UTF8.GetBytes(message));

        public void Dispose() => ServerClose();
    }
}