namespace StackDIY.Model
{
    internal class LinkedStack<T>
    {
        //public Item<T> Root { get; set; } //корень(права). нужна защита,
                                          //нельзя доступа для чтения и записи напрямую(сделать через приватное поле)
        public Item<T> Head { get; set; }
        public int Count { get; set; }
        public LinkedStack()
        {
            //Root = null;
            Head = null;
            Count = 0;
        }
        public LinkedStack(T data)
        {
            var item = new Item<T>(data);
            //Root = item;
            Head = item;
            item.Previous = null;
            Count = 1;
        }
        public void Push(T data)
        {
            var item = new Item<T>(data);
            item.Previous = Head;
            Head = item;
            Count++;
        }
        public T Pop()
        {
            if(Count != 0)
            {
                var item = Head;
                Head = item.Previous;
                Count--;
                return item.Data;
            }
            else { throw new NullReferenceException("Стек пуст!"); }
            
        }
        public T Peek()
        {
            if (Count != 0)
            {
                return Head.Data;
            }
            else
            {
                throw new NullReferenceException("Стек пуст222!");
            }
        }
    }
}
