using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace PythonNetAddYOLODemo.Services
{
    /// <summary>
    /// 性能监控接口
    /// </summary>
    public interface IPerformanceMonitor
    {
        void RecordDetection(long timeMs);
        double GetAverageTime();
        double GetRecentAverageTime(int count);
        string GetStatisticsString();
        void Reset();
        Stopwatch StartTimer();
        long StopTimer(Stopwatch sw);
    }

    /// <summary>
    /// 性能监控实现
    /// </summary>
    public class PerformanceMonitor : IPerformanceMonitor
    {
        private readonly List<long> _detectionTimes = new List<long>();
        private readonly int _maxHistoryCount;

        public int TotalDetections { get; private set; }
        public long TotalTime { get; private set; }
        public long MinTime { get; private set; } = long.MaxValue;
        public long MaxTime { get; private set; }

        public double AverageTime => TotalDetections > 0 ? (double)TotalTime / TotalDetections : 0;
        public double Fps => AverageTime > 0 ? 1000.0 / AverageTime : 0;

        public PerformanceMonitor(int maxHistoryCount = 100)
        {
            _maxHistoryCount = maxHistoryCount;
        }

        public void RecordDetection(long timeMs)
        {
            lock (_detectionTimes)
            {
                _detectionTimes.Add(timeMs);

                while (_detectionTimes.Count > _maxHistoryCount)
                {
                    _detectionTimes.RemoveAt(0);
                }

                TotalTime += timeMs;
                TotalDetections++;

                if (timeMs < MinTime) MinTime = timeMs;
                if (timeMs > MaxTime) MaxTime = timeMs;
            }
        }

        public double GetAverageTime()
        {
            return AverageTime;
        }

        public double GetRecentAverageTime(int count = 10)
        {
            lock (_detectionTimes)
            {
                if (_detectionTimes.Count == 0) return 0;

                int takeCount = Math.Min(count, _detectionTimes.Count);
                long sum = 0;

                for (int i = _detectionTimes.Count - takeCount; i < _detectionTimes.Count; i++)
                {
                    sum += _detectionTimes[i];
                }

                return (double)sum / takeCount;
            }
        }

        public string GetStatisticsString()
        {
            return $"检测次数: {TotalDetections}, 平均: {AverageTime:F2}ms, FPS: {Fps:F2}, 最近10次: {GetRecentAverageTime(10):F2}ms";
        }

        public void Reset()
        {
            lock (_detectionTimes)
            {
                _detectionTimes.Clear();
                TotalDetections = 0;
                TotalTime = 0;
                MinTime = long.MaxValue;
                MaxTime = 0;
            }
        }

        public Stopwatch StartTimer()
        {
            var sw = new Stopwatch();
            sw.Start();
            return sw;
        }

        public long StopTimer(Stopwatch sw)
        {
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}