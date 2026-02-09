namespace 协变逆变
{
    #region 概念
    //用于修饰泛型参数
    /*协变：允许使用比指定的泛型参数更派生的类型
     * 逆变：允许使用比指定的泛型参数更基类的类型*/
    //协变使用out关键字修饰泛型参数
    //用out修饰的泛型参数只能作为方法的返回值，不能作为方法的参数
    public interface ICovariant<out T>
    {
        T GetT();
    }
    public class Covariant<T> : ICovariant<T>
    {
        private T value;
        public Covariant(T value)
        {
            this.value = value;
        }
        public T GetT()
        {
            return value;
        }
    }
    //逆变使用in关键字修饰泛型参数
    //用in修饰的泛型参数只能作为方法的参数，不能作为方法的返回值
    public interface IContravariant<in T>
    {
        void SetT(T value);
    }
    public class Contravariant<T> : IContravariant<T>
    {
        public void SetT(T value)
        {
            Console.WriteLine(value);
        }
    }
    #endregion
    delegate T CovariantDelegate<out T>();
    delegate void ContravariantDelegate<in T>(T value);
    class father { }
    class son : father { }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 作用
            CovariantDelegate<son> covariantDelegate = () => { return new son(); };
            CovariantDelegate<father> covariantDelegate1 = covariantDelegate;
            #endregion
            Console.WriteLine("Hello, World!");
        }
    }
}
