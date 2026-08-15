using PythonNetAddYOLODemo.Interfaces;
using PythonNetAddYOLODemo.Models;
using PythonNetAddYOLODemo.Python;
using PythonNetAddYOLODemo.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PythonNetAddYOLODemo
{
    public partial class YOLODetectorForm : Form
    {
        // 图片列表相关
        private List<string> _imagePaths = new List<string>();
        private int _currentImageIndex = -1;
        private bool _isAutoPlaying = false;
        private bool _isBatchDetecting = false;

        // 检测结果缓存（用于批量检测）
        private Dictionary<string, DetectionResult> _resultCache = new Dictionary<string, DetectionResult>();

        // 服务接口
        private readonly IYOLODetector _detector;
        private readonly IImageProcessor _imageProcessor;
        private readonly IPerformanceMonitor _performanceMonitor;

        // 当前显示的图片和结果
        private Bitmap _currentImage;
        private DetectionResult _currentResult;

        private CommunicationConfigForm _commForm;

        public YOLODetectorForm()
        {
            InitializeComponent();

            // 依赖注入
            _detector = new YOLODetector();
            _imageProcessor = new ImageProcessor();
            _performanceMonitor = new PerformanceMonitor();

            // 初始化检测器
            InitializeDetector();

            // 绑定滚轮事件
            pictureBox.MouseWheel += PictureBox_MouseWheel;
        }

        // ========== 初始化 ==========
        private async void InitializeDetector()
        {
            try
            {
                UpdateStatus("正在初始化 YOLO 检测器...");
                await Task.Run(() => _detector.Initialize());
                //_detector.Initialize();
                UpdateStatus($"检测器初始化成功");
                btnLoadImage.Enabled = true;
                btnLoadFolder.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化检测器失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("检测器初始化失败");
            }
        }

        // ========== 图片加载 ==========
        private void BtnLoadImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadSingleImage(openFileDialog.FileName);
            }
        }

        private void BtnLoadFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                LoadImagesFromFolder(folderBrowserDialog.SelectedPath);
            }
        }

        private void LoadSingleImage(string imagePath)
        {
            _imagePaths.Clear();
            _imagePaths.Add(imagePath);
            _currentImageIndex = 0;
            _resultCache.Clear();
            BuildThumbnailList();
            DisplayImageAtIndex(0);
            btnDetect.Enabled = true;
            btnDetectAll.Enabled = true;
            UpdateStatus($"已加载单张图片: {Path.GetFileName(imagePath)}");
        }

        private void LoadImagesFromFolder(string folderPath)
        {
            // 定义支持的图片扩展名（已全部转为小写，便于比较）
            var extensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tiff" };

            // 获取指定文件夹下的所有文件路径（不递归子目录）
            // 然后过滤出扩展名在支持列表中的文件，最后转为 List<string>
            _imagePaths = Directory.GetFiles(folderPath, "*.*")           // 获取所有文件
                .Where(f => extensions.Contains(                         // 条件筛选
                    Path.GetExtension(f).ToLower()                       // 取扩展名并转小写   Path.GetExtension(f)：获取文件扩展名，例如 "image.jpg" → ".jpg"。
                ))                                                       //                    ToLower()：转小写，确保比较时忽略大小写（例如 .JPG 和 .jpg 都能匹配）。
                .ToList();                                               // 转换为列表

            if (_imagePaths.Count == 0)
            {
                MessageBox.Show("该文件夹中没有支持的图片文件", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentImageIndex = 0;
            _resultCache.Clear();
            BuildThumbnailList();
            DisplayImageAtIndex(0);
            btnDetect.Enabled = true;
            btnDetectAll.Enabled = true;
            UpdateStatus($"已加载 {_imagePaths.Count} 张图片");
        }

        /// <summary>
        /// 更新缩略图
        /// </summary>
        private void BuildThumbnailList()
        {
            flowLayoutPanel.Controls.Clear();

            for (int i = 0; i < _imagePaths.Count; i++)
            {
                int index = i;
                var pic = new PictureBox
                {
                    Image = Image.FromFile(_imagePaths[i]),
                    Size = new Size(80, 80),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(3, 3, 3, 3),
                    Margin = new Padding(3, 0, 3, 0),
                    Tag = index,
                    Cursor = Cursors.Hand
                };
                pic.Click += (s, e) =>
                {
                    // ?.	空条件运算符。如果左侧为 null，则整个表达式直接返回 null
                    // 尝试将事件发送者（s）转换为 PictureBox，并获取其 Tag 属性的字符串表示，
                    // 然后尝试将其解析为整数。如果转换和解析都成功，则将结果存入 idx 变量。
                    // 若任一环节失败（如 s 不是 PictureBox、Tag 为 null 或不是有效数字），则条件为 false。
                    if (int.TryParse((s as PictureBox)?.Tag?.ToString(), out int idx))
                    {
                        // 如果解析成功，idx 即为该缩略图对应的图片索引
                        // 例如：跳转到该索引的图片
                        _currentImageIndex = idx;
                        DisplayImageAtIndex(idx);
                    }
                };
                flowLayoutPanel.Controls.Add(pic);
            }

            UpdateThumbnailHighlight();
        }
        /// <summary>
        /// 更新缩略图高亮
        /// </summary>
        private void UpdateThumbnailHighlight()
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                var pic = flowLayoutPanel.Controls[i] as PictureBox;
                if (pic != null)
                {
                    pic.BackColor = (i == _currentImageIndex)
                        ? Color.Orange
                        : Color.White;
                }
            }
        }

        // 

        /// <summary>
        /// 图片显示
        /// </summary>
        /// <param name="index">索引</param>
        private void DisplayImageAtIndex(int index)
        {
            if (_imagePaths.Count == 0 || index < 0 || index >= _imagePaths.Count)
                return;

            _currentImageIndex = index;
            string imagePath = _imagePaths[index];

            // 释放旧图片
            if (_currentImage != null)
            {
                _currentImage.Dispose();
                _currentImage = null;
            }

            // 加载新图片
            _currentImage = new Bitmap(imagePath);
            pictureBox.Image = _currentImage;

            // 更新计数
            lblImageCounter.Text = $"{index + 1} / {_imagePaths.Count}";

            // 更新缩略图高亮
            UpdateThumbnailHighlight();

            // 检查是否有缓存结果
            if (_resultCache.TryGetValue(imagePath, out DetectionResult cachedResult))
            {
                _currentResult = cachedResult;
            }
            else
            {
                _currentResult = null;
            }

            UpdateStatus($"显示: {Path.GetFileName(imagePath)} ({index + 1}/{_imagePaths.Count})");
        }

        // ========== 轮播控制 ==========
        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (_imagePaths.Count == 0) return;
            int newIndex = (_currentImageIndex - 1 + _imagePaths.Count) % _imagePaths.Count;
            DisplayImageAtIndex(newIndex);
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (_imagePaths.Count == 0) return;
            int newIndex = (_currentImageIndex + 1) % _imagePaths.Count;
            DisplayImageAtIndex(newIndex);
        }

        private void BtnAutoPlay_Click(object sender, EventArgs e)
        {
            if (_imagePaths.Count < 2)
            {
                MessageBox.Show("至少需要2张图片才能自动播放", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAutoPlaying = !_isAutoPlaying;
            if (_isAutoPlaying)
            {
                autoPlayTimer.Interval = (int)(nudSpeed.Value * 1000);
                autoPlayTimer.Start();
                btnAutoPlay.Text = "⏹ 停止播放";
                btnAutoPlay.BackColor = Color.LightCoral;
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
            }
            else
            {
                autoPlayTimer.Stop();
                btnAutoPlay.Text = "▶ 自动播放";
                btnAutoPlay.BackColor = Color.LightGreen;
                btnPrev.Enabled = true;
                btnNext.Enabled = true;
            }
        }

        private void AutoPlayTimer_Tick(object sender, EventArgs e)
        {
            if (_imagePaths.Count > 0)
            {
                int newIndex = (_currentImageIndex + 1) % _imagePaths.Count;
                DisplayImageAtIndex(newIndex);
            }
        }

        private void PictureBox_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_imagePaths.Count == 0) return;

            if (e.Delta > 0)
            {
                // 向上滚动 - 上一张
                BtnPrev_Click(null, null);
            }
            else if (e.Delta < 0)
            {
                // 向下滚动 - 下一张
                BtnNext_Click(null, null);
            }
        }

        // ========== 检测功能 ==========
        private async void BtnDetect_Click(object sender, EventArgs e)
        {
            if (_currentImage == null || _imagePaths.Count == 0) return;
            if (!_detector.IsInitialized)
            {
                MessageBox.Show("检测器未就绪", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!_detector.IsLoadModel)
            {
                MessageBox.Show("模型未加载", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string currentPath = _imagePaths[_currentImageIndex];

            // 检查缓存
            //if (_resultCache.ContainsKey(currentPath))
            //{
            //    _currentResult = _resultCache[currentPath];
            //    DisplayResults(_currentResult);
            //    DrawDetectionBoxes(_currentResult);
            //    UpdateStatus($"使用缓存结果: {Path.GetFileName(currentPath)}");
            //    return;
            //}

        }

        {

            {
                //return _detector.Detect(image);
                var sw = System.Diagnostics.Stopwatch.StartNew();
                sw.Stop();

                if (result.Success)
                {
                    _resultCache[imagePath] = result;
                    _currentResult = result;

                    _performanceMonitor.RecordDetection(sw.ElapsedMilliseconds);
                    result.Performance.DetectionTimeMs = sw.ElapsedMilliseconds;

                    UpdateStatus($"检测完成！耗时: {sw.ElapsedMilliseconds}ms, 发现 {result.TotalDetections} 个缺陷");
                }
                else
                {
                    MessageBox.Show($"检测失败: {result.ErrorMessage}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateStatus("检测失败");
                }
                return result;

            }
        }

        // ==========  DetectSingleImage（异步） ==========
        private async Task DetectSingleImage(string imagePath)
        {
            btnDetect.Enabled = false;
            btnDetectAll.Enabled = false;
            UpdateStatus($"正在检测: {Path.GetFileName(imagePath)}...");

            try
            {
                await Task.Run(() => DetectImageSync(imagePath));

            }
            catch (Exception ex)
            {
                MessageBox.Show($"检测异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("检测异常");
            }
            finally
            {
                btnDetect.Enabled = true;
                btnDetectAll.Enabled = true;
            }


            //try
            //{
            //    var sw = System.Diagnostics.Stopwatch.StartNew();
            //    var result = await Task.Run(() => DetectImageSync(imagePath));
            //    sw.Stop();

            //    if (result.Success)
            //    {
            //        _resultCache[imagePath] = result;
            //        _currentResult = result;

            //        _performanceMonitor.RecordDetection(sw.ElapsedMilliseconds);
            //        result.Performance.DetectionTimeMs = sw.ElapsedMilliseconds;

            //        // 统一更新 UI
            //        UpdateUIWithResult(result);
            //        UpdateStatus($"检测完成！耗时: {sw.ElapsedMilliseconds}ms, 发现 {result.TotalDetections} 个缺陷");
            //    }
            //    else
            //    {
            //        MessageBox.Show($"检测失败: {result.ErrorMessage}", "错误",
            //            MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        UpdateStatus("检测失败");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"检测异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    UpdateStatus("检测异常");
            //}
            //finally
            //{
            //    btnDetect.Enabled = true;
            //    btnDetectAll.Enabled = true;
            //}
        }

        // ========== 批量检测 ==========
        private async void BtnDetectAll_Click(object sender, EventArgs e)
        {
            if (_imagePaths.Count == 0 || _isBatchDetecting) return;
            if (!_detector.IsInitialized)
            {
                MessageBox.Show("检测器未就绪", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!_detector.IsLoadModel)
            {
                MessageBox.Show("模型未加载", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isBatchDetecting = true;
            btnDetectAll.Enabled = false;
            btnDetect.Enabled = false;
            btnLoadFolder.Enabled = false;

            int total = _imagePaths.Count;
            int completed = 0;
            int successCount = 0;

            UpdateStatus($"开始批量检测 {total} 张图片...");

            var sw = System.Diagnostics.Stopwatch.StartNew();

            for (int i = 0; i < total; i++)
            {
                string path = _imagePaths[i];

                //// 跳过已有缓存的
                //if (_resultCache.ContainsKey(path))
                //{
                //    completed++;
                //    continue;
                //}

                try
                {
                    using (var img = new Bitmap(path))
                    {
                        var sw_DetectAll = System.Diagnostics.Stopwatch.StartNew();
                        var result = await Task.Run(() => _detector.Detect(img));
                        sw_DetectAll.Stop();
                        if (result.Success)
                        {
                            _resultCache[path] = result;
                            successCount++;
                            result.Performance.DetectionTimeMs = sw_DetectAll.ElapsedMilliseconds;
                            // 更新 UI
                            if (i == _currentImageIndex)
                            {
                                _currentResult = result;
                                _currentImage = img;
                                UpdateUIWithResult(result);
                                _currentImageIndex++;
                        }
                        }
                        _performanceMonitor.RecordDetection(sw_DetectAll.ElapsedMilliseconds);
                        result.Performance.DetectionTimeMs = sw_DetectAll.ElapsedMilliseconds;

                        DisplayResults(result);
                        DrawDetectionBoxes(result);
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatus($"检测失败 [{i + 1}/{total}]: {Path.GetFileName(path)} - {ex.Message}");
                }
                // 更新图像
                DisplayImageAtIndex(completed);
                

                completed++;



                // 更新进度
                if (completed % 5 == 0 || completed == total)
                {
                    UpdateStatus($"批量检测进度: {completed}/{total} (成功: {successCount})");
                }
            }

            sw.Stop();

            // 显示当前图片的结果
            //if (_currentImageIndex >= 0 && _currentImageIndex < _imagePaths.Count)
            //{
            //    string currentPath = _imagePaths[_currentImageIndex];
            //    if (_resultCache.TryGetValue(currentPath, out DetectionResult cachedResult))
            //    {
            //        _currentResult = cachedResult;
            //        DisplayResults(cachedResult);
            //        DrawDetectionBoxes(cachedResult);
            //    }
            //}

            UpdateStatus($"批量检测完成！共 {total} 张，成功 {successCount} 张，耗时 {sw.ElapsedMilliseconds}ms");

            _isBatchDetecting = false;
            btnDetectAll.Enabled = true;
            btnDetect.Enabled = true;
            btnLoadFolder.Enabled = true;
        }

        /// <summary>
        /// 显示和绘制
        /// </summary>
        /// <param name="result">检测结果数据</param>
        private void DisplayResults(DetectionResult result)
        {
            listBoxResults.Items.Clear();

            listBoxResults.Items.Add($"========== 检测结果 ==========");
            listBoxResults.Items.Add($"状态: {(result.Success ? "成功" : "失败")}");
            listBoxResults.Items.Add($"检测到缺陷: {result.TotalDetections} 个");
            listBoxResults.Items.Add($"图像尺寸: {result.ImageShape.Width} x {result.ImageShape.Height}");
            listBoxResults.Items.Add($"========== 性能统计 ==========");
            listBoxResults.Items.Add($"推理时间: {result.Performance?.DetectionTimeMs ?? 0} ms");

            if (result.TotalDetections > 0)
            {
                listBoxResults.Items.Add($"平均每目标: {result.Performance?.AverageTimePerTarget:F2} ms");
            }

            listBoxResults.Items.Add("");
            listBoxResults.Items.Add("========== 缺陷详情 ==========");

            int index = 1;
            foreach (var detection in result.Detections)
            {
                listBoxResults.Items.Add($"[{index}] {detection.ClassName}");
                listBoxResults.Items.Add($"    置信度: {detection.Confidence:P2}");
                listBoxResults.Items.Add($"    位置: ({detection.Bbox[0]:F0}, {detection.Bbox[1]:F0})");
                listBoxResults.Items.Add($"    尺寸: {detection.Width:F0} x {detection.Height:F0}");
                listBoxResults.Items.Add("");
                index++;
            }

            lblTime.Text = $"检测耗时: {result.Performance?.DetectionTimeMs ?? 0} ms";
            lblTime.ForeColor = (result.Performance?.DetectionTimeMs ?? 0) < 100 ? Color.Green :
                               (result.Performance?.DetectionTimeMs ?? 0) < 300 ? Color.Orange : Color.Red;
        }

        private void DrawDetectionBoxes(DetectionResult result)
        {
            if (_currentImage == null) return;

            // 从缓存结果绘制
            var displayImage = _imageProcessor.DrawDetectionBoxes(_currentImage, result);

            if (pictureBox.Image != null && pictureBox.Image != _currentImage)
            {
                pictureBox.Image.Dispose();
            }
            pictureBox.Image = displayImage;
        }

        // ========== 配置更新 ==========
        private async void BtnLoadModel_Click(object sender, EventArgs e)
        {
            string modelPath = txtModelPath.Text.Trim();

            if (string.IsNullOrEmpty(modelPath))
            {
                MessageBox.Show("请先选择模型路径", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!File.Exists(modelPath))
            {
                MessageBox.Show($"模型文件不存在：\n{modelPath}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnLoadModel.Enabled = false;
            UpdateStatus($"正在加载模型: {Path.GetFileName(modelPath)}...");

            try
            {
                await Task.Run(() => _detector.LoadModel(modelPath));
                //_detector.LoadModel(modelPath);
                UpdateStatus($"模型加载成功: {Path.GetFileName(modelPath)}");
                MessageBox.Show($"模型加载成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"模型加载失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("模型加载失败");
            }
            finally
            {
                btnLoadModel.Enabled = true;
            }
        }

        private async void BtnApplyConfig_Click(object sender, EventArgs e)
        {
            if (!_detector.IsInitialized)
            {
                MessageBox.Show("检测器未初始化", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            float confidence = (float)nudConfidence.Value;
            float iou = (float)nudIou.Value;
            int maxDet = (int)nudMaxDet.Value;

            UpdateStatus("正在更新检测配置...");

            try
            {
                await Task.Run(() => _detector.UpdateParam(confidence, iou, maxDet));
                UpdateStatus($"配置已更新: 置信度={confidence}, IoU={iou}, 最大检测数={maxDet}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"配置更新失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("配置更新失败");
            }
        }
        private void BtnCommunication_Click(object sender, EventArgs e)
        {
            if (_commForm == null || _commForm.IsDisposed)
            {
                _commForm = new CommunicationConfigForm();
                _commForm.DetectionRequested += OnDetectionRequested;
                // 窗体关闭时（真正关闭），取消订阅并置 null
                _commForm.FormClosed += (s, args) =>
                {
                    _commForm.DetectionRequested -= OnDetectionRequested;
                    _commForm = null;
                };
            }
            // 显示窗口（如果是隐藏状态则显示）
            _commForm.Show();
            // 如果窗口最小化，恢复正常
            if (_commForm.WindowState == FormWindowState.Minimized)
                _commForm.WindowState = FormWindowState.Normal;
            _commForm.BringToFront();
        }

        // ========== 通信检测请求处理 ==========
        private byte[] OnDetectionRequested(byte[] requestData)
        {
            try
            {
                if (_imagePaths == null || _imagePaths.Count == 0 || _currentImageIndex < 0 || _currentImageIndex >= _imagePaths.Count)
                    return Encoding.UTF8.GetBytes("错误: 没有有效图片");

                string imagePath = _imagePaths[_currentImageIndex];

                var result = DetectImageSync(imagePath);

                if (result.Success)
                {
                    // 更新 UI（通信检测也显示结果）
                    this.Invoke(new Action(() => UpdateUIWithResult(result)));
                    string reply = $"检测完成，发现 {result.TotalDetections} 个缺陷";
                    return Encoding.UTF8.GetBytes(reply);
                }
                else
                {
                    return Encoding.UTF8.GetBytes($"错误: {result.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                return Encoding.UTF8.GetBytes($"异常: {ex.Message}");
            }
        }


        // ========== 辅助方法 ==========
        // ========== 统一 UI 更新方法 ==========
        /// <summary>
        /// 更新 UI 显示检测结果（包括列表、检测框、耗时标签）
        /// </summary>
        /// <param name="result">检测结果，为 null 时清除显示</param>
        private void UpdateUIWithResult(DetectionResult result)
        {
            if (result == null)
            {
                // 清除检测结果列表
                listBoxResults.Items.Clear();
                // 清除检测框（显示原图）
                if (_currentImage != null)
                {
                    pictureBox.Image?.Dispose();
                    pictureBox.Image = new Bitmap(_currentImage);
                }
                lblTime.Text = "上次检测耗时: -- ms";
                lblTime.ForeColor = Color.Green;
                return;
            }

            // 更新结果列表
            DisplayResults(result);

            // 更新检测框绘制
            if (_currentImage != null)
            {
                // 从缓存结果绘制
                var displayImage = _imageProcessor.DrawDetectionBoxes(_currentImage, result);
                if (pictureBox.Image != null && pictureBox.Image != _currentImage)
                {
                    pictureBox.Image.Dispose();
                }
                pictureBox.Image = displayImage;
            }

            // 更新耗时标签（DisplayResults 已更新，但额外刷新颜色）
            lblTime.Text = $"检测耗时: {result.Performance?.DetectionTimeMs ?? 0} ms";
            lblTime.ForeColor = (result.Performance?.DetectionTimeMs ?? 0) < 100 ? Color.Green :
                               (result.Performance?.DetectionTimeMs ?? 0) < 300 ? Color.Orange : Color.Red;
        }
        private void UpdateStatus(string message)
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(() => lblStatus.Text = message));
            }
            else
            {
                lblStatus.Text = message;
            }
        }

        private void UpdateStatsDisplay()
        {
            if (lblStats.InvokeRequired)
            {
                lblStats.Invoke(new Action(UpdateStatsDisplay));
                return;
            }
            lblStats.Text = _performanceMonitor.GetStatisticsString();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 1. 停止所有定时器
            autoPlayTimer?.Stop();
            statsTimer?.Stop();

            // 3. 释放图像资源
            if (_currentImage != null) { _currentImage.Dispose(); _currentImage = null; }
            if (pictureBox.Image != null) { pictureBox.Image.Dispose(); pictureBox.Image = null; }

            // 4. 强制垃圾回收
            GC.Collect();
            GC.WaitForPendingFinalizers();

            _detector.Dispose();
        }
    }
}