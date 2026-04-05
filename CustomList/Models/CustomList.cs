using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace CustomList.Models
{
    internal class CustomList<T>
    {
        private T[] _items;
        public int Count { get; private set; }
        public int Capacity => _items.Length;
        public bool IsEmpty => Count == 0;

        public CustomList()
        {
            _items = Array.Empty<T>();
        }
        public CustomList(int capacity)
        {
            _items = new T[capacity];
        }
        public CustomList(params T[] items)
        {
            _items = new T[items.Length];
            for (int i = 0; i < items.Length; i++)

                _items[i] = items[i];
            Count = items.Length;
        }

        public void Resize()
        {
            int newCapacity;
            if (Capacity == 0)
            {
                newCapacity = 4;
            }
            else
            {
                newCapacity = Capacity * 2;
            }
            T[] newArray = new T[newCapacity];
            for (int i = 0; i < Count; i++)
            {
                newArray[i] = _items[i];
            }
            _items = newArray;
        }
        public void Add(T item)
        {
            if (Count == Capacity)
            {
                Resize();
            }
            _items[Count] = item;
            Count++;
        }
        public int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Equals(_items[i], item))
                    return i;
            }
            return -1;
        }
        public bool Remove(T item)
        {
            int i = IndexOf(item);
            if (i == -1) return false;
            for (; i < Count - 1; i++) _items[i] = _items[i + 1];
            _items[--Count] = default(T);
            return true;
        }

        public bool Contains(T item)
        {
            if (IndexOf(item) == -1)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public void Clear()
        {
            _items = new T[0];
            Count = 0;
        }
        public void PrintAll()
        {
            for (int i = 0; i < Count; i++)
            {
                Console.WriteLine(_items[i]);
            }
        }
        public void TrimExcess()
        {
            T[] newArray = new T[Count];
            for (int i = 0; i < Count; i++)
            {
                newArray[i] = _items[i];
        }
            _items = newArray;
        }
        public void Insert(int index, T item)
        {
            if (index < 0 || index > Count)
                throw new IndexOutOfRangeException("Index yanlışdır");
            if (Count == Capacity)
            {
                T[] newArray = new T[Capacity == 0 ? 4 : Capacity * 2];

                for (int i = 0; i < Count; i++)
                    newArray[i] = _items[i];

                _items = newArray;
            }

            for (int i = Count; i > index; i--)
                _items[i] = _items[i - 1];

            _items[index] = item;
            Count++;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                throw new Exception("Index yanlışdır");

          
            for (int i = index; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _items[Count - 1] = default(T);
            Count--;
        }

    }
}
