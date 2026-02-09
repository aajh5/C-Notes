using System.Runtime.InteropServices;

namespace 匿名函数
{
    #region 匿名函数基本语法
    //delegate (参数列表)
    //{

    //}
    //函数中传递委托参数时
    //委托或事件赋值时使用
    //匿名函数不能被移除
    #endregion
    #region 闭包
    //内层的函数可以引用包含在它外层的变量
    //即使外层函数的执行已经终止
    //注意：该变量提供的值并非变量创建时的值，而是在父函数范围内的最终值
    class Test
    {
        public event Action act;
        public Test()
        {
            int value = 10;
            //形成闭包，因为当构造函数执行时，value变量的生命周期被改变了
            act = () =>
            {
                Console.WriteLine(value);
            };
            for (int i = 0; i < 10; i++)
            {
                //这里会打印10，只会存储最终值
                int index = i;
                act += () =>
                {
                    Console.WriteLine(i);
                    Console.WriteLine(index);//打印0-9
                };
            }
        }


    }
    #endregion
    internal class 匿名函数笔记
    {
        static void Main(string[] args)
        {
            int a;
            string b;
            Action act = delegate () { Console.WriteLine("匿名函数"); };
            Func<int> act2 = delegate () {  return 1; };
            Action<int, string> act3 = delegate (int a, string s)
            {
                Console.WriteLine(a + s);
            };
            
        }
    }

}
