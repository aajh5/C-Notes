using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Test.Study
{
    //声明，位于namespace中,变量不能初始化,值类型
     struct People {
        int age;
        int sex;
        int number;
        string name;
        public People(string name)
        {
            this.name = name;
        }
        public void Speak() {
            Console.WriteLine($"我叫{name}");
        }
    }
    internal class 结构体
    {
        //static void Main(string[] args)
        //{
        //    People people = new People();
        //    people.Speak();
        //}
    }
}
