using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using PythonNetAddYOLODemo.Models;

namespace PythonNetAddYOLODemo.Services
{
    /// <summary>
    /// 图像处理服务接口
    /// </summary>
    public interface IImageProcessor
    {
        Bitmap DrawDetectionBoxes(Bitmap originalImage, DetectionResult result);
        Bitmap ResizeImage(Bitmap image, int maxWidth, int maxHeight);
        void SaveImage(Bitmap image, string filePath);
    }

    /// <summary>
    /// 图像处理服务实现
    /// </summary>
    public class ImageProcessor : IImageProcessor
    {
        private readonly IColorProvider _colorProvider;

        public ImageProcessor() : this(new ColorProvider())
        {
        }

        public ImageProcessor(IColorProvider colorProvider)
        {
            _colorProvider = colorProvider;
        }

        public Bitmap DrawDetectionBoxes(Bitmap originalImage, DetectionResult result)
        {
            if (originalImage == null || result == null || !result.Success || result.TotalDetections == 0)
            {
                return new Bitmap(originalImage);
            }

            Bitmap displayImage = new Bitmap(originalImage);
            using (Graphics g = Graphics.FromImage(displayImage))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                int index = 1;
                foreach (var detection in result.Detections)
                {
                    float x1 = (float)detection.Bbox[0];
                    float y1 = (float)detection.Bbox[1];
                    float x2 = (float)detection.Bbox[2];
                    float y2 = (float)detection.Bbox[3];

                    Color boxColor = _colorProvider.GetColor(detection.ClassName, detection.Confidence);

                    DrawBoundingBox(g, x1, y1, x2, y2, boxColor);
                    DrawLabel(g, detection, x1, y1, boxColor);
                    DrawNumber(g, index, x1, y1);

                    index++;
                }
            }

            return displayImage;
        }

        private void DrawBoundingBox(Graphics g, float x1, float y1, float x2, float y2, Color color)
        {
            using (Pen pen = new Pen(color, 3))
            {
                g.DrawRectangle(pen, x1, y1, x2 - x1, y2 - y1);
            }
        }

        private void DrawLabel(Graphics g, DetectionItem detection, float x1, float y1, Color color)
        {
            string label = $"{detection.ClassName} {(detection.Confidence * 100):F1}%";
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            {
                SizeF textSize = g.MeasureString(label, font);

                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(180, color)))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(bgBrush, x1, y1 - textSize.Height - 5, textSize.Width + 10, textSize.Height + 5);
                    g.DrawString(label, font, textBrush, x1 + 5, y1 - textSize.Height - 2);
                }
            }
        }

        private void DrawNumber(Graphics g, int number, float x1, float y1)
        {
            string numberStr = number.ToString();
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            {
                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(200, Color.Black)))
                using (SolidBrush textBrush = new SolidBrush(Color.Yellow))
                {
                    g.FillEllipse(bgBrush, x1 - 15, y1 - 15, 28, 28);
                    g.DrawString(numberStr, font, textBrush, x1 - 8, y1 - 15);
                }
            }
        }

        public Bitmap ResizeImage(Bitmap image, int maxWidth, int maxHeight)
        {
            double ratio = Math.Min((double)maxWidth / image.Width, (double)maxHeight / image.Height);
            int newWidth = (int)(image.Width * ratio);
            int newHeight = (int)(image.Height * ratio);
            return new Bitmap(image, newWidth, newHeight);
        }

        public void SaveImage(Bitmap image, string filePath)
        {
            image.Save(filePath, ImageFormat.Png);
        }
    }
}