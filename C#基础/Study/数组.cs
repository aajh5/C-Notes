//CSharp代码运行指令：dotnet run --project d:\C#Test
//运行单个文件：dotnet run --project d:\C#Test --file d:\C#Test\Study\数组.cs

class 数组
{
    static void Function()
    {
        //二维数组声明
        //int[,] arr;
        int[,] arr2 = new int[3, 3];
        int[,] arr3 = new int[1, 1] { { 1 } };
        int[,] arr4 = new int[,] { { 1,2,3},
                                      { 1,2,3,} };
        int[,] arr5 = { { 1,2,3},
                           { 1,2,3} };
        int[] arr6 = [2, 5, 9, 1, 10];
        //交错数组
        int[][] arr7 = [
            [1,2,3],
            [1,2,3],
        ];
        _ = new int[2][]{
            [1,2,3],
            [1,2,3],
        };
    }
}



