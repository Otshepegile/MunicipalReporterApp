using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalReporterApp
{
    public class SimplePriorityQueue<T>
    {
        private readonly SortedDictionary<int, Queue<T>> _dict = new SortedDictionary<int, Queue<T>>();


        public void Enqueue(T item, int priority)
        {
            if (!_dict.TryGetValue(priority, out var q))
            {
                q = new Queue<T>();
                _dict[priority] = q;
            }
            q.Enqueue(item);
        }

        public T Dequeue()
        {
            if (_dict.Count == 0) throw new InvalidOperationException("Queue is empty");
            var first = _dict.Keys.Min();
            var q = _dict[first];
            var item = q.Dequeue();
            if (q.Count == 0) _dict.Remove(first);
            return item;
        }

        public int Count => _dict.Values.Sum(q => q.Count);
    }
}
