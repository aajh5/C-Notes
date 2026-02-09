using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//析构函数是在垃圾被回收时调用，写法~函数名()
namespace C_Test.Study
{
    class Person
    {
        public int age;
        public string name;
        int money;
        public List<Person> people = [];//动态数组
        private Person[] friends;
        #region 构造函数和析构函数
        public  Person()//无参构造函数
        {

        }
        public Person(int age)//有参构造函数，会顶掉无参构造函数
        {
            this.age = age;
        }
        public Person(int age, string name) : this(age)//调用此构造函数时，先执行this的逻辑，参数来源于前面所给的参数，也可以直接传入常数，相当于调用其他的构造函数
        {
            //
        }
        ~Person()//析构函数
        {
        }
        #endregion
        #region 成员属性
        //基本语法
        //访问修饰符 属性类型 属性名
        //{
        //  get{}
        //  set{}
        //}
        //注意
        //1.默认不加，会使用属性声明的访问权限
        //2.加的访问修饰符要低于属性的访问权限
        //3.不能让get和set的访问修饰符权限都低于属性的权限
        public int Money
        {
            get
            {
                //可以在设置之前添加逻辑
                return money;
            }
            set
            {
                //value关键字用于表示外部传入的值
                money = value;
            }
        }
        //自动属性
        //作用：自动属性是指一种简化的属性定义方式，编译器会自动为其生成一个私有的支持字段（backing field）。
        //默认情况下，自动属性既可以读取也可以写入，但可以通过访问修饰符或其他方式限制其可修改性。
        public float Height
        {
            get;
            set;
        }
        #endregion
        #region 索引器
        public Person this[int i]
        {
            get
            {
                return friends[i];
            }
            set
            {
                if (friends == null) friends = new Person[5];
                friends[i] = value;
            }
        }
        //使用
        //Person p = new Person();
        //p[0] = new Person();
        //索引器可以重载
        #endregion
        #region 静态成员
        /*static和访问修饰符顺序可以调换
          静态函数中不能使用非静态成员
          非静态函数可以使用静态成员
          静态成员与程序同生共死*/
        //const与static的区别：1.const必须初始化，2.const一定是写在访问修饰符后面，3.都可以直接类名.出来
        #endregion
        #region 静态构造函数
        /*特点
         * 1.静态类和普通类都可以有
         * 2.不能使用访问修饰符
         * 3.不能有参数
         * 4.只会自动调用一次
         */
        //作用：在静态构造函数中初始化静态变量
        //普通类中的静态构造函数会在类被使用时调用一次
        #endregion
        #region 拓展方法
        //概念：为现有的非静态变量类型添加新方法，只能写在非泛型静态类中
        //基本语法： 访问修饰符 static 返回值 函数名（this 拓展类名 参数名，参数类型 参数名...）
        //为int拓展了一个成员方法
        //成员方法是需要实例化对象后才能使用的
        //value代表使用该方法的实例化对象
        //public static void SpeakValue(this int value)
        //{
        //    Console.WriteLine(value);
        //}
        //使用方法
        //int i = 0;
        //i.SpeakValue();
        #endregion
        
    }
    #region 运算符重载
    //概念：让自定义的类和结构体可以使用运算符
    //关键字：operator
    //特点：一定是一个公共的静态方法，返回值写在operator前，逻辑处理自定义
    //语法：public static 返回类型 operator 运算符（参数列表）
    //可重载运算发：+ - * / % ++ -- ！| & ^ ~ >> << 
    //< > == <= >=(条件运算符必须成对出现，有<就得有>)
    //不可：|| && 索引符[] 强转运算符() 点. 三目运算符 =
    class Point
    {
        
        public int x;
        public int y;
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public static Point operator +(Point a, Point b)
        {
            Point p = new Point(0, 0);
            p.x = a.x + b.x;
            p.y = a.y + b.y;
            return p;
        }
    }
    #endregion
    #region 内部类和分布类
    class PeoPle
    {
        public int age;
        public Body b;
        public class Body
        {
            public Arm x;
            public class Arm
            {

            }
        }
    }
    //分布类关键字：partial
    //作用:分布描述一个类
    //注意：分布类可以写在多个脚本文件中，访问修饰符要一致，不能有重复的成员
    //分布方法（在普通方法前加partial）特点：不能加访问修饰符，默认私有；只能在分布类中声明；返回值只能是void；可以加参数但不用out（了解即可）
    #endregion
    class ClassNotes
    {
        static void Main()
        {
            //Console.WriteLine(default(string));//显示类型默认值
            //GC.Collect();//手动触发垃圾回收，一般在loading完成时调用
            //Point p1 = new(1, 1);
            //Point p2 = new(2, 2);
            //Point p3 = p1 + p2;
            Person person = new Person();
            person.Height = 100;
        }
    }
}

