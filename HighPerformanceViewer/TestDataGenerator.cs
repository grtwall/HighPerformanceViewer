using System;
using System.Collections.ObjectModel;

namespace HighPerformanceViewer
{
    public static class TestDataGenerator
    {
        public static ObservableCollection<CANFrame> GetSampleFrames()
        {
            var list = new ObservableCollection<CANFrame>();
            var f1 = new CANFrame
            {
                Timestamp = 0.000000,
                Channel = 1,
                Id = "582",
                FrameType = "standard",
                FrameFormat = "data",
                Name = "EngineData",
                Dir = "Rx",
                Dlc = 8,
                Data = ToHexString(new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 })
            };
            f1.Signals.Add(new CANSignal { Name = "VehicleSpeed", Value = "120", Raw = "0x78" });
            f1.Signals.Add(new CANSignal { Name = "EngineSpeed", Value = "2000", Raw = "0x7D0" });
            list.Add(f1);

            var f2 = new CANFrame
            {
                Timestamp = 1.008000,
                Channel = 1,
                Id = "221",
                FrameType = "standard",
                FrameFormat = "data",
                Name = "GearBoxInfo",
                Dir = "Rx",
                Dlc = 8,
                Data = ToHexString([0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08])
            };
            list.Add(f2);

            return list;
        }

        public static ObservableCollection<CANFrame> Generate(int count)
        {
            var rnd = new Random(0);
            var list = new ObservableCollection<CANFrame>();
            double ts = DateTime.UtcNow.Ticks;
            for (int i = 0; i < count; i++)
            {
                var id = (0x100 + rnd.Next(0, 0x6FF)).ToString("X");
                var frame = new CANFrame
                {
                    Timestamp = Math.Round(ts, 6),
                    Channel = (uint)(1 + rnd.Next(0, 2)),
                    Id = id,
                    FrameType = "standard",
                    FrameFormat = "data",
                    Name = "MSG_" + id,
                    Dir = rnd.Next(0, 2) == 0 ? "Rx" : "Tx",
                    Dlc = 8,
                    Data = ToHexString(Generate8Bytes(rnd))
                };
                var sigCount = 1 + rnd.Next(0, 4);
                for (int s = 0; s < sigCount; s++)
                {
                    var rawVal = rnd.Next(0, 0xFFFF);
                    frame.Signals.Add(new CANSignal
                    {
                        Name = $"Signal_{s + 1}",
                        Value = rawVal.ToString(),
                        Raw = "0x" + rawVal.ToString("X")
                    });
                }
                list.Add(frame);
                ts += 0.008 + rnd.NextDouble() * 1.0;
            }
            return list;
        }

        private static byte[] Generate8Bytes(Random rnd)
        {
            var b = new byte[8];
            rnd.NextBytes(b);
            return b;
        }

        private static string ToHexString(byte[] data)
        {
            return string.Join(" ", Array.ConvertAll(data, x => x.ToString("X2")));
        }
    }
}