using HslCommunication.Core.Net;
using HslCommunication.Enthernet;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace PythonNetAddYOLODemo.Communication
{
    public class TcpServer : ICommunication
    {
        private CommunicationServer _server;
        private bool _isRunning = false;
        private List<PipeSession> _sessions = new List<PipeSession>(); // 在线会话列表

        public IPAddress IPAddress { get; set; }
        public int Port { get; set; }

        public event EventHandler<byte[]> DataReceived;
        public event EventHandler<bool> ConnectionStatusChanged;

        public bool IsConnected => _isRunning;

        public TcpServer(IPAddress ip, int port)
        {
            IPAddress = ip;
            Port = port;
            _server = new CommunicationServer();
            _server.OnClientOnline += Server_OnClientOnline;
            _server.OnClientOffline += Server_OnClientOffline;
            _server.OnPipeMessageReceived += Server_OnPipeMessageReceived;
        }

        /// <summary>
        /// 客户端上线
        /// </summary>
        /// <param name="server"></param>
        /// <param name="session"></param>
        private void Server_OnClientOnline(object server, PipeSession session)
        {
            lock (_sessions) { _sessions.Add(session); }
        }
        /// <summary>
        /// 客户端下线
        /// </summary>
        /// <param name="server"></param>
        /// <param name="session"></param>
        private void Server_OnClientOffline(object server, PipeSession session)
        {
            lock (_sessions) { _sessions.Remove(session); }
        }
        /// <summary>
        ///     
        /// </summary>
        /// <param name="session"></param>
        /// <param name="buffer"></param>
        private void Server_OnPipeMessageReceived(PipeSession session, byte[] buffer)
        {
            DataReceived?.Invoke(this, buffer);
        }

        public void Connect()
        {
            try
            {
                _server.ServerStart(Port);
                _isRunning = true;
                ConnectionStatusChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"TCP 服务启动失败: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            _server.ServerClose();
            _isRunning = false;
            lock (_sessions) { _sessions.Clear(); }
            ConnectionStatusChanged?.Invoke(this, false);
        }

        // 广播给所有客户端
        public void Send(byte[] data)
        {
            lock (_sessions)
            {
                foreach (var session in _sessions)
                {
                    try { session.Communication.Send(data); } catch { }
                }
            }
        }

        public void SendString(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            Send(data);
        }

        public void Dispose() => Disconnect();
    }
}