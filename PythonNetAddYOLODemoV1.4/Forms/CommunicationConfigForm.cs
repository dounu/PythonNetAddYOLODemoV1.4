using System;
using System.Drawing;
using System.Windows.Forms;

namespace PythonNetAddYOLODemo
{
    public partial class CommunicationConfigForm : Form
    {
        private IProtocolPanel _currentPanel;

        // 选中按钮的颜色
        private readonly Color _activeColor = Color.DeepSkyBlue;
        private readonly Color _inactiveColor = SystemColors.Control;

        public event Func<byte[], byte[]> DetectionRequested;

        public CommunicationConfigForm()
        {
            InitializeComponent();

            // 绑定按钮事件（防止 Designer 漏绑）
            btnTCP.Click -= BtnTCP_Click;
            btnUDP.Click -= BtnUDP_Click;
            //btnFINS.Click -= BtnFINS_Click;
            btnTCP.Click += BtnTCP_Click;
            btnUDP.Click += BtnUDP_Click;
            //btnFINS.Click += BtnFINS_Click;

            // 默认显示 TCP
            SwitchPanel(new TcpConfigPanel());
        }

        private void SwitchPanel(IProtocolPanel panel)
        {
            if (panel == null) return;
            if (_currentPanel != null && _currentPanel.GetType() == panel.GetType())
                return;

            if (_currentPanel != null)
            {
                if (_currentPanel.HasRunningService)
                {
                    var result = MessageBox.Show(
                        $"当前 {_currentPanel.ProtocolName} 服务正在运行，是否停止并切换？",
                        "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes) return;
                    _currentPanel.StopAll();
                }
                _currentPanel.LogMessage -= AppendLog;
                _currentPanel.DetectionRequested -= OnPanelDetectionRequested;
            }

            panel2.SuspendLayout();
            panel2.Controls.Clear();

            _currentPanel = panel;
            if (panel is UserControl userControl)
            {
                // ★★★ 关键：先设置 AutoScaleMode = None，防止缩放导致尺寸异常
                userControl.AutoScaleMode = AutoScaleMode.None;
                userControl.Dock = DockStyle.Fill;
                userControl.Margin = new Padding(0);
                panel2.Controls.Add(userControl);
                userControl.BringToFront();
            }

            panel2.ResumeLayout(true);       // ★ 传 true 触发 PerformLayout
            panel2.PerformLayout();          // ★ 再强制一次

            _currentPanel.LogMessage += AppendLog;
            _currentPanel.DetectionRequested += OnPanelDetectionRequested;

            UpdateNavButtonColors();
            AppendLog($"[{DateTime.Now}] 已切换到 {_currentPanel.ProtocolName} 配置");
        }

        /// <summary>更新导航按钮颜色：选中高亮</summary>
        private void UpdateNavButtonColors()
        {
            btnTCP.BackColor = (_currentPanel is TcpConfigPanel) ? _activeColor : _inactiveColor;
            btnUDP.BackColor = (_currentPanel is UdpConfigPanel) ? _activeColor : _inactiveColor;
            //btnFINS.BackColor = (_currentPanel is FinsConfigPanel) ? _activeColor : _inactiveColor;
        }

        private byte[] OnPanelDetectionRequested(byte[] data)
        {
            return DetectionRequested?.Invoke(data);
        }

        private void BtnTCP_Click(object sender, EventArgs e) => SwitchPanel(new TcpConfigPanel());
        private void BtnUDP_Click(object sender, EventArgs e) => SwitchPanel(new UdpConfigPanel());
        //private void BtnFINS_Click(object sender, EventArgs e) => SwitchPanel(new FinsConfigPanel());

        private void AppendLog(string msg)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => txtLog.AppendText(msg + "\r\n")));
            else
                txtLog.AppendText(msg + "\r\n");
        }

        private void CommunicationConfigForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                return;
            }
            _currentPanel?.StopAll();
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _currentPanel?.StopAll();
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}