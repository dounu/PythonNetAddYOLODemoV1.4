using PythonNetAddYOLODemo.Communication;
using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PythonNetAddYOLODemo
{
    public partial class CommunicationConfigForm : Form
    {
        private ICommunication _service;
        private CommunicationMode _selectedMode;
        private bool _isRunning = false;

        /// <summary>
        /// 检测请求事件：接收原始字节数据，返回要回复的字节数据（可为 null）
        /// </summary>
        public event Func<byte[], byte[]> DetectionRequested;

        public CommunicationConfigForm()
        {
            InitializeComponent();
            cmbMode.SelectedIndex = 0;
            txtCommand.Text = "detect";
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isRunning) return;

                if (!IPAddress.TryParse(txtIP.Text.Trim(), out IPAddress ip))
                {
                    MessageBox.Show("请输入有效的 IP 地址");
                    return;
                }
                if (!int.TryParse(txtPort.Text, out int port) || port <= 0 || port > 65535)
                {
                    MessageBox.Show("请输入有效端口 (1-65535)");
                    return;
                }
                string command = txtCommand.Text.Trim();
                if (string.IsNullOrEmpty(command))
                {
                    MessageBox.Show("请输入触发指令");
                    return;
                }

                _selectedMode = cmbMode.SelectedIndex == 0 ? CommunicationMode.TcpServer : CommunicationMode.TcpClient;
                _service = CommunicationFactory.Create(_selectedMode, ip, port);

                // 订阅事件
                _service.DataReceived += OnDataReceived;
                _service.ConnectionStatusChanged += OnConnectionStatusChanged;

                await Task.Run(() => _service.Connect());
                _isRunning = true;
                AppendLog($"[{DateTime.Now}] {_service.GetType().Name} 启动成功");
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lblStatus.Text = "运行中";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动失败: {ex.Message}");
            }
        }

        private void OnConnectionStatusChanged(object sender, bool connected)
        {
            this.Invoke(new Action(() =>
            {
                btnStart.Enabled = !connected;
                btnStop.Enabled = connected;
                lblStatus.Text = connected ? "已连接" : "已断开";
            }));
        }

        private async void OnDataReceived(object sender, byte[] data)
        {
            string receivedText = Encoding.UTF8.GetString(data).Trim();
            this.Invoke(new Action(() => AppendLog($"[{DateTime.Now}] 收到: {receivedText}")));

            string command = txtCommand.Text.Trim();
            if (!receivedText.Equals(command, StringComparison.OrdinalIgnoreCase))
            {
                AppendLog("指令不匹配，忽略");
                return;
            }

            if (DetectionRequested != null)
            {
                try
                {
                    byte[] result = await Task.Run(() => DetectionRequested(data));
                    if (result != null && _service != null && _service.IsConnected)
                    {
                        _service.Send(result);
                        this.Invoke(new Action(() => AppendLog($"[{DateTime.Now}] 已回复检测结果: {Encoding.UTF8.GetString(result)}")));
                    }
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() => AppendLog($"[{DateTime.Now}] 检测异常: {ex.Message}")));
                }
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            DisposeService();
            //_service?.Disconnect();
            //_service?.Dispose();
            //_service = null;
            //_isRunning = false;
            //btnStart.Enabled = true;
            //btnStop.Enabled = false;
            //lblStatus.Text = "已停止";
            //AppendLog($"[{DateTime.Now}] 服务已停止");
        }

        private void AppendLog(string msg)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => txtLog.AppendText(msg + "\r\n")));
            else
                txtLog.AppendText(msg + "\r\n");
        }
        // 修改 FormClosing 事件，停止服务但不取消关闭
        private void CommunicationConfigForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 如果用户点击 X 关闭，改为隐藏窗口，保留服务
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                return;
            }
            base.OnFormClosing(e);
        }
        private void DisposeService()
        {
            _service?.Disconnect();
            _service?.Dispose();
            _service = null;
            _isRunning = false;
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            lblStatus.Text = "已停止";
            AppendLog($"[{DateTime.Now}] 服务已停止");
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            // 停止并释放通信服务
            if (_service != null)
            {
                try
                {
                    _service.Disconnect();
                    _service.Dispose();
                }
                catch { }
                _service = null;
            }
            _isRunning = false;
            base.Dispose(disposing);
        }
    }
}