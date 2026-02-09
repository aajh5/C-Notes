using System.Collections;

//List<int> arr = new();
//arr.Add(1);
//arr.Add(2);
//arr.Add(3);
//foreach (var item in arr)
//{
//    Console.WriteLine(item);
//}
//Dictionary<string, int> dict = new();
//dict.Add("one", 1);
//dict.Add("two", 2);
//dict["three"] = 5;
//foreach (var kvp in dict)
//{
//    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
//}
//注：hashtable键没找到会返回默认值null，dictionary会抛异常KeyNotFoundException
string str = "Welcome to Unity World";
string str2 = str.ToLower();
Dictionary<char, int> charCount = new();
str2 = str2.Replace(" ", "");
foreach (var item in str2)
{
    if (charCount.ContainsKey(item))
    {
        charCount[item]++;
    }
    else
    {
        charCount[item] = 1;
    }
}
foreach (var kvp in charCount)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}
