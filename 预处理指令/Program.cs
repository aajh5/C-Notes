#define DEBUG 
#undef TRACE// 取消对TRACE符号的定义

using System;
namespace 预处理指令
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 常见的预处理指令
            //1.
            //#define 
            //用于定义一个符号，可以在代码中使用该符号进行条件编译
            //#undef
            //一般配合if指令使用，用于取消之前定义的符号

            //2.
            //#if、#elif、#else、#endif
            //用于根据条件编译代码块

            //3.
            //#warning 和 #error
            //用于生成编译时的警告或错误信息
            #endregion

#if DEBUG
            Console.WriteLine("调试模式");//如果定义了DEBUG符号，则编译此代码块
#endif

        }
    }
    #region 什么是预处理指令
    //在实际编译开始之前对信息进行预处理
    //#region 和 #endregion 是一个预处理指令，用于在代码中定义一个可折叠的区域
    #endregion

}

