namespace 特殊语法
{
    class Person
    {
        public int id;
        public int Id => id;
        public string Name { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            #region var隐式类型
            //不能作为类的成员使用，且必须初始化
            var i = 5;
            #endregion

            #region 设置对象初始值
            Person person = new Person(){  Name = "123" };
            #endregion

            #region 设置集合初始值
            List<int> list = new List<int> { 1, 2, 3, 4, 5 };
            Dictionary<int, string> dict = new Dictionary<int, string>
            {
                {1, "one" },
                {2, "two" },
                {3, "three" }
            };
            #endregion

            #region 匿名类型
            //var 可以用来声明匿名类型的变量
            var anon = new { Id = 1, Name = "匿名" };
            #endregion

            #region 可空类型
            //值类型默认不能为null，可以使用?来声明可空类型
            int? nullableInt = null;
            //判断是否有值
            if (nullableInt.HasValue)
            {
                Console.WriteLine($"值为: {nullableInt.Value}");
            }
            else
            {
                Console.WriteLine("值为null");
            }
            //安全访问
            Console.WriteLine(nullableInt.GetValueOrDefault(10)); // 输出10,但是不改变nullableInt的值，不填写参数则默认返回0
            object o = null;
            o?.ToString(); // 安全调用，避免空引用异常
            int[] ints = null;
            Console.WriteLine(ints?[0]);
            #endregion

            #region 空合并操作符
            //空合并操作符 ?? 用于在左侧操作数为 null 时返回右侧操作数
            string str = null;
            string result = str ?? "默认值";
            Console.WriteLine(result); // 输出 "默认值"
            #endregion

            #region 内插字符串
            //使用 $ 符号来创建内插字符串，可以直接在字符串中嵌入变量和表达式
            string name = "World";
            string greeting = $"Hello, {name}! Today is {DateTime.Now:MMMM dd, yyyy}.";
            Console.WriteLine(greeting);
            #endregion

            #region 单句逻辑简单写法
            //如果if语句或循环体只有一行代码，可以省略大括号
            int number = 10;
            if (number > 5)
                Console.WriteLine("Number is greater than 5");
            else
                Console.WriteLine("Number is 5 or less");
            #endregion

            #region => 表达式主体成员
            //用于一行代码的方法、属性或索引器定义
            //可以使用 => 来定义表达式主体的方法、属性或索引器
            int Square(int x) => x * x;
            Console.WriteLine(Square(5)); // 输出 25
            #endregion
        }
    }
    
    
    

}
