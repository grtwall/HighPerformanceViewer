using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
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
        private string TestData = "Lorem ipsum dolor sit amet, consectetur adipisicing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum";
        private List<string> words;
        private int maxword;
        private int index;

        public ObservableCollection<LogEntry> LogEntries { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            random = new Random();
            words = TestData.Split(' ').ToList();
            maxword = words.Count - 1;

            DataContext = LogEntries = new ObservableCollection<LogEntry>();
            Enumerable.Range(0, 200000)
                      .ToList()
                      .ForEach(x => LogEntries.Add(GetRandomEntry()));

            Timer = new Timer(x => AddRandomEntry(), null, 1000, 10);
        }

        private System.Threading.Timer Timer;
        private readonly object randomLock = new object();
        private System.Random random;
        private void AddRandomEntry()
        {
            Dispatcher.BeginInvoke((Action)(() => LogEntries.Add(GetRandomEntry())));
        }

        private LogEntry GetRandomEntry()
        {
            int next1, next2, next3, next4, next5;
            lock (randomLock)
            {
                next1 = random.Next(1, 10);
                next2 = random.Next(10, 50);
                next3 = random.Next(0, maxword);
                next4 = random.Next(10, 50);
                next5 = random.Next(5, 10);
            }

            if (next1 > 1)
            {
                return new LogEntry
                {
                    Index = index++,
                    DateTime = DateTime.Now,
                    Message = string.Join(" ", Enumerable.Range(5, next2)
                                                         .Select(x =>
                                                         {
                                                             lock (randomLock)
                                                             {
                                                                 return words[random.Next(0, maxword)];
                                                             }
                                                         })),
                };
            }

            return new CollapsibleLogEntry
            {
                Index = index++,
                DateTime = DateTime.Now,
                Message = string.Join(" ", Enumerable.Range(5, next4)
                                                     .Select(x =>
                                                     {
                                                         lock (randomLock)
                                                         {
                                                             return words[random.Next(0, maxword)];
                                                         }
                                                     })),
                Contents = Enumerable.Range(5, next5)
                                     .Select(i => GetRandomEntry())
                                     .ToList()
            };
        }
    }
    public class LogEntry : PropertyChangedBase
    {
        public DateTime DateTime { get; set; }

        public int Index { get; set; }

        public required string Message { get; set; }
    }

    public class CollapsibleLogEntry : LogEntry
    {
        public required List<LogEntry> Contents { get; set; }
    }
    public class PropertyChangedBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            Application.Current.Dispatcher.BeginInvoke((Action)(() =>
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }));
        }
    }
}