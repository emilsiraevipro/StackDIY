using System;
using System.Collections.Generic;
using System.Text;

namespace StackDIY.Model
{
    internal class ArrayStack<T>
    {
        private int _current = -1;
        private readonly  int _size = 10;
        public T[] items;

        public int Amount => _current+1;
        public int MaxCount => items.Length;

        public ArrayStack(int size = 10)
        {
            items = new T[size];
            _size = size;
        }
        public ArrayStack(T data, int size = 10) : this(size)
        {
            items[0] = data;
            _current = 1;
        }
        public void Push(T data)
        {
            if(_current < _size - 1)
            {
                _current++;
                items[_current] = data;
            }
            else
            {
                throw new NullReferenceException("Stack is overflow!");
            }

        }
        public T Pop() 
        {
            if(_current >= 0)
            {
                var item = items[_current];
                items[_current] = default(T);
                _current--;
                return item;
            }
            else
            {
                throw new NullReferenceException("Stack is empty!");
            }
        }

        public T Peek()
        {
            if (_current >= 0)
            {
                return items[_current];
            }
            else
            {
                throw new NullReferenceException("Stack is empty!");

            }
        }
    }
}
