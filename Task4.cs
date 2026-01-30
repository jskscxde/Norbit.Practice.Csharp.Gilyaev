using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


namespace Norbit.Practice.Csharp.Gilyaev
{
    public class SmartStack<T> : IEnumerable<T>
    {
        private T[] _array;
        private int _count;

        public SmartStack()
        {
            _array = new T[4];
            _count = 0;
        }

        public SmartStack(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            _array = new T[capacity];
            _count = 0;
        }

        public SmartStack(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            var items = collection as ICollection<T> ?? collection.ToList();
            _array = new T[items.Count];
            _count = 0;

            foreach (var item in items)
            {
                _array[_count++] = item;
            }
        }

        public void Push(T item)
        {
            if (_count == _array.Length)
            {
                T[] newArray = new T[_array.Length * 2];
                Array.Copy(_array, newArray, _array.Length);
                _array = newArray;
            }

            _array[_count++] = item;
        }

        public void PushRange(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            var items = collection as ICollection<T> ?? collection.ToList();

            for (int i = items.Count - 1; i >= 0; i--)
            {
                Push(items.ElementAt(i));
            }
        }

        public T Pop()
        {
            if (_count == 0)
                throw new InvalidOperationException("Стек пуст");

            _count--;
            T item = _array[_count];
            _array[_count] = default(T);
            return item;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Стек пуст");

            return _array[_count - 1];
        }

        public bool Contains(T item)
        {
            var comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < _count; i++)
            {
                if (comparer.Equals(_array[i], item))
                    return true;
            }
            return false;
        }

        public int Count => _count;

        public int Capacity => _array.Length;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return _array[_count - 1 - index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                _array[_count - 1 - index] = value;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = _count - 1; i >= 0; i--)
            {
                yield return _array[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
