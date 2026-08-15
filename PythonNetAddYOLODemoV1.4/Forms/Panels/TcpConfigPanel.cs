using PythonNetAddYOLODemo.Communication;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PythonNetAddYOLODemo
{
    public partial class TcpConfigPanel : UserControl, IProtocolPanel
    {
        private IServerCommunication _server;
        private IClientCommunication _client;
        private bool _isRunning = false;

        public event Action<string> LogMessage;
        public event Func<byte[], byte[]> DetectionRequested;

        public bool HasRunningService => _isRunning;
        public string ProtocolName => "TCP";

        public TcpConfigPanel()
        {
            InitializeComponent();
            InitControls();
        }

        private void InitControls()
        {
            // 服务端默认值
            txtServerIP.Text = "127.0.0.1";
            txtServerPort.Text = "8080";
            txtServerCommand.Text = "detect";

            // 客户端默认值
            txtClientIP.Text = "127.0.0.1";
            txtClientPort.Text = "502";
            txtClientCommand.Text = "detect";

            // 事件绑定
            btnServerStart.Click += BtnServerStart_Click;
            btnServerStop.Click += (s, e) => StopAll();
            btnClientStart.Click += BtnClientStart_Click;
            btnClientStop.Click += (s, e) => StopAll();
        }

        // ==================== 服务端 ====================
        private async void BtnServerStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isRunning) return;

                if (!IPAddress.TryParse(txtServerIP.Text.Trim(), out IPAddress ip))
                { MessageBox.Show("请输入有效的监听 IP"); return; }
                if (!int.TryParse(txtServerPort.Text, out int port) || port <= 0 || port > 65535)
                { MessageBox.Show("请输入有效端口 (1-65535)"); return; }
                if (string.IsNullOrEmpty(txtServerCommand.Text.Trim()))
                { MessageBox.Show("请输入触发指令"); return; }

                _server = CommunicationFactory.CreateServer(CommunicationMode.TcpServer, ip, port);
                _server.DataReceived += OnDataReceived;
                _server.ConnectionStatusChanged += OnConnectionStatusChanged;

                if (_server is TcpServer tcpServer)
                    tcpServer.ClientStatusChanged += OnTcpClientStatusChanged;

                await Task.Run(() => _server.ServerStart());

                _isRunning = true;
                btnServerStart.Enabled = false;
                btnServerStop.Enabled = true;
                lblServerStatus.Text = "服务运行中";
                lblServerStatus.ForeColor = System.Drawing.Color.Green;
                LogMessage?.Invoke($"[{DateTime.Now}] TCP 服务端启动成功，端口 {port}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动失败: {ex.Message}");
                StopAll();
            }
        }

        // ==================== 客户端 ====================
        private async void BtnClientStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isRunning) return;

                if (!IPAddress.TryParse(txtClientIP.Text.Trim(), out IPAddress ip))
                { MessageBox.Show("请输入有效的目标 IP"); return; }
                if (!int.TryParse(txtClientPort.Text, out int port) || port <= 0 || port > 65535)
                { MessageBox.Show("请输入有效端口 (1-65535)"); return; }
                if (string.IsNullOrEmpty(txtClientCommand.Text.Trim()))
                { MessageBox.Show("请输入触发指令"); return; }

                _client = CommunicationFactory.CreateClient(CommunicationMode.TcpClient, ip, port);
                _client.DataReceived += OnDataReceived;
                _client.ConnectionStatusChanged += OnConnectionStatusChanged;

                await Task.Run(() => _client.Connect());

                _isRunning = true;
                btnClientStart.Enabled = false;
                btnClientStop.Enabled = true;
                lblClientStatus.Text = "已连接";
                lblClientStatus.ForeColor = System.Drawing.Color.Green;
                LogMessage?.Invoke($"[{DateTime.Now}] TCP 客户端已连接 {ip}:{port}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败: {ex.Message}");
                StopAll();
            }
        }

        // ==================== 事件处理 ====================
        private void OnTcpClientStatusChanged(object sender, (bool Connected, string RemoteEndPoint) e)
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
                        lblClientStatus.Text = connected ? "已连接" : "已断开";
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

            // 根据当前 Tab 使用对应的触发指令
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

        // ==================== 停止 ====================
        public void StopAll()
        {
            if (_server != null)
            {
                if (_server is TcpServer tcpServer)
                    tcpServer.ClientStatusChanged -= OnTcpClientStatusChanged;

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

            LogMessage?.Invoke($"[{DateTime.Now}] TCP 服务已停止");
        }
    }
}