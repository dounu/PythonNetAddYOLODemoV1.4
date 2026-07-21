using System.Drawing;
using System.Windows.Forms;

namespace PythonNetAddYOLODemo
{
    partial class YOLODetectorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            
            
            // ========== 创建 TableLayoutPanel ==========
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Size = new Size(1360, 726),
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(5),
                BackColor = Color.WhiteSmoke
            };
            // 设置列宽：左侧占 65%，右侧占 35%（也可用像素值，根据需求调整）
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel LeftLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(5),
                BackColor = Color.WhiteSmoke
            };

            // 设置行高：图片区域 70%，缩略图 14%，按钮 10%，状态栏 6%
            LeftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 66F));
            LeftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14F));
            LeftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            LeftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));

            mainLayout.Controls.Add(LeftLayout, 0, 0);
            
            // ========== 1. 图片区域（第0行，第0列） ==========
            Panel imagePanel = new Panel
            {
                BackColor = Color.LightGray,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 5)
            };
            LeftLayout.Controls.Add(imagePanel, 0, 0);

            // pictureBox 放入 imagePanel
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.LightGray
            };
            imagePanel.Controls.Add(pictureBox);

            // 上一张按钮（浮在图片上）
            btnPrev = new Button
            {
                Text = "◀",
                Location = new Point(10, (imagePanel.Height/2)-25),
                Size = new Size(50, 50),
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                BackColor = Color.FromArgb(180, 0, 0, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnPrev.Click += BtnPrev_Click;
            imagePanel.Controls.Add(btnPrev);
            btnPrev.BringToFront();

            // 下一张按钮
            btnNext = new Button
            {
                Text = "▶",
                Location = new Point(imagePanel.Width - 60, (imagePanel.Height / 2) - 25),
                Size = new Size(50, 50),
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                BackColor = Color.FromArgb(180, 0, 0, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnNext.Click += BtnNext_Click;
            imagePanel.Controls.Add(btnNext);
            btnNext.BringToFront();

            // 图片计数（右下角）
            lblImageCounter = new Label
            {
                Text = "0 / 0",
                AutoSize = false,
                Size = new Size(100, 25),
                Location = new Point(imagePanel.Width - 110, imagePanel.Height - 35),
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.Blue,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(120, 255, 255, 255)
            };
            imagePanel.Controls.Add(lblImageCounter);
            lblImageCounter.BringToFront();

            // ========== 2. 缩略图列表（第1行，第0列） ==========
            flowLayoutPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(3),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0,0,0,5)
            };
            LeftLayout.Controls.Add(flowLayoutPanel, 0, 1);

            // ========== 3. 按钮区域（第2行，第0列） ==========
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding  =new Padding(0,0,0,0),
                Margin = new Padding(0, 0, 0, 5),
                BackColor = Color.Orange,
            };
            LeftLayout.Controls.Add(buttonPanel, 0, 2);

            // 按钮（使用 FlowLayoutPanel 或手动布局）
            btnLoadImage = new Button
            {
                Text = "加载单张图片",
                Size = new Size(120, 40),
                BackColor = Color.LightBlue,
                Location = new Point(0, 10),
                Margin = new Padding(0),
            };
            btnLoadImage.Click += BtnLoadImage_Click;

            btnLoadFolder = new Button
            {
                Text = "加载文件夹",
                Size = new Size(120, 40),
                BackColor = Color.LightBlue,
                Location = new Point(130, 10),
                Margin = new Padding(0),
            };
            btnLoadFolder.Click += BtnLoadFolder_Click;

            btnDetect = new Button
            {
                Text = "开始检测",
                Size = new Size(120, 40),
                BackColor = Color.LightGreen,
                Enabled = false,
                Location = new Point(260, 10),
                Margin = new Padding(0),
            };
            btnDetect.Click += BtnDetect_Click;

            btnDetectAll = new Button
            {
                Text = "批量检测全部",
                Size = new Size(120, 40),
                BackColor = Color.Orange,
                Enabled = false,
                Location = new Point(390, 10),
                Margin = new Padding(0),
            };
            btnDetectAll.Click += BtnDetectAll_Click;

            // ★★★ 新增通信服务按钮 ★★★
            btnCommunication = new Button
            {
                Text = "通信服务",
                Size = new Size(120, 40),
                BackColor = Color.LightCyan,
                Location = new Point(520, 10)
            };
            btnCommunication.Click += BtnCommunication_Click;

            buttonPanel.Controls.AddRange(new Control[] {
                btnLoadImage, btnLoadFolder, btnDetect, btnDetectAll, btnCommunication
            });

            buttonPanel.Controls.AddRange(new Control[] { btnLoadImage, btnLoadFolder, btnDetect, btnDetectAll, btnCommunication });

            // ========== 4. 状态栏（第3行，第0列） ==========
            TableLayoutPanel statusLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0, 0, 0, 0),
                BackColor = Color.Orange
            };

            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
           
            lblStatus = new Label
            {
                Text = "就绪",
                AutoSize = false,
                Size = new Size(400, 25),
                Location = new Point(0, 0),
                Font = new Font("微软雅黑", 10),
                ForeColor = Color.Blue
            };
            lblTime = new Label
            {
                Text = "上次检测耗时: -- ms",
                AutoSize = false,
                Size = new Size(400, 25),
                Location = new Point(0, 30),
                Font = new Font("微软雅黑", 11, FontStyle.Bold),
                ForeColor = Color.Green
            };
            lblStats = new Label
            {
                Text = "统计信息: --",
                AutoSize = false,
                Size = new Size(400, 25),
                Location = new Point(0, 60),
                Font = new Font("Consolas", 9),
                ForeColor = Color.Gray
            };
            statusLayout.Controls.Add(lblStatus, 0, 0);
            statusLayout.Controls.Add(lblTime, 0, 1);
            statusLayout.Controls.Add(lblStats, 0, 2);

            LeftLayout.Controls.Add(statusLayout, 0, 3);

            // ========== 5. 右侧列：结果列表（第0行，第1列，跨3行） ==========
            TableLayoutPanel RightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 0, 0, 5),
                BackColor = Color.WhiteSmoke
            };
            // 设置行高：按钮区域 15%，状态栏 10%
            // 右侧布局（2 行）
            RightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65F)); // 结果列表
            RightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F)); // 配置面板

            mainLayout.Controls.Add(RightLayout, 1, 0);

            // 使用一个 Panel 容纳 listBoxResults 和 configGroup
            Panel RightLayoutrightTopPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5)
            };
            RightLayout.Controls.Add(RightLayoutrightTopPanel,0,0);
            

            // 结果列表
            listBoxResults = new ListBox
            {
                Dock = DockStyle.Fill,
                Location = new Point(0, 0),
                Size = new Size(RightLayoutrightTopPanel.Width, RightLayoutrightTopPanel.Height),
                Font = new Font("Consolas", 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            RightLayoutrightTopPanel.Controls.Add(listBoxResults);

            Panel rightBottomPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 5)
            };
            
            // 配置面板
            configGroup = new GroupBox
            {
                Text = "检测配置",
                Location = new Point(0, 400),
                Size = new Size(350, 200),
                Font = new Font("微软雅黑", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // 模型路径
            lblModelPath = new Label { Text = "模型路径:", Location = new Point(10, 28), Size = new Size(60, 25) };
            txtModelPath = new TextBox
            {
                Location = new Point(75, 25),
                Size = new Size(180, 23),
                Text = @"C:\Users\24558\PycharmProjects\YOLOv8DemoV1.0\YLR_detector\weights\best.pt"
            };
            btnBrowseModel = new Button { Text = "浏览", Location = new Point(260, 24), Size = new Size(65, 28) };
            btnBrowseModel.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "模型文件|*.pt", Title = "选择YOLO模型" })
                    if (ofd.ShowDialog() == DialogResult.OK)
                        txtModelPath.Text = ofd.FileName;
            };

            // 加载模型按钮
            btnLoadModel = new Button
            {
                Text = "加载模型",
                Location = new Point(260, 55),
                Size = new Size(65, 28),
                BackColor = Color.LightCyan
            };
            btnLoadModel.Click += BtnLoadModel_Click;

            // 置信度
            lblConf = new Label { Text = "置信度:", Location = new Point(10, 65), Size = new Size(60, 25) };
            nudConfidence = new NumericUpDown
            {
                Location = new Point(75, 62),
                Size = new Size(100, 23),
                DecimalPlaces = 2,
                Minimum = 0.01m,
                Maximum = 1.0m,
                Increment = 0.05m,
                Value = 0.1m
            };

            // IoU
            lblIou = new Label { Text = "IoU:", Location = new Point(10, 100), Size = new Size(60, 25) };
            nudIou = new NumericUpDown
            {
                Location = new Point(75, 97),
                Size = new Size(100, 23),
                DecimalPlaces = 2,
                Minimum = 0.1m,
                Maximum = 0.95m,
                Increment = 0.05m,
                Value = 0.7m
            };

            // 最大检测数
            lblMaxDet = new Label { Text = "最大检测数:", Location = new Point(10, 135), Size = new Size(70, 25) };
            nudMaxDet = new NumericUpDown
            {
                Location = new Point(85, 132),
                Size = new Size(90, 23),
                Minimum = 1,
                Maximum = 1000,
                Value = 300
            };

            // 应用配置按钮
            btnApplyConfig = new Button
            {
                Text = "应用配置",
                Location = new Point(220, 160),
                Size = new Size(100, 28),
                BackColor = Color.LightYellow
            };
            btnApplyConfig.Click += BtnApplyConfig_Click;

            configGroup.Controls.AddRange(new Control[] {
                lblModelPath, txtModelPath, btnBrowseModel, btnLoadModel,
                lblConf, nudConfidence,
                lblIou, nudIou,
                lblMaxDet, nudMaxDet,
                btnApplyConfig
            });
            RightLayout.Controls.Add(configGroup, 0, 1);

            // ========== 将 TableLayoutPanel 添加到窗体 ==========
            this.Controls.Add(mainLayout);

            // 文件对话框等初始化不变
            openFileDialog = new OpenFileDialog
            {
                Filter = "图像文件|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "选择要检测的图片"
            };
            folderBrowserDialog = new FolderBrowserDialog
            {
                Description = "选择包含图片的文件夹"
            };

            // 定时器
            autoPlayTimer = new Timer { Interval = 2000 };
            autoPlayTimer.Tick += AutoPlayTimer_Tick;

            statsTimer = new Timer { Interval = 1000 };
            statsTimer.Tick += (s, e) => UpdateStatsDisplay();
            statsTimer.Start();
            this.SuspendLayout();

            //this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            //this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 726);
            this.MinimumSize = new System.Drawing.Size(1080, 680);
            this.Name = "YOLO 缺陷检测系统 V1.3";
            this.Text = "YOLO 缺陷检测系统 V1.3 - 图片轮播";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Dock = DockStyle.Fill;

            this.ResumeLayout(false);
        }
        #endregion
        // ========== 控件声明 ==========
        private PictureBox pictureBox;
        private FlowLayoutPanel flowLayoutPanel;
        private ListBox listBoxResults;
        private Button btnLoadImage;
        private Button btnDetect;
        private Button btnDetectAll;
        private Button btnLoadFolder;
        private Button btnPrev;
        private Button btnNext;
        private Button btnAutoPlay;
        private NumericUpDown nudSpeed;
        private Label lblImageCounter;
        private Label lblStatus;
        private Label lblTime;
        private Label lblStats;
        private Label lblSpeed;
        private OpenFileDialog openFileDialog;
        private FolderBrowserDialog folderBrowserDialog;
        private GroupBox configGroup;
        private GroupBox carouselGroup;
        private Label lblModelPath;
        private TextBox txtModelPath;
        private Button btnBrowseModel;
        private Button btnLoadModel;
        private Label lblConf;
        private NumericUpDown nudConfidence;
        private Label lblIou;
        private NumericUpDown nudIou;
        private Label lblMaxDet;
        private NumericUpDown nudMaxDet;
        private Button btnApplyConfig;
        private Timer autoPlayTimer;
        private Timer statsTimer;
        private Button btnCommunication;
    }
}