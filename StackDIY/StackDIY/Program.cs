using StackDIY.Model;

namespace StackDIY
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Arraystakc = new ArrayStack<int>(7);

            Arraystakc.Push(1);
            Arraystakc.Push(2);
            Arraystakc.Push(3);
            Arraystakc.Push(4);
            Arraystakc.Push(5);
            Arraystakc.Push(6);
            Arraystakc.Push(7);

            Arraystakc.Pop();
            Arraystakc.Pop();

            Console.WriteLine(Arraystakc.items[0]);
            Console.WriteLine(Arraystakc.items[1]);
            Console.WriteLine(Arraystakc.items[2]);
            Console.WriteLine(Arraystakc.items[3]);
            Console.WriteLine(Arraystakc.items[4]);
            Console.WriteLine(Arraystakc.items[5]);
            Console.WriteLine(Arraystakc.items[6]);
            Console.WriteLine(Arraystakc.Count);
            Console.WriteLine(Arraystakc.Amount);


            #region
            //LinkedStack<int> stackDIY = new LinkedStack<int>();
            ////stackDIY.Push(1);
            ////stackDIY.Push(2);
            ////stackDIY.Push(3);

            //var item = stackDIY.Peek();
            //var item2 = stackDIY.Peek();

            //Console.WriteLine(item);
            //Console.WriteLine(item2);
            //Console.ReadLine();
            ////stackDIY.Push(10);
            ////stackDIY.Push(20);
            ////stackDIY.Push(30);

            //stackDIY.Pop();
            //stackDIY.Peek();
            //Console.WriteLine(stackDIY.Count);

            //Stack<double> stack = new Stack<double>();
            ////stack.Push(1);
            #endregion
        }
    }
}
