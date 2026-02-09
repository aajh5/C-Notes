using System;
using System.Data.SqlTypes;

using System.Text;
namespace 面对对象相关
{
    #region Object中的静态方法
    //Equals判断两个对象是否相等
    //ReferenceEquals比较两个对象是否时相同的引用，用于比较类型
    #endregion
    #region 成员方法
    //GerType：该方法在反射相关知识点中是非常重要的方法，该方法的主要作用就是获取对象运行时的类型
    //Test t = new();
    //Type type = t.GerType(); 
    //MemberwiseClone：该方法用与获取对象的浅拷贝对象（新对象），但是新对象中的引用变量会和老对象一致
    #endregion
    #region 虚方法
    //Equals
    //默认实现还是比较是否是同一个对象，即相当于ReferenceEquals
    //GetHashCode
    //获取对象的哈希码
    #endregion
    class Test
    {
        public static void Func()
        {
            Console.WriteLine("000");
        }
    }
    interface Ida
    {
        void Foo();
    }
    class 笔记
    {
        static void Main(string[] args)
        {
            #region String
            string str = "aajh";//string本质上是一个char数组
            char a = str[0];
            char[] chars = str.ToCharArray();//string转char数组
            str = string.Format("{0}{1}{2}",123,456,789);//string拼接
            Console.WriteLine(str);
            int I = str.IndexOf("1");
            int I2 = str.LastIndexOf("25");//反向查找
            Console.WriteLine(I2);
            str = str.Remove(5);//移除指定位置后的字符串，不影响原字符串
            //str = str.Remove(5, 1);//移除指定位置后指定数量的字符串
            Console.WriteLine(str);
            str = "123456";
            str = str.Replace("123","456");
            Console.WriteLine(str);
            str = str.ToUpper();//转大写
            str = str.ToLower();//转小写
            str = "123456";
            str = str.Substring(2);//截取从指定位置后的字符串
            Console.WriteLine(str);
            //字符串截取
            str = "1,2,3,4,5,6";
            string[] strings = str.Split(',');
            foreach (var item in strings)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region stringbuilder
            //C#提供的一个用于处理字符串的公共类
            //用于解决：修改字符串而不创建新的对象，需要频繁修改和拼接的字符串，需要引用命名空间
            StringBuilder stringBuilder = new StringBuilder("123456",100);
            Console.WriteLine(stringBuilder);
            //StringBuilder stringBuilder2 = stringBuilder;
            //stringBuilder[0] = '2';
            Console.WriteLine(stringBuilder);
            //Console.WriteLine(stringBuilder2);
            //获取房间数量
            Console.WriteLine(stringBuilder.Capacity);
            //增
            stringBuilder.Append("789");
            //插入
            stringBuilder.Insert(1, "123");
            Console.WriteLine(stringBuilder);
            //删
            stringBuilder.Remove(1,1);
            stringBuilder.Clear();//清空
            //判断是否相等，equals()
            #endregion
        }
    }
}
