using System.Collections;

namespace QueueNote
{
    internal class 桥笔记
    {
        static void Main()
        {
            Queue q = new Queue();
            q.Enqueue(1);
            q.Enqueue(2);
            q.Enqueue(3);
            object o = q.Dequeue();//取
            o = q.Peek();
            q.Contains(o);

        }
        
    }
}
