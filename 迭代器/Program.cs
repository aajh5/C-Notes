using System.Collections;

namespace 迭代器
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            MyCollection collection = new MyCollection();
            //使用迭代器方法遍历集合
            foreach (var item in collection)
            {
                Console.WriteLine(item);
            }
            // 使用第二个迭代器
            Console.WriteLine("Using second iterator:");
            IEnumerator enumerator = collection.GetEnumerator2();
            while (enumerator.MoveNext())
            {
                Console.WriteLine(enumerator.Current);
            }
            MyCollection2 collection2 = new MyCollection2();
            //使用迭代器方法遍历集合
            foreach (var item in collection2)
            {
                //Console.Write(item);
            }
            
        }
    }
    #region 迭代器是什么
    //迭代器是一种特殊的方法，用于逐个访问集合中的元素，而无需暴露集合的底层表示。
    //迭代器通过使用yield关键字来简化集合的遍历过程。
    #endregion

    #region 实现方法
    //yield return 实现方法
    class MyCollection : IEnumerable
    {
        private int[] items = { 1, 2, 3, 4, 5 };
        private int[] items2 = { 1, 2, 3, 4, 5 ,6};

        public IEnumerator GetEnumerator()
        {
            foreach (var item in items)
            {
                yield return item;
            }
        }

        public IEnumerator GetEnumerator2()
        {
            foreach (var item in items2)
            {
                yield return item;
            }
        }
    }
    //标准实现方法
    class MyCollection2 : IEnumerator, IEnumerable
    {
        private int[] items = { 1, 2, 3, 4, 5 };
        //从-1开始的光标，表示数据的当前位置
        private int position = -1;
        public object Current => items[position];

        public IEnumerator GetEnumerator()
        {
            Reset();
            return this;
        }

        public bool MoveNext()
        {
            position++;
            return (position < items.Length);
        }

        public void Reset()
        {
            position = -1;
        }
    }
    #endregion
}
