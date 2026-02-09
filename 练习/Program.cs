/* 01背包问题
int[] v = [5, 10, 5, 2, 4];
int[] w = [6, 8, 3, 3, 7];
int[][] dp = new int[6][];
dp[0] = new int[11];
for (int i = 1; i < 6; i++)
{
    dp[i] = dp[i - 1].ToArray();
    for (int j = v[i - 1]; j < 11; j++)
    {
        dp[i][j] = Math.Max(dp[i][j], dp[i - 1][j - v[i - 1]] + w[i - 1]);
    }
}
Console.WriteLine(dp[5][10]);
*/
/*十进制转二进制输出
using System.Collections;
Console.WriteLine("输入一个整数");
string input = Console.ReadLine();
int a = int.Parse(input);
Console.WriteLine(a);
Stack stack = new Stack();
while (a !=0)
{
   stack.Push(a%2);
   a /= 2;
}
foreach (var item in stack)
{
   Console.Write(item);
}
*/
using System.Collections;

public class Solution
{
    public int LengthOfLongestSubstring(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;

        int maxLength = 0;
        int left = 0; // 滑动窗口的左边界
        HashSet<char> window = new HashSet<char>(); // 用于存储窗口中的字符

        for (int right = 0; right < s.Length; right++)
        {
            // 如果字符重复，移动左边界，直到窗口中没有重复字符
            while (window.Contains(s[right]))
            {
                window.Remove(s[left]);
                left++;
            }

            // 将当前字符加入窗口
            window.Add(s[right]);

            // 更新最大长度
        }
        maxLength = window.Count;

        return maxLength;
    }

}
public class Program
{
    static void Main()
    {
        // Solution s = new();
        // int[] ints = [5,7,0,51,6,4,466,44,4];
        // ints = s.QuiakSort(0, ints.Length - 1, ints);
        // foreach (var item in ints)
        // {
        //     Console.WriteLine(item);
        // }
        // 使用对象初始化器
    }
}


