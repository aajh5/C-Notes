
using System.Collections;
#region 泛型约束
//语法: where 泛型字母:约束类型(值类型,引用类型,存在无参公共构造函数,某个类本身或者其派生类,某个接口的派生类型,另一个泛型类型本身或者派生类型)
#endregion
//值类型
class Test1<T> where T : struct
{
    public T a;
    public void Func<K>(K  k) where K : struct
    {
        
    }
}
//存在无参公共构造函数
class Test2<T> where T : new()
{

}
//组合使用
class Test3<T> where T : class, new()
{

}
//多个泛型有约束
class Test4<T,M> where T:class where M : struct
{

}
class Test<T,M>
{
    public T Value;
    public K Func<K>()
    {
        K k = default;//用默认值给泛型赋值
        return k;
    }
    public string TypeOfJugement<T>(T type)
    {
        if (typeof(T) == typeof(int))
        {
            return $"整形,{sizeof(int)}字节";
        }
        else if (typeof(T) == typeof(char))
        {
            return $",{sizeof(char)}字节";
        }
        else
        {
            return "其他类型";
        }
    }
}

class Program
{
    static void Main()
    {
        Test<int,string> test = new Test<int, string>();
        Console.WriteLine(test.TypeOfJugement(4));
        
    }
}