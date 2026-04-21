using System.Collections.ObjectModel;

namespace HighPerformanceViewer
{
    public class CANFrame
    {
        public double Timestamp { get; set; }
        public uint  Channel { get; set; }
        public string Id { get; set; } = string.Empty;
        public string FrameType { get; set; } = string.Empty;
        public string FrameFormat { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Dir { get; set; } = string.Empty;
        public int Dlc { get; set; }
        public string Data{ get; set; } = string.Empty;
        public ObservableCollection<CANSignal> Signals { get; set; } = new ObservableCollection<CANSignal>();
    }

    public class CANSignal
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Raw { get; set; } = string.Empty;
    }
}
