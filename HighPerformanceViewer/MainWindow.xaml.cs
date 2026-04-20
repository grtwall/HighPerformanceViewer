using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using HighPerformanceViewer.Collections;
using System.ComponentModel;
using System.Windows.Data;

namespace HighPerformanceViewer
{
    // 辅助：简单布尔到符号转换（+ / -）
    public sealed class BooleanToSymbolConverter : IValueConverter
    {
        public BooleanToSymbolConverter() { }

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (value is bool b && b) ? "-" : "+";
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => Binding.DoNothing;
    }

    public partial class MainWindow : Window
    {
        public BulkObservableCollection<CanFrame> LogEntries { get; set; }

        private DispatcherTimer Timer;
        private Random random;

        public MainWindow()
        {
            InitializeComponent();

            random = new Random();

            LogEntries = new BulkObservableCollection<CanFrame>();
            DataContext = LogEntries;

            // 加入示例帧（基于你提供的文本样例）
            LoadSampleFrames();

            // 背景追加示例（慢速，避免占用 UI）
            Timer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };
            Timer.Tick += (s, e) => AddRandomFrameBatch(1);
            Timer.Start();

            Loaded += MainWindow_Loaded;
            Unloaded += MainWindow_Unloaded;
        }

        private void MainWindow_Loaded(object? sender, RoutedEventArgs e)
        {
            var sv = FindVisualChild<ScrollViewer>(RootItemsControl);
            if (sv != null)
            {
                sv.ScrollChanged += ScrollViewer_ScrollChanged;
            }
        }

        private void MainWindow_Unloaded(object? sender, RoutedEventArgs e)
        {
            var sv = FindVisualChild<ScrollViewer>(RootItemsControl);
            if (sv != null)
            {
                sv.ScrollChanged -= ScrollViewer_ScrollChanged;
            }
        }

        private void LoadSampleFrames()
        {
            var f1 = new CanFrame
            {
                Timestamp = 0.000000,
                Channel = 1,
                Id = "582",
                FrameType = "standard",
                FrameFormat = "data",
                Name = "EngineData",
                Dir = "Rx",
                Dlc = 8,
                Data = "01 02 03 04 05 06 07 08",
                Signals = new ObservableCollection<CanSignal>
                {
                    new CanSignal { Name = "VehicleSpeed", Value = "120", Raw = "78" },
                    new CanSignal { Name = "EngineSpeed", Value = "2000", Raw = "7D0" }
                }
            };

            var f2 = new CanFrame
            {
                Timestamp = 1.008000,
                Channel = 1,
                Id = "221",
                FrameType = "standard",
                FrameFormat = "data",
                Name = "GearBoxInfo",
                Dir = "Rx",
                Dlc = 8,
                Data = "01 02 03 04 05 06 07 08",
                Signals = new ObservableCollection<CanSignal>()
            };

            LogEntries.Add(f1);
            LogEntries.Add(f2);
        }

        private const int MaxEntries = 10000;

        private void AddRandomFrameBatch(int count)
        {
            var list = new List<CanFrame>(count);
            for (int i = 0; i < count; i++)
            {
                list.Add(GenerateRandomFrame());
            }

            if (LogEntries.Count + list.Count > MaxEntries)
            {
                int removeCount = LogEntries.Count + list.Count - MaxEntries;
                LogEntries.RemoveRange(0, removeCount);
            }

            LogEntries.AddRange(list);
        }

        private CanFrame GenerateRandomFrame()
        {
            var id = random.Next(0x100, 0x7FF).ToString("X");
            var dataBytes = Enumerable.Range(0, 8).Select(x => random.Next(0, 256).ToString("X2"));
            var frame = new CanFrame
            {
                Timestamp = Runtime.Elapsed.TotalSeconds,
                Channel = 1,
                Id = id,
                FrameType = "standard",
                FrameFormat = "data",
                Name = "Rnd",
                Dir = "Rx",
                Dlc = 8,
                Data = string.Join(" ", dataBytes),
                Signals = new ObservableCollection<CanSignal>()
            };
            return frame;
        }

        private static readonly Stopwatch Runtime = Stopwatch.StartNew();

        #region Utilities

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t) return t;
                var result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }

        private bool _autoScroll = true;
        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            var sv = sender as ScrollViewer ?? e.OriginalSource as ScrollViewer ?? e.Source as ScrollViewer;
            if (sv == null) return;

            if (e.ExtentHeightChange == 0)
            {
                _autoScroll = sv.VerticalOffset >= sv.ScrollableHeight - 1;
            }
            else if (_autoScroll)
            {
                sv.ScrollToBottom();
            }
        }

        #endregion
    }

    // 数据模型：CAN 帧
    public class CanFrame : PropertyChangedBase
    {
        private double _timestamp;
        public double Timestamp
        {
            get => _timestamp;
            set { _timestamp = value; OnPropertyChanged(nameof(Timestamp)); }
        }

        private int _channel;
        public int Channel
        {
            get => _channel;
            set { _channel = value; OnPropertyChanged(nameof(Channel)); }
        }

        private string _id = string.Empty;
        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        private string _frameType = string.Empty;
        public string FrameType
        {
            get => _frameType;
            set { _frameType = value; OnPropertyChanged(nameof(FrameType)); }
        }

        private string _frameFormat = string.Empty;
        public string FrameFormat
        {
            get => _frameFormat;
            set { _frameFormat = value; OnPropertyChanged(nameof(FrameFormat)); }
        }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        private string _dir = string.Empty;
        public string Dir
        {
            get => _dir;
            set { _dir = value; OnPropertyChanged(nameof(Dir)); }
        }

        private int _dlc;
        public int Dlc
        {
            get => _dlc;
            set { _dlc = value; OnPropertyChanged(nameof(Dlc)); }
        }

        private string _data = string.Empty;
        public string Data
        {
            get => _data;
            set { _data = value; OnPropertyChanged(nameof(Data)); }
        }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value) return;
                _isExpanded = value;
                OnPropertyChanged(nameof(IsExpanded));
            }
        }

        public ObservableCollection<CanSignal> Signals { get; set; } = new ObservableCollection<CanSignal>();
    }

    // 数据模型：信号
    public class CanSignal : PropertyChangedBase
    {
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        private string _value = string.Empty;
        public string Value
        {
            get => _value;
            set { _value = value; OnPropertyChanged(nameof(Value)); }
        }

        private string _raw = string.Empty;
        public string Raw
        {
            get => _raw;
            set { _raw = value; OnPropertyChanged(nameof(Raw)); }
        }
    }

    // 基础：INotifyPropertyChanged
    public class PropertyChangedBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}