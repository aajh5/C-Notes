#define Fun
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace 特性
{
    internal class Program
    {
        [DllImport("test.dll")]
        public static extern void TestFunction();

        static void Main(string[] args)
        {
            #region 特性的使用
            Type type = typeof(Person);
            //判断是否应用了MyAttribute特性
            //参数1：要检查的类型参数2：是否检查继承链
            if (type.IsDefined(typeof(MyAttribute), false))
            {
                //获取特性实例
                MyAttribute myAttr = (MyAttribute)Attribute.GetCustomAttribute(type, typeof(MyAttribute));
                Console.WriteLine($"Name: {myAttr.Name}, Age: {myAttr.Age}");
            }
            //获取所有特性
            object[] attrs = type.GetCustomAttributes(false);
            #endregion

            Fun();
        }
        #region 条件编译特性
        //Conditional
        //根据指定的条件编译符号决定是否调用该方法
        [Conditional("Fun")]
        static void Fun()
        {
            Console.WriteLine("Fun方法被调用");
        }
        #endregion
    }
    #region 特性的概念
    //允许我们向程序集添加元数据的语言结构
    #endregion

    #region 自定义特性
    class MyAttribute : Attribute
    {
        public string Name { get;private set; }
        public int Age { get; set; }
        public MyAttribute(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
    #endregion

    #region 特性的使用
    //基本用法[特性名(参数列表)]
    //特性可以应用于类、方法、属性、字段等
    [My("张三", 20)]
    class Person
    {
        public void Show()
        {
        }
    }
    #endregion

    #region 限制自定义特性使用范围
    //参数说明：
    //AttributeTargets：指定可以应用特性的程序元素
    //Inherited：指定特性是否可以被派生类继承
    //AllowMultiple：指定是否可以在同一程序元素上应用多个相同的特性
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
    class MyLimitedAttribute : Attribute
    {
    }
    #endregion

    #region 过时特性
    //标记某个程序元素为过时，编译器会发出警告
    class OldClass
    {
        //参数说明：
        //第一个参数：提示信息
        //第二个参数：是否将警告视为错误，默认为true
        [Obsolete("该方法已过时，请使用NewMethod代替。",true)]
        public void OldMethod()
        {
        }
        public void NewMethod()
        {
        }
    }
    #endregion

    #region 调用者信息特性
    //调用的文件路径
    //CallerFilePath
    //调用的行号
    //CallerLineNumber
    //调用的方法名
    //CallerMemberName
    class Logger
    {
        public void Log(string message,
            [System.Runtime.CompilerServices.CallerFilePath] string filePath = "",
            [System.Runtime.CompilerServices.CallerLineNumber] int lineNumber = 0,
            [System.Runtime.CompilerServices.CallerMemberName] string memberName = "")
        {
            Console.WriteLine($"Message: {message}");
            Console.WriteLine($"File: {filePath}");
            Console.WriteLine($"Line: {lineNumber}");
            Console.WriteLine($"Member: {memberName}");
        }
    }
    #endregion

    #region 外部Dll包函数特性
    //DllImport
    //用于调用外部DLL中的函数
    //参数说明：
    //第一个参数：DLL名称
    #endregion
}
