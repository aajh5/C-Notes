using System.Collections;

class 栈笔记
{
    static void Main()
    {
        Stack stack = new Stack();
        stack.Push(1);//增 只能一个一个放
        stack.Push("***");
        stack.Push(1.5f);
        //stack不存在删除概念，只有取
        object o = stack.Pop();//弹栈 将栈顶元素弹出
        Console.WriteLine(o);
        o = stack.Peek();//查看栈顶元素是什么
        stack.Contains(o);//是否存在某个元素
        //stack.Clear();//不能改 只能清空后改
        #region 遍历
        //不能用for循环遍历
        int a = stack.Count;
        foreach (var item in stack)
        {
            Console.WriteLine(item);
        }
        #endregion
    }
}
