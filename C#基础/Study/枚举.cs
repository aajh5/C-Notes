using System.Data.SqlTypes;
using System.Runtime.CompilerServices;
namespace C_Test.Study
{
    /// <summary>
    /// 声明枚举
    /// </summary>
    enum Emonster
    {
        Small,
        Medium, 
        MediumSmall,
    }
    class 枚举
    {
        static void Function()
        {
           Emonster monster = Emonster.Medium;
           #region 
           //用于折叠代码
           switch (monster)
           {
               case Emonster.Small:
                   break;
               case Emonster.Medium:
                   break;
               case Emonster.MediumSmall:
                   break;
               default:
                   break;
           }
           #endregion
           string str = "Small";
           monster = (Emonster)Enum.Parse(typeof(Emonster), str);//string -> enum
           int i = (int)monster;//enum -> int
           monster = (Emonster)1;//int -> enum
           Console.WriteLine(i);
        }

    }
}