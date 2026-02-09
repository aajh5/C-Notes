namespace 多态
{

    #region 多态的概念
    /*
	 * 1.多态：多种状态
	 * 2.目的：同一父类的对象，执行相同的方法有不同的表现
	 * */
    #endregion
    #region vob
    //virtual（虚函数：可以被子类重写）
    //override（重写）
    //base（父类）
    #endregion
    #region 抽象类
    //概念：abstract修饰的类
    //作用：不能被实例化；可以包含抽象方法，继承抽象类必须重写抽象方法
    //可以使用里氏替换原则声明变量
    #endregion
    #region 抽象方法
    //只允许在抽象类
    //不能私有
    //不能有方法体{}
    //必须被重写
    #endregion
    #region 接口
    /*声明规范
     * 1.不包含成员变量
     * 2.只包含方法 属性 索引器 事件
     * 3.成员不能被实现
     * 4.成员可不写访问修饰符，不能是私有，默认public
     * 5.接口不能继承类，但可以继承另一个接口，且不需要实现，带接口被继承时，在类中实现
     */
    //当一个类继承多个接口，但是接口存在这同名方法时，显示实现接口时，不能写访问修饰符
    #endregion
    #region 密封方法
    //作用：让虚方法或者抽象方法之后不能再被重写；
    //特点：和override一起出现
    #endregion
    interface IFly
    {
        void Fly();
        string Name
        {
            get;
            set;
        }
        int this[int i]
        {
            get;
            set;
        }
    }
    interface ISFly
    {
        void Fly();
    }
    abstract class GameObject 
	{
		public string name;
        public GameObject(string name)
        {
            this.name = name;
        }
		public virtual void OnDestroy()
		{
			Console.WriteLine();
		}
        public abstract void F();
    }
	class Player : GameObject,IFly,ISFly
	{
		public Player(string name):base(name) { 
		
		}

        public int this[int i] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override void F()
        {
            
        }

        public virtual void Fly()//接口中的方法可以重写，作为基类时，可以让子类重写这个函数
        {
            Console.WriteLine("nihao");
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
			Console.WriteLine();
        }

        void IFly.Fly()
        {
            Console.WriteLine("nibuhao");
        }

        void ISFly.Fly()
        {
            Console.WriteLine("nibuhao");
        }
    }
    class C1 : Player
    {
        public C1(string name) : base(name)
        {
        }
        public override void F()
        {
            
        }
    }
    class Test
    {
        static void Main(string[] args)
        {
            IFly p = new Player("alice");
            ISFly p2 = new Player("alice");
            Player p3 = new Player("a");
            p3.Fly();
            p.Fly();
            p2.Fly();
            
        }
    }
}
