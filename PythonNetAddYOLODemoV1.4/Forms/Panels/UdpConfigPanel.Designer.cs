
namespace PythonNetAddYOLODemo
{
    partial class UdpConfigPanel
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabServer = new System.Windows.Forms.TabPage();
            this.layoutServer = new System.Windows.Forms.TableLayoutPanel();
            this.lblServerIP = new System.Windows.Forms.Label();
            this.txtServerIP = new System.Windows.Forms.TextBox();
            this.lblServerPort = new System.Windows.Forms.Label();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.lblServerCommand = new System.Windows.Forms.Label();
            this.txtServerCommand = new System.Windows.Forms.TextBox();
            this.panelServerBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btnServerStart = new System.Windows.Forms.Button();
            this.btnServerStop = new System.Windows.Forms.Button();
            this.lblServerStatus = new System.Windows.Forms.Label();
            this.tabClient = new System.Windows.Forms.TabPage();
            this.layoutClient = new System.Windows.Forms.TableLayoutPanel();
            this.lblClientIP = new System.Windows.Forms.Label();
            this.txtClientIP = new System.Windows.Forms.TextBox();
            this.lblClientPort = new System.Windows.Forms.Label();
            this.txtClientPort = new System.Windows.Forms.TextBox();
            this.lblClientLocalPort = new System.Windows.Forms.Label();
            this.txtClientLocalPort = new System.Windows.Forms.TextBox();
            this.lblClientCommand = new System.Windows.Forms.Label();
            this.txtClientCommand = new System.Windows.Forms.TextBox();
            this.panelClientBtns = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClientStart = new System.Windows.Forms.Button();
            this.btnClientStop = new System.Windows.Forms.Button();
            this.lblClientStatus = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabServer.SuspendLayout();
            this.layoutServer.SuspendLayout();
            this.panelServerBtns.SuspendLayout();
            this.tabClient.SuspendLayout();
            this.layoutClient.SuspendLayout();
            this.panelClientBtns.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.lblTitle.Size = new System.Drawing.Size(840, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "【UDP 配置面板】";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabServer);
            this.tabControl.Controls.Add(this.tabClient);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(20, 60);
            this.tabControl.Margin = new System.Windows.Forms.Padding(6);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(840, 720);
            this.tabControl.TabIndex = 1;
            // 
            // tabServer
            // 
            this.tabServer.AutoScroll = true;
            this.tabServer.Controls.Add(this.layoutServer);
            this.tabServer.Location = new System.Drawing.Point(8, 39);
            this.tabServer.Margin = new System.Windows.Forms.Padding(6);
            this.tabServer.Name = "tabServer";
            this.tabServer.Padding = new System.Windows.Forms.Padding(6);
            this.tabServer.Size = new System.Drawing.Size(824, 673);
            this.tabServer.TabIndex = 0;
            this.tabServer.Text = "服务端";
            this.tabServer.UseVisualStyleBackColor = true;
            // 
            // layoutServer
            // 
            this.layoutServer.AutoSize = true;
            this.layoutServer.ColumnCount = 2;
            this.layoutServer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.layoutServer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutServer.Controls.Add(this.lblServerIP, 0, 0);
            this.layoutServer.Controls.Add(this.txtServerIP, 1, 0);
            this.layoutServer.Controls.Add(this.lblServerPort, 0, 1);
            this.layoutServer.Controls.Add(this.txtServerPort, 1, 1);
            this.layoutServer.Controls.Add(this.lblServerCommand, 0, 2);
            this.layoutServer.Controls.Add(this.txtServerCommand, 1, 2);
            this.layoutServer.Controls.Add(this.panelServerBtns, 1, 3);
            this.layoutServer.Controls.Add(this.lblServerStatus, 0, 3);
            this.layoutServer.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutServer.Location = new System.Drawing.Point(6, 6);
            this.layoutServer.Margin = new System.Windows.Forms.Padding(6);
            this.layoutServer.Name = "layoutServer";
            this.layoutServer.Padding = new System.Windows.Forms.Padding(20);
            this.layoutServer.RowCount = 4;
            this.layoutServer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutServer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutServer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutServer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.layoutServer.Size = new System.Drawing.Size(812, 636);
            this.layoutServer.TabIndex = 0;
            // 
            // lblServerIP
            // 
            this.lblServerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblServerIP.Location = new System.Drawing.Point(26, 20);
            this.lblServerIP.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblServerIP.Name = "lblServerIP";
            this.lblServerIP.Size = new System.Drawing.Size(208, 90);
            this.lblServerIP.TabIndex = 0;
            this.lblServerIP.Text = "监听 IP:";
            this.lblServerIP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtServerIP
            // 
            this.txtServerIP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtServerIP.Location = new System.Drawing.Point(246, 47);
            this.txtServerIP.Margin = new System.Windows.Forms.Padding(6);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(356, 35);
            this.txtServerIP.TabIndex = 1;
            // 
            // lblServerPort
            // 
            this.lblServerPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblServerPort.Location = new System.Drawing.Point(26, 110);
            this.lblServerPort.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblServerPort.Name = "lblServerPort";
            this.lblServerPort.Size = new System.Drawing.Size(208, 90);
            this.lblServerPort.TabIndex = 2;
            this.lblServerPort.Text = "监听端口:";
            this.lblServerPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtServerPort
            // 
            this.txtServerPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtServerPort.Location = new System.Drawing.Point(246, 137);
            this.txtServerPort.Margin = new System.Windows.Forms.Padding(6);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(356, 35);
            this.txtServerPort.TabIndex = 3;
            // 
            // lblServerCommand
            // 
            this.lblServerCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblServerCommand.Location = new System.Drawing.Point(26, 200);
            this.lblServerCommand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblServerCommand.Name = "lblServerCommand";
            this.lblServerCommand.Size = new System.Drawing.Size(208, 90);
            this.lblServerCommand.TabIndex = 4;
            this.lblServerCommand.Text = "触发指令:";
            this.lblServerCommand.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtServerCommand
            // 
            this.txtServerCommand.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtServerCommand.Location = new System.Drawing.Point(246, 227);
            this.txtServerCommand.Margin = new System.Windows.Forms.Padding(6);
            this.txtServerCommand.Name = "txtServerCommand";
            this.txtServerCommand.Size = new System.Drawing.Size(356, 35);
            this.txtServerCommand.TabIndex = 5;
            // 
            // panelServerBtns
            // 
            this.panelServerBtns.Controls.Add(this.btnServerStart);
            this.panelServerBtns.Controls.Add(this.btnServerStop);
            this.panelServerBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelServerBtns.Location = new System.Drawing.Point(246, 296);
            this.panelServerBtns.Margin = new System.Windows.Forms.Padding(6);
            this.panelServerBtns.Name = "panelServerBtns";
            this.panelServerBtns.Size = new System.Drawing.Size(540, 98);
            this.panelServerBtns.TabIndex = 6;
            // 
            // btnServerStart
            // 
            this.btnServerStart.Location = new System.Drawing.Point(6, 6);
            this.btnServerStart.Margin = new System.Windows.Forms.Padding(6);
            this.btnServerStart.Name = "btnServerStart";
            this.btnServerStart.Size = new System.Drawing.Size(200, 64);
            this.btnServerStart.TabIndex = 0;
            this.btnServerStart.Text = "启动服务";
            this.btnServerStart.UseVisualStyleBackColor = true;
            // 
            // btnServerStop
            // 
            this.btnServerStop.Enabled = false;
            this.btnServerStop.Location = new System.Drawing.Point(218, 6);
            this.btnServerStop.Margin = new System.Windows.Forms.Padding(6);
            this.btnServerStop.Name = "btnServerStop";
            this.btnServerStop.Size = new System.Drawing.Size(200, 64);
            this.btnServerStop.TabIndex = 1;
            this.btnServerStop.Text = "停止服务";
            this.btnServerStop.UseVisualStyleBackColor = true;
            // 
            // lblServerStatus
            // 
            this.lblServerStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblServerStatus.Location = new System.Drawing.Point(246, 400);
            this.lblServerStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblServerStatus.Name = "lblServerStatus";
            this.lblServerStatus.Size = new System.Drawing.Size(540, 216);
            this.lblServerStatus.TabIndex = 7;
            this.lblServerStatus.Text = "未启动";
            this.lblServerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabClient
            // 
            this.tabClient.AutoScroll = true;
            this.tabClient.Controls.Add(this.layoutClient);
            this.tabClient.Location = new System.Drawing.Point(8, 39);
            this.tabClient.Margin = new System.Windows.Forms.Padding(6);
            this.tabClient.Name = "tabClient";
            this.tabClient.Padding = new System.Windows.Forms.Padding(6);
            this.tabClient.Size = new System.Drawing.Size(824, 673);
            this.tabClient.TabIndex = 1;
            this.tabClient.Text = "客户端";
            this.tabClient.UseVisualStyleBackColor = true;
            // 
            // layoutClient
            // 
            this.layoutClient.AutoSize = true;
            this.layoutClient.ColumnCount = 2;
            this.layoutClient.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.layoutClient.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutClient.Controls.Add(this.lblClientIP, 0, 0);
            this.layoutClient.Controls.Add(this.txtClientIP, 1, 0);
            this.layoutClient.Controls.Add(this.lblClientPort, 0, 1);
            this.layoutClient.Controls.Add(this.txtClientPort, 1, 1);
            this.layoutClient.Controls.Add(this.lblClientLocalPort, 0, 2);
            this.layoutClient.Controls.Add(this.txtClientLocalPort, 1, 2);
            this.layoutClient.Controls.Add(this.lblClientCommand, 0, 3);
            this.layoutClient.Controls.Add(this.txtClientCommand, 1, 3);
            this.layoutClient.Controls.Add(this.panelClientBtns, 1, 4);
            this.layoutClient.Controls.Add(this.lblClientStatus, 0, 4);
            this.layoutClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutClient.Location = new System.Drawing.Point(6, 6);
            this.layoutClient.Margin = new System.Windows.Forms.Padding(6);
            this.layoutClient.Name = "layoutClient";
            this.layoutClient.Padding = new System.Windows.Forms.Padding(20);
            this.layoutClient.RowCount = 6;
            this.layoutClient.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutClient.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutClient.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutClient.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.layoutClient.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.layoutClient.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutClient.Size = new System.Drawing.Size(812, 512);
            this.layoutClient.TabIndex = 0;
            // 
            // lblClientIP
            // 
            this.lblClientIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientIP.Location = new System.Drawing.Point(26, 20);
            this.lblClientIP.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClientIP.Name = "lblClientIP";
            this.lblClientIP.Size = new System.Drawing.Size(208, 90);
            this.lblClientIP.TabIndex = 0;
            this.lblClientIP.Text = "目标 IP:";
            this.lblClientIP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtClientIP
            // 
            this.txtClientIP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtClientIP.Location = new System.Drawing.Point(246, 47);
            this.txtClientIP.Margin = new System.Windows.Forms.Padding(6);
            this.txtClientIP.Name = "txtClientIP";
            this.txtClientIP.Size = new System.Drawing.Size(124, 35);
            this.txtClientIP.TabIndex = 1;
            // 
            // lblClientPort
            // 
            this.lblClientPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientPort.Location = new System.Drawing.Point(26, 110);
            this.lblClientPort.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClientPort.Name = "lblClientPort";
            this.lblClientPort.Size = new System.Drawing.Size(208, 90);
            this.lblClientPort.TabIndex = 2;
            this.lblClientPort.Text = "目标端口:";
            this.lblClientPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtClientPort
            // 
            this.txtClientPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtClientPort.Location = new System.Drawing.Point(246, 137);
            this.txtClientPort.Margin = new System.Windows.Forms.Padding(6);
            this.txtClientPort.Name = "txtClientPort";
            this.txtClientPort.Size = new System.Drawing.Size(356, 35);
            this.txtClientPort.TabIndex = 3;
            // 
            // lblClientLocalPort
            // 
            this.lblClientLocalPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientLocalPort.Location = new System.Drawing.Point(26, 200);
            this.lblClientLocalPort.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClientLocalPort.Name = "lblClientLocalPort";
            this.lblClientLocalPort.Size = new System.Drawing.Size(208, 90);
            this.lblClientLocalPort.TabIndex = 4;
            this.lblClientLocalPort.Text = "本地端口:";
            this.lblClientLocalPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtClientLocalPort
            // 
            this.txtClientLocalPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtClientLocalPort.Location = new System.Drawing.Point(246, 227);
            this.txtClientLocalPort.Margin = new System.Windows.Forms.Padding(6);
            this.txtClientLocalPort.Name = "txtClientLocalPort";
            this.txtClientLocalPort.Size = new System.Drawing.Size(356, 35);
            this.txtClientLocalPort.TabIndex = 5;
            // 
            // lblClientCommand
            // 
            this.lblClientCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientCommand.Location = new System.Drawing.Point(26, 290);
            this.lblClientCommand.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClientCommand.Name = "lblClientCommand";
            this.lblClientCommand.Size = new System.Drawing.Size(208, 90);
            this.lblClientCommand.TabIndex = 6;
            this.lblClientCommand.Text = "触发指令:";
            this.lblClientCommand.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtClientCommand
            // 
            this.txtClientCommand.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtClientCommand.Location = new System.Drawing.Point(246, 317);
            this.txtClientCommand.Margin = new System.Windows.Forms.Padding(6);
            this.txtClientCommand.Name = "txtClientCommand";
            this.txtClientCommand.Size = new System.Drawing.Size(356, 35);
            this.txtClientCommand.TabIndex = 7;
            // 
            // panelClientBtns
            // 
            this.panelClientBtns.Controls.Add(this.btnClientStart);
            this.panelClientBtns.Controls.Add(this.btnClientStop);
            this.panelClientBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelClientBtns.Location = new System.Drawing.Point(246, 386);
            this.panelClientBtns.Margin = new System.Windows.Forms.Padding(6);
            this.panelClientBtns.Name = "panelClientBtns";
            this.panelClientBtns.Size = new System.Drawing.Size(540, 98);
            this.panelClientBtns.TabIndex = 8;
            // 
            // btnClientStart
            // 
            this.btnClientStart.Location = new System.Drawing.Point(6, 6);
            this.btnClientStart.Margin = new System.Windows.Forms.Padding(6);
            this.btnClientStart.Name = "btnClientStart";
            this.btnClientStart.Size = new System.Drawing.Size(200, 64);
            this.btnClientStart.TabIndex = 0;
            this.btnClientStart.Text = "连接";
            this.btnClientStart.UseVisualStyleBackColor = true;
            // 
            // btnClientStop
            // 
            this.btnClientStop.Enabled = false;
            this.btnClientStop.Location = new System.Drawing.Point(218, 6);
            this.btnClientStop.Margin = new System.Windows.Forms.Padding(6);
            this.btnClientStop.Name = "btnClientStop";
            this.btnClientStop.Size = new System.Drawing.Size(200, 64);
            this.btnClientStop.TabIndex = 1;
            this.btnClientStop.Text = "断开";
            this.btnClientStop.UseVisualStyleBackColor = true;
            // 
            // lblClientStatus
            // 
            this.lblClientStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientStatus.Location = new System.Drawing.Point(246, 490);
            this.lblClientStatus.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClientStatus.Name = "lblClientStatus";
            this.lblClientStatus.Size = new System.Drawing.Size(540, 221);
            this.lblClientStatus.TabIndex = 9;
            this.lblClientStatus.Text = "未连接";
            this.lblClientStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UdpConfigPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "UdpConfigPanel";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Size = new System.Drawing.Size(880, 800);
            this.tabControl.ResumeLayout(false);
            this.tabServer.ResumeLayout(false);
            this.tabServer.PerformLayout();
            this.layoutServer.ResumeLayout(false);
            this.layoutServer.PerformLayout();
            this.panelServerBtns.ResumeLayout(false);
            this.tabClient.ResumeLayout(false);
            this.tabClient.PerformLayout();
            this.layoutClient.ResumeLayout(false);
            this.layoutClient.PerformLayout();
            this.panelClientBtns.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabServer;
        private System.Windows.Forms.TableLayoutPanel layoutServer;
        private System.Windows.Forms.Label lblServerIP;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.Label lblServerPort;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.Label lblServerCommand;
        private System.Windows.Forms.TextBox txtServerCommand;
        private System.Windows.Forms.FlowLayoutPanel panelServerBtns;
        private System.Windows.Forms.Button btnServerStart;
        private System.Windows.Forms.Button btnServerStop;
        private System.Windows.Forms.Label lblServerStatus;
        private System.Windows.Forms.TabPage tabClient;
        private System.Windows.Forms.TableLayoutPanel layoutClient;
        private System.Windows.Forms.Label lblClientIP;
        private System.Windows.Forms.TextBox txtClientIP;
        private System.Windows.Forms.Label lblClientPort;
        private System.Windows.Forms.TextBox txtClientPort;
        private System.Windows.Forms.Label lblClientLocalPort;
        private System.Windows.Forms.TextBox txtClientLocalPort;
        private System.Windows.Forms.Label lblClientCommand;
        private System.Windows.Forms.TextBox txtClientCommand;
        private System.Windows.Forms.FlowLayoutPanel panelClientBtns;
        private System.Windows.Forms.Button btnClientStart;
        private System.Windows.Forms.Button btnClientStop;
        private System.Windows.Forms.Label lblClientStatus;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
