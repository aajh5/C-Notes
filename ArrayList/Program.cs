using System.Collections;

class Program
{
    static void Main()
    {
        #region 概念
        //本质是一个object类型的数组
        #endregion
        #region 声明
        ArrayList arrayList = new ArrayList();
        #endregion
        #region curd
        arrayList.Add(1);//单个增加
        arrayList.AddRange(arrayList);//批量增加
        //arrayList.Remove(1);//参数表示需要删除的第一个元素
        //arrayList.RemoveAt(0);//移除指定位置的元素
        //arrayList.Clear();//清空
        arrayList.Contains(1);//查找某个元素是否存在
        arrayList[0] = 10;//改
        #endregion
        #region 遍历
        int a = arrayList.Count;//获取长度
        int b = arrayList.Capacity;//获取容量
        foreach (var item in arrayList)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region 装箱拆箱
        //尽量少用ArrayList
        #endregion
    }
}
