using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace HighPerformanceViewer.Collections
{
    // 批量添加集合，使用 Reset 通知避免 UI 频繁刷新
    public class BulkObservableCollection<T> : ObservableCollection<T>
    {
        public void AddRange(IEnumerable<T> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));

            CheckReentrancy();

            var added = false;
            foreach (var i in items)
            {
                Items.Add(i);
                added = true;
            }

            if (added)
            {
                OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            }
        }

        public void RemoveRange(int index, int count)
        {
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
            if (count <= 0) return;

            CheckReentrancy();

            var items = Items;
            int actualCount = Math.Min(count, items.Count - index);
            if (actualCount <= 0) return;

            for (int i = 0; i < actualCount; i++)
            {
                items.RemoveAt(index);
            }

            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
    }
}