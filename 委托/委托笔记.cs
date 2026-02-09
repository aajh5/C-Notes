namespace 委托
{
    #region 委托是什么
    //委托是函数的容器，表示函数的变量类型
    //用于存储、传递函数
    #endregion
    #region 基本语法
    public delegate void D();
    public delegate int E(int a);
    #endregion

    internal class 委托笔记
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            D d = new(Fun);//声明
            D d2 = Fun;
            d.Invoke();//调用
            d2();
            //存储多个函数
            d += Fun;
            //删
            d -= Fun;
            #region 定义好的委托
            Action action = () => { };//无参无返回
            Func<int> func = Fun2;//无参有返回
            Action<int> func2 = (int a) => { };//有参无返回
            Func<int, int> func1 = Fun2;//有参有返回
            #endregion
        }

        static void Fun()
        {

        }
        static int Fun2()
        {
            return 0;
        }

        static int Fun2(int a)
        {
            return a;
        }
    }
}
