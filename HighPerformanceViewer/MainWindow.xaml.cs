using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HighPerformanceViewer
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<CANFrame> Frames { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Frames = TestDataGenerator.Generate(200000);
            DataContext = Frames;
            Timer = new Timer(_ => AddRandomFrame(), null, 1000, 10);
        }

        private System.Threading.Timer Timer;
        private void AddRandomFrame()
        {
            Dispatcher.BeginInvoke((Action)(() =>
            {
                var one = TestDataGenerator.Generate(1).FirstOrDefault();
                if (one != null) Frames.Add(one);
            }));
        }
    }
}