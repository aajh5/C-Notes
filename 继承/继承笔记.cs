using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace 继承
{
    #region 里氏替换原则
    //概念：任何父类出现的地方，子类都可以替换
    //重点：语法表现一父类容器装子类对象，因为子类对象包含了父类的所有内容
    //作用：方便进行对象存储和管理
    /*
     * is：判断一个对象是否是指定类对象，返回bool
     * as：同TS
     */
    #endregion
    #region 继承中的构造函数
    //父类的构造函数会在子类声明时自动调用
    //子类可以通过base关键字 代替父类 调用父类的有参构造函数
    //注意：子类实例化时默认调用父类的无参构造函数，若被顶掉，子类会报错
    #endregion
    #region object
    //引用类型：用is as 判断转换
    //值类型：强转(int)
    //string类型：
    //object str = "123456";装箱
    //string a = str as string;拆箱
    #endregion
    #region 装箱拆箱
    //发生条件：用object存储类型（装箱），再把object转为值类型（拆箱）
    //装箱：把值类型用引用类型存储，栈内存会迁移到堆内存
    //拆箱：把引用类型存储的值类型取出来，堆内存会迁移到栈内存
    //好处: 不确定类型时可以方便参数的存储和传递
    //坏处：存在内存迁移，增加性能消耗
    #endregion
    #region 密封类
    //是使用sealed密封关键字修饰的类
    //作用是让类无法再继承
    #endregion
    
    class GameObject
    {
        public int a;
        public GameObject()
        {
            Console.WriteLine("nihao");
        }
        public GameObject(int i)
        {
            a = i;
        }
        public virtual void F()
        {
            Console.WriteLine("nihao");
        }
    }
    class Player : GameObject
    {
        public int id;
        public Player() {  }
        public Player(int i) : base(i)
        {
            id = i;
            a = 100;
        }
        public override void F()
        {
            Console.WriteLine("dhjakd");
        }
    }
    class Monster : GameObject 
    {
        public int id;
        public Monster() : base() { }
        public Monster(int i) : this()
        {
            Console.Write(i);
        }
        public Monster(int i,string a) : this(i)//间接调用父类构造函数
        {

        }
    }
    public class MyClass
    {
        static void Main()
        {
            //里氏替换原则
            Player player = new Player(5);
            // GameObject monster = new Monster(1);
            // GameObject[] gameObjects = [new Player(), new Monster()];
            // if (player is Player)
            // {
            //    (player as Player).id = 10;
            // }
            Console.WriteLine(player.a);
            Console.WriteLine(player.id);
        }

    }
}
