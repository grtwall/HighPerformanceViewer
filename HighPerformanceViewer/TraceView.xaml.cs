using System.Windows;
using System.Windows.Controls;

namespace HighPerformanceViewer
{
    public partial class TraceView : UserControl
    {
        private bool AutoScroll = true;

        public TraceView()
        {
            InitializeComponent();
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            var sv = sender as ScrollViewer ?? e.OriginalSource as ScrollViewer ?? e.Source as ScrollViewer;
            if (sv == null) return;

            if (e.ExtentHeightChange == 0)
            {
                if (sv.VerticalOffset == sv.ScrollableHeight)
                {
                    AutoScroll = true;
                }
                else
                {
                    AutoScroll = false;
                }
            }

            if (AutoScroll && e.ExtentHeightChange != 0)
            {
                sv.ScrollToVerticalOffset(sv.ExtentHeight);
            }
        }
    }
}
