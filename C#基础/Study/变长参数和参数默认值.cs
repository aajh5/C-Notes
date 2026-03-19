namespace C_Test.Study
{
    internal class 变长参数和参数默认值
    {
        //变长参数关键字 params，只能有一个且只能在参数位置最后
        static int Sum(int a = 10, params int[] arr)
        {
            int sum = 0;
            foreach (int i in arr)
            {
                sum += i;
            }
            return sum + a;
        }
        //static void Main()
        //{
        //    Sum(1,2,4,5);//可以传任意参数
        //}
    }
}
