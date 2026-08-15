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
        /// <summary>记录一次检测耗时</summary>
        void RecordDetection(long timeMs);

        /// <summary>获取平均耗时</summary>
        double GetAverageTime();

        /// <summary>获取最近 N 次的平均耗时</summary>
        double GetRecentAverageTime(int count);

        /// <summary>获取统计信息的字符串表示</summary>
        string GetStatisticsString();

        /// <summary>重置所有统计数据</summary>
        void Reset();

        /// <summary>启动一个计时器</summary>
        Stopwatch StartTimer();

        /// <summary>停止计时器并返回耗时（毫秒）</summary>
        long StopTimer(Stopwatch sw);
    }

    /// <summary>
    /// 性能监控实现
    /// </summary>
    public class PerformanceMonitor : IPerformanceMonitor
    {
        // 保存历史检测耗时（用于计算近期平均值）
        private readonly List<long> _detectionTimes = new List<long>();

        // 历史记录最大数量，超出时移除最早的记录
        private readonly int _maxHistoryCount;

        /// <summary>总检测次数</summary>
        public int TotalDetections { get; private set; }

        /// <summary>所有检测的总耗时</summary>
        public long TotalTime { get; private set; }

        /// <summary>最短耗时（初始为最大值，便于比较）</summary>
        public long MinTime { get; private set; } = long.MaxValue;

        /// <summary>最长耗时</summary>
        public long MaxTime { get; private set; }

        /// <summary>平均耗时 = 总耗时 / 总次数</summary>
        public double AverageTime => TotalDetections > 0 ? (double)TotalTime / TotalDetections : 0;

        /// <summary>每秒帧数 = 1000 / 平均耗时</summary>
        public double Fps => AverageTime > 0 ? 1000.0 / AverageTime : 0;

        public PerformanceMonitor(int maxHistoryCount = 100)
        {
            _maxHistoryCount = maxHistoryCount;
        }

        /// <summary>
        /// 记录一次检测耗时
        /// </summary>
        public void RecordDetection(long timeMs)
        {
            lock (_detectionTimes)  // 加锁，保证线程安全
            {
                _detectionTimes.Add(timeMs);

                // 超出最大历史数量时，移除最早的记录
                while (_detectionTimes.Count > _maxHistoryCount)
                {
                    _detectionTimes.RemoveAt(0);
                }

                TotalTime += timeMs;
                TotalDetections++;

                // 更新最小值
                if (timeMs < MinTime) MinTime = timeMs;
                // 更新最大值
                if (timeMs > MaxTime) MaxTime = timeMs;
            }
        }

        /// <summary>
        /// 获取平均耗时
        /// </summary>
        public double GetAverageTime()
        {
            return AverageTime;
        }

        /// <summary>
        /// 获取最近 N 次的平均耗时
        /// </summary>
        public double GetRecentAverageTime(int count = 10)
        {
            lock (_detectionTimes)
            {
                if (_detectionTimes.Count == 0) return 0;

                // 取最近 count 个（不超过总数）
                int takeCount = Math.Min(count, _detectionTimes.Count);
                long sum = 0;

                // 从列表末尾往前取 takeCount 个求和
                for (int i = _detectionTimes.Count - takeCount; i < _detectionTimes.Count; i++)
                {
                    sum += _detectionTimes[i];
                }

                return (double)sum / takeCount;
            }
        }

        /// <summary>
        /// 获取统计信息字符串（用于状态栏显示）
        /// </summary>
        public string GetStatisticsString()
        {
            return $"检测次数: {TotalDetections}, 平均: {AverageTime:F2}ms, FPS: {Fps:F2}, 最近10次: {GetRecentAverageTime(10):F2}ms";
        }

        /// <summary>
        /// 重置所有统计数据
        /// </summary>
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

        /// <summary>
        /// 启动一个计时器
        /// </summary>
        public Stopwatch StartTimer()
        {
            var sw = new Stopwatch();
            sw.Start();
            return sw;
        }

        /// <summary>
        /// 停止计时器并返回耗时（毫秒）
        /// </summary>
        public long StopTimer(Stopwatch sw)
        {
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}