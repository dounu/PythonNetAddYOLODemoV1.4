using PythonNetAddYOLODemo.Communication;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PythonNetAddYOLODemo
{
    public partial class UdpConfigPanel : UserControl, IProtocolPanel
    {
        private IServerCommunication _server;
        private IClientCommunication _client;
        private bool _isRunning = false;

        public event Action<string> LogMessage;
        public event Func<byte[], byte[]> DetectionRequested;

        public bool HasRunningService => _isRunning;
        public string ProtocolName => "UDP";

        public UdpConfigPanel()
        {
            InitializeComponent();
            InitControls();
        }

        private void InitControls()
        {
            txtServerIP.Text = "127.0.0.1";
            txtServerPort.Text = "502";
            txtServerCommand.Text = "detect";

            txtClientIP.Text = "127.0.0.1";
            txtClientPort.Text = "502";
            txtClientLocalPort.Text = "0";
            txtClientCommand.Text = "detect";

            btnServerStart.Click += BtnServerStart_Click;
            btnServerStop.Click += (s, e) => StopAll();
            btnClientStart.Click += BtnClientStart_Click;
            btnClientStop.Click += (s, e) => StopAll();
        }

        private async void BtnServerStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isRunning) return;

                if (!IPAddress.TryParse(txtServerIP.Text.Trim(), out IPAddress ip))
                { MessageBox.Show("请输入有效的监听 IP"); return; }
                if (!int.TryParse(txtServerPort.Text, out int port) || port <= 0 || port > 65535)
                { MessageBox.Show("请输入有效端口 (1-65535)"); return; }

                _server = CommunicationFactory.CreateServer(CommunicationMode.UdpServer, ip, port);
                _server.DataReceived += OnDataReceived;
                _server.ConnectionStatusChanged += OnConnectionStatusChanged;

                // ★ 订阅客户端上线事件（仅 UDP 服务端才有）
                if (_server is UdpServer udpServer)
                    udpServer.ClientStatusChanged += OnUdpClientStatusChanged;

                await Task.Run(() => _server.ServerStart());

                _isRunning = true;
                btnServerStart.Enabled = false;
                btnServerStop.Enabled = true;
                lblServerStatus.Text = "服务运行中";
                lblServerStatus.ForeColor = System.Drawing.Color.Green;
                LogMessage?.Invoke($"[{DateTime.Now}] UDP 服务端启动成功，端口 {port}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动失败: {ex.Message}");
                StopAll();
            }
        }

        private async void BtnClientStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isRunning) return;

                if (!IPAddress.TryParse(txtClientIP.Text.Trim(), out IPAddress ip))
                { MessageBox.Show("请输入有效的目标 IP"); return; }
                if (!int.TryParse(txtClientPort.Text, out int port) || port <= 0 || port > 65535)
                { MessageBox.Show("请输入有效端口 (1-65535)"); return; }

                var udpClient = new UdpClient(ip, port);
                if (int.TryParse(txtClientLocalPort.Text, out int localPort) && localPort > 0)
                    udpClient.LocalPort = localPort;

                _client = udpClient;
                _client.DataReceived += OnDataReceived;
                _client.ConnectionStatusChanged += OnConnectionStatusChanged;

                await Task.Run(() => _client.Connect());

                _isRunning = true;
                btnClientStart.Enabled = false;
                btnClientStop.Enabled = true;
                lblClientStatus.Text = "已就绪";
                lblClientStatus.ForeColor = System.Drawing.Color.Green;
                LogMessage?.Invoke($"[{DateTime.Now}] UDP 客户端已就绪，目标 {ip}:{port}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败: {ex.Message}");
                StopAll();
            }
        }
        /// <summary>UDP 客户端首次通信（视为"上线"）</summary>
        private void OnUdpClientStatusChanged(object sender, (bool Connected, string RemoteEndPoint) e)
        {
            if (e.Connected)
                LogMessage?.Invoke($"[{DateTime.Now}] 客户端上线: {e.RemoteEndPoint}");
            else
                LogMessage?.Invoke($"[{DateTime.Now}] 客户端下线: {e.RemoteEndPoint}");
        }
        private void OnConnectionStatusChanged(object sender, bool connected)
        {
            if (this.IsHandleCreated && this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    if (tabControl.SelectedTab == tabServer)
                    {
                        lblServerStatus.Text = connected ? "服务运行中" : "已停止";
                        lblServerStatus.ForeColor = connected ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    }
                    else
                    {
                        lblClientStatus.Text = connected ? "已就绪" : "已停止";
                        lblClientStatus.ForeColor = connected ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                    }
                }));
            }
        }
        /// <summary>获取当前 Tab 对应的触发指令（线程安全）</summary>
        private string GetCurrentCommand()
        {
            if (this.InvokeRequired)
            {
                // 切回 UI 线程执行
                return (string)this.Invoke(new Func<string>(GetCurrentCommand));
            }

            // 已经在 UI 线程，直接读控件
            return tabControl.SelectedTab == tabServer
                ? txtServerCommand.Text.Trim()
                : txtClientCommand.Text.Trim();
        }

        private async void OnDataReceived(object sender, byte[] data)
        {
            string receivedText = Encoding.UTF8.GetString(data).Trim();
            LogMessage?.Invoke($"[{DateTime.Now}] 收到: {receivedText}");

            string command = GetCurrentCommand();

            if (!receivedText.Equals(command, StringComparison.OrdinalIgnoreCase))
            {
                LogMessage?.Invoke("指令不匹配，忽略");
                return;
            }

            if (DetectionRequested != null)
            {
                try
                {
                    byte[] result = await Task.Run(() => DetectionRequested(data));
                    if (result != null)
                    {
                        if (_server != null && _server.IsRunning) _server.Send(result);
                        else if (_client != null && _client.IsConnected) _client.Send(result);

                        LogMessage?.Invoke($"[{DateTime.Now}] 已回复检测结果: {Encoding.UTF8.GetString(result)}");
                    }
                }
                catch (Exception ex)
                {
                    LogMessage?.Invoke($"[{DateTime.Now}] 检测异常: {ex.Message}");
                }
            }
        }

        public void StopAll()
        {
            if (_server != null)
            {
                if (_server is UdpServer udpServer)
                    udpServer.ClientStatusChanged -= OnUdpClientStatusChanged;

                try { _server.ServerClose(); } catch { }
                try { _server.Dispose(); } catch { }
                _server = null;
            }
            if (_client != null)
            {
                try { _client.Disconnect(); } catch { }
                try { _client.Dispose(); } catch { }
                _client = null;
            }
            _isRunning = false;

            if (btnServerStart != null) btnServerStart.Enabled = true;
            if (btnServerStop != null) btnServerStop.Enabled = false;
            if (btnClientStart != null) btnClientStart.Enabled = true;
            if (btnClientStop != null) btnClientStop.Enabled = false;
            if (lblServerStatus != null) lblServerStatus.Text = "未启动";
            if (lblClientStatus != null) lblClientStatus.Text = "未连接";

            LogMessage?.Invoke($"[{DateTime.Now}] UDP 服务已停止");
        }
    }
}