namespace 顺序存储和链式存储
{
    //简单的单向链表节点类
    public class Node<T>
    {
        public T Data; // 节点数据
        public Node<T> Next; // 指向下一个节点的引用
        public Node(T data)
        {
            Data = data;
        }
    }
    // 单向链表类
    public class SinglyLinkedList<T>
    {
        private Node<T> head; // 链表头节点
        // 在链表末尾添加新节点
        public void Add(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node<T> current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }
        // 在链表中查找节点
        public Node<T> Find(T data)
        {
            Node<T> current = head;
            while (current != null)
            {
                if (current.Data.Equals(data))
                {
                    return current;
                }
                current = current.Next;
            }
            return null; // 未找到节点
        }
        // 删除
        public void Remove(Node<T> node)
        {
            if (head == null || node == null)
            {
                // 链表为空或要删除的节点为 null
                return;
            }

            if (head.Equals(node))
            {
                // 删除头节点
                head = head.Next;
                return;
            }

            Node<T> current = head;
            while (current.Next != null)
            {
                if (current.Next.Equals(node))
                {
                    // 找到目标节点并跳过它
                    current.Next = current.Next.Next;
                    return;
                }
                current = current.Next;
            }

            // 如果循环结束，说明未找到目标节点
        }
        // 打印链表中的所有节点数据
        public void PrintList()
        {
            Node<T> current = head;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            }
        }
  
    }

    internal class 顺序存储和链式存储笔记
    {
        static void Main(string[] args)
        {
            SinglyLinkedList<int> list = new SinglyLinkedList<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.PrintList();
            list.Remove(list.Find(2));
            list.PrintList();
        }
    }
}
