namespace StackDIY.Model
{
    internal class StackDIY<T>: ICloneable
    {
        private List<T> items = new List<T>();
        public int Count => items.Count;
        public bool isEmpty => items.Count == 0;
        public void Push(T item)
        {
            items.Add(item);
        }

        public T Peek()
        {
            if (!isEmpty)
            {
                return items.LastOrDefault();
            }
            else
            {
                throw new NullReferenceException("Stack is empty!");
            }
        }

        public T Pop()
        {
            if(!isEmpty)
            {
                var item = items.LastOrDefault();
                items.Remove(item);
                return item;
            }
            else
            {
                throw new NullReferenceException("Stack is empty!");
            }
        }
        public void Clear()
        {
            items.Clear();
        }

        public override string ToString()
        {
            return "Стек с " + Count + "элемнтами!";
        }

        object ICloneable.Clone()
        {
            var newStack = new StackDIY<T>();
            newStack.items = new List<T>(items);
            return newStack;
        }
    }
}
