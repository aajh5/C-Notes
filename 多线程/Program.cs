namespace 多线程
{
    internal class 多线程笔记
    {
        #region 进程
        // 进程：是计算机中已运行程序的实体，是系统进行资源分配和调度的一个独立单位
        // 多个进程之间是相互独立的，一个进程崩溃不会影响其他进程的运行
        #endregion

        #region 线程
        // 线程：是进程中的一个实体，是CPU调度和分派的基本单位
        // 一个进程至少有一个线程，多个线程共享进程的资源
        // 线程之间可以相互影响，一个线程崩溃可能会导致整个进程崩溃
        #endregion

        #region 多线程
        // 多线程：是指在一个进程中同时运行多个线程
        // 多线程可以提高程序的效率和响应速度
        #endregion

        #region 线程之间共享内存
        //当多线程访问共享资源时，可能会导致数据不一致的问题
        //解决方法：使用锁（lock）机制，确保同一时间只有一个线程访问共享资源
        #endregion

        #region 多线程使用场景
        // 多线程适用于以下场景：
        // 1.需要同时处理多个任务的场景，如Web服务器处理多个请求
        // 2.需要提高程序响应速度的场景，如UI界面需要保持响应
        // 3.需要进行后台处理的场景，如定时任务、数据备份等
        #endregion

        #region 异步和多线程的区别
        // 异步：是一种编程模型，允许程序在等待某个操作完成时继续执行其他操作
        // 多线程：是一种实现方式，通过创建多个线程来实现并发执行
        #endregion

        static object lockObj = new object(); //锁对象
        多线程笔记()
        {
            Console.WriteLine("多线程笔记类的构造函数被调用");
        }
        static void Main(string[] args)
        {
            #region 语法
            //线程类：System.Threading.Thread
            Thread t = new(() =>
            {
                while (true)
                {
                    lock (lockObj)
                    {
                        Console.SetCursorPosition(0,0);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("$");
                    }
                } 
            });
            t.Start();//启动线程

            //设置为后台线程：当所有前台线程结束时，后台线程会自动终止；
            //后台进程不会阻止进程的结束；如果不设置为后台线程，
            //主线程结束后，程序不会立即退出，直到所有前台线程结束
            //t.IsBackground = true;//设置为后台线程,默认是false

            //t.Abort(); //强制终止线程，不推荐使用，可能会导致资源未释放
            //t = null; //将线程对象设为null，并不会终止线程

            //线程休眠：让线程暂停执行一段时间
            //Thread.Sleep(1000); //休眠1秒，单位是毫秒
            //在哪个线程中调用Sleep方法，哪个线程就会休眠
            #endregion
            Console.WriteLine("主线程运行中...");
            while (true)
            {
                lock (lockObj)
                {
                    Console.SetCursorPosition(10, 10);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("&");
                }
            }
        }
    }
    class Test
    {
        private int i;
        public int j;
        public string str;
        public Test()
        {
            i = 10;
            j = 20;
            str = "Hello Reflection";
        }
        public Test(int i)
        {
            this.i = i;
        }
        public Test(int i, string s) : this(i)
        {
            this.str = s;
        }
        public void Show()
        {
            System.Console.WriteLine(str);
        }
    }
}
