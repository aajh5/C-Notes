namespace C_Test.Study
{
    class RefAndout
    {
        static int a = 10;
        static int b = 11;
        static void Swap(ref int a,ref int b)
        {
            (b, a) = (a, b);
        }
        //static void Main()
        //{
        //    var instance = new RefAndout();
        //    Swap(ref a, ref b);
        //    Console.WriteLine($"{a},{b}"); // 输出: 11,10
        //}
        //ref 和 out 作用类似
        //区别：1.ref传入的变量必须初始化，out不用;2.out传入的变量必须在内部初始化，ref不用
    }
}