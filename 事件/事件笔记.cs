namespace 事件
{
    //事件只能存在类和接口中
    /*作用：
     * 1.防止外部随意置空委托
     * 2.防止外部随意调用委托
     * 3.事件相当于对委托进行了一次封装，让其更加安全*/
    class Test
    {
        public Action myFun;
        public event Action myEvent;
        public Test()
        {
            //事件和委托的使用差不多
            myFun = Func;
            myEvent = Func;
        }

        public void Func()
        {

        }
    }

    internal class 事件笔记
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Test t = new Test();
            //委托可以在外部赋值
            t.myFun = null;
            //事件不能在外部赋值
            t.myEvent += () => { };
            //委托可以在外部调用
            t.myFun.Invoke();
            //事件不能在外部调用
        }
    }
}
