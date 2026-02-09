using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Test.Study
{
    internal class 异常处理
    {
        public void SafeMethod(string input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ArgumentException("输入不能为空");
                }

                if (!int.TryParse(input, out int number))
                {
                    throw new FormatException("输入格式不正确");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("输入有效");
        }
        //static void Main(string[] args)
        //{
        //    异常处理 handler = new 异常处理();
        //    handler.SafeMethod(null); // 输出: 输入不能为空
        //    handler.SafeMethod("abc"); // 输出: 输入格式不正确
        //    handler.SafeMethod("123"); // 输出: 输入有效
        //}
    }
}
