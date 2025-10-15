using System;

namespace MunicipalReporterApp.DataStructures
{
    public class MyList<T>
    {
        private T[] _items;
        private int _count;

        public MyList(int capacity = 10)
        {
            _items = new T[capacity];
            _count = 0;
        }

        public void Add(T item)
        {
            if (_count >= _items.Length)
            {
                T[] newItems = new T[_items.Length * 2];
                for (int i = 0; i < _items.Length; i++)
                    newItems[i] = _items[i];
                _items = newItems;
            }
            _items[_count++] = item;
        }

        public int Count => _count;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();
                _items[index] = value;
            }
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < _count; i++)
                if (Equals(_items[i], item))
                    return true;
            return false;
        }

        public void Clear()
        {
            _count = 0;
        }
    }
}

