namespace List排序
{
    internal class list排序知识点
    {
        class MyComparer
        {
            public int money;
            public MyComparer(int money)
            {
                this.money = money;
            }

            //public int CompareTo(MyComparer? other)
            //{
            //    if (this.money > other.money)
            //        return 1;
            //    else if (this.money < other.money)
            //        return -1;
            //    else
            //        return 0;
            //}//自定义排序规则，升序
        }
        static void Main(string[] args)
        {
            #region 自带的排序
            List<int> list = new();
            list.Add(1);
            list.Add(3);
            list.Add(2);
            list.Add(4);
            list.Sort();//默认升序
            #endregion
            #region 通过委托函数排序
            List<MyComparer> customList = new();
            customList.Add(new MyComparer(10));
            customList.Add(new MyComparer(5));
            customList.Add(new MyComparer(20));
            customList.Sort((MyComparer a, MyComparer b) =>
            {
                if (a.money > b.money)
                    return 1;
                else if (a.money < b.money)
                    return -1;
                else
                    return 0;
            });
            #endregion
        }

    }
}
