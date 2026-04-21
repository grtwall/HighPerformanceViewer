using System.Windows;
using System.Windows.Controls;

namespace HighPerformanceViewer
{
    public partial class TraceView : UserControl
    {
        private bool _autoScroll = true;

        public TraceView()
        {
            InitializeComponent();
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (sender is not ScrollViewer sv)
                return;

            if (e.ExtentHeightChange == 0)
            {
                _autoScroll = sv.VerticalOffset >= sv.ScrollableHeight;
            }
            else if (_autoScroll)
            {
                sv.ScrollToBottom();
            }
        }
    }
}
