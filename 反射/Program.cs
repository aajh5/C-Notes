using System.Reflection;

namespace 反射
{
    class Test
    {
        private int i;
        public int j;
        public string str = "";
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
        public Test(int i,string s):this(i)
        {
            this.str = s;
        }
        public void Show()
        {
            System.Console.WriteLine(str);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 语法
            // 获取类型信息
            int a = 10;
            Type type = a.GetType();
            Type type2 = typeof(int);
            Type type3 = Type.GetType("System.Int32");//需要包含命名空间
            //type == type2 == type3，都表示int类型

            //得到类的程序集信息
            Console.Write(type.Assembly);

            //获取类中的所有公共成员
            Console.WriteLine("---------------------------------");
            Type testType = typeof(Test);
            MemberInfo[] members = testType.GetMembers();
            foreach (var member in members)
            {
                Console.WriteLine(member);
            }

            //获取类的所有构造函数
            Console.WriteLine("---------------------------------");
            ConstructorInfo[] constructors = testType.GetConstructors();
            foreach (var constructor in constructors)
            {
                Console.WriteLine(constructor);
            }
            ConstructorInfo constructorInfo = testType.GetConstructor(new Type[0]);//获取无参构造函数
            constructorInfo.Invoke(null);//调用无参构造函数,参数为null
            //等同于new Test();
            ConstructorInfo constructorInfo2 = testType.GetConstructor(new Type[] { typeof(int), typeof(string) });//获取有参构造函数
            Test t = constructorInfo2.Invoke(new object[] { 100, "Reflection Constructor" }) as Test;//调用有参构造函数

            //获取类中的公共成员变量
            Console.WriteLine("---------------------------------");
            FieldInfo[] fields = testType.GetFields();
            foreach (var field in fields)
            {
                Console.WriteLine(field);
            }
            FieldInfo fieldInfo = testType.GetField("j");//获取公共成员变量j
            Console.WriteLine("j = " + fieldInfo.GetValue(t));//获取变量j的值

            //获取类中的所有方法
            Console.WriteLine("---------------------------------");
            MethodInfo[] methods = testType.GetMethods();
            foreach (var method in methods)
            {
                Console.WriteLine(method);
            }
            MethodInfo methodInfo = testType.GetMethod("Show");//获取Show方法
            methodInfo.Invoke(t, null);//调用Show方法，参数为null
                                       //如果是静态方法，第一个参数传null
            #endregion
            #region activatar
            // Activator类提供了创建类型实例的方法
            // 创建无参构造函数的实例
            Console.WriteLine("---------------------------------");
            Test t2 = Activator.CreateInstance<Test>();
            //创建有参构造函数的实例
            Test t3 = (Test)Activator.CreateInstance(typeof(Test), 200, "Activator Constructor");
            #endregion

            #region assembly
            Assembly asm = Assembly.LoadFrom("D:\\CSharpNotes\\多线程\\bin\\Debug\\net8.0\\多线程");
            Type[] types = asm.GetTypes();
            foreach (var item in types)
            {
                Console.WriteLine(item);
            }
            object obj = Activator.CreateInstance(types[1]);
            obj.GetType().GetMethod("Show").Invoke(obj, null);
            #endregion
        }
    }
    #region 什么是程序集
    // 程序集是 .NET 应用程序的基本构建块。
    // 它是一个逻辑单元，包含可执行代码和资源。
    // 程序集可以是可执行文件（.exe）或动态链接库（.dll）。
    // 每个程序集都有一个清单，描述了程序集的版本、文化、公开密钥等信息。
    #endregion

    #region 元数据
    // 元数据是关于数据的数据。
    // 在 .NET 中，元数据包含有关程序集、类型、成员等的信息。
    // 元数据存储在程序集的清单中，并用于支持反射、序列化等功能。
    #endregion

    #region 反射的概念
    // 反射是 .NET 提供的一种机制，允许程序在运行时检查和操作类型的信息。
    // 通过反射，您可以动态地创建对象、调用方法、访问属性和字段等。
    #endregion

    #region 反射的作用
    //提高程序的拓展性和灵活性
    //程序运行时得到的所有元数据，包括元数据的特性
    //程序运行时，实例化对象，操作对象
    //程序运行时创建新对象，用这些对象完成特定的功能
    #endregion
}
